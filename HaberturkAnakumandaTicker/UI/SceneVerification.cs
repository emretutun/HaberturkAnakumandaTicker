using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class SceneVerification : UserControl
    {
        private CancellationTokenSource _request;

        public SceneVerification()
        {
            InitializeComponent();
            VisibleChanged += (s,e) => { if (!Visible) Cancel(); };
            Disposed += (s,e) => Cancel();
        }

        private void Cancel()
        {
            _request?.Cancel();
            _request = null;
        }

        internal void Dismiss()
        {
            Cancel();
            Visible = false;
        }

        private void closeReport_Click(object sender, EventArgs e) { Dismiss(); }

        private void ShowResult(string title, string text, Color color)
        {
            summary.Text = title;
            summary.ForeColor = color;
            details.Text = text;
            details.SelectionStart = 0;
            details.ScrollToCaret();
        }

        internal Task CheckAsync(Broadcaster engine, Func<PanelTile> build) =>
            CheckPanelAsync(engine, () => new[] { build() });

        internal async Task CheckPanelAsync(Broadcaster engine, Func<PanelTile[]> build)
        {
            if (_request != null) return;
            Visible = true;
            BringToFront();
            closeReport.Focus();
            var warning = Color.FromArgb(136, 77, 12);
            var error = Color.FromArgb(167, 39, 59);
            PanelTile[] draft;
            try { draft = build(); }
            catch (InvalidOperationException ex)
            {
                ShowResult("Önce taslağı düzeltin", ex.Message, error);
                return;
            }
            if (engine == null || !engine.Viz.IsConnected)
            {
                ShowResult("Çevrimdışı   •   Yalnızca biçim kontrol edildi",
                    "Taslak geçerli. Sahne ve hedefler kontrol edilmedi. Yerel Viz’e bağlanıp Sahneyi doğrula’ya tekrar basın.", warning);
                return;
            }
            using (var request = new CancellationTokenSource())
            {
                _request = request;
                try
                {
                    // Keep editing responsive and never verify a moving list of steps.
                    var json = new JavaScriptSerializer();
                    var snapshot = json.Deserialize<PanelTile[]>(json.Serialize(draft));
                    ShowResult("Viz’den okunuyor…", "Hedefler kontrol ediliyor. Bu pencereyi kapatarak işlemi durdurabilirsiniz.", ForeColor);
                    var report = await Task.Run(() => PanelVerification.CheckPanel(engine, snapshot, request.Token), request.Token);
                    if (_request != request || IsDisposed) return;
                    ShowResult(report.Summary, report.Details, report.Failed > 0 ? error :
                        report.Skipped > 0 || !report.Passed ? warning : Color.FromArgb(10, 103, 78));
                }
                catch (Exception ex)
                {
                    if (_request == request && !IsDisposed)
                        ShowResult("Doğrulama tamamlanamadı", ex.Message, error);
                }
                finally { if (_request == request) _request = null; }
            }
        }
    }
}
