using System;
using System.Drawing;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    /// <summary>Arka katmandaki sponsorun seçimini, kalan süresini ve canlıya dönüşü yönetir.</summary>
    public sealed partial class SponsorControl : UserControl, IReloadable
    {
        private static readonly Color Idle = Color.FromArgb(82, 102, 125);
        private static readonly Color OnAir = Color.FromArgb(184, 46, 64);
        private static readonly Color Warning = Color.FromArgb(133, 77, 14);
        private Broadcaster _broadcaster;

        public SponsorControl()
        {
            InitializeComponent();
        }

        public void Initialize(Broadcaster broadcaster)
        {
            _broadcaster = broadcaster;
            gridSponsors.Rows.Clear();
            foreach (var sponsor in SceneConfig.Sponsors)
            {
                int index = gridSponsors.Rows.Add(sponsor.Label,
                    sponsor.NeedsData ? "Piyasa tablosu" : "Reklam filmi",
                    Math.Round(sponsor.Seconds) + " sn");
                gridSponsors.Rows[index].Tag = sponsor;
            }
            ShowSelected();
        }

        private SceneConfig.SponsorDef Selected
        {
            get { return gridSponsors.CurrentRow?.Tag as SceneConfig.SponsorDef; }
        }

        private void gridSponsors_CurrentCellChanged(object sender, EventArgs e)
        {
            ShowSelected();
        }

        private void ShowSelected()
        {
            var sponsor = Selected;
            if (sponsor == null) return;
            lblTitle.Text = sponsor.Label;
            lblKind.Text = sponsor.Kind + "   ·   Yaklaşık " + Math.Round(sponsor.Seconds) + " sn";
            lblPath.Text = sponsor.Path;
            lblNote.Text = sponsor.NeedsData
                ? "Güncel piyasa verisi gönderilmiyor. Örnek değerler görünebilir. Bu sahneyi yalnızca test için kullanın."
                : "Sponsor canlı pencerenin yerinde oynar. Bittiğinde canlı pencere otomatik olarak geri gelir.";
            lblNote.BackColor = sponsor.NeedsData ? Color.FromArgb(255, 246, 223) : Color.FromArgb(241, 244, 248);
            lblNote.ForeColor = sponsor.NeedsData ? Warning : Idle;
        }

        private void gridSponsors_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.RowIndex < 0 || e.ColumnIndex < 0 || !btnIn.Enabled) return;
            var sponsor = gridSponsors.Rows[e.RowIndex].Tag as SceneConfig.SponsorDef;
            if (sponsor != null && sponsor == Selected) TakeIn(sponsor, true);
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            TakeIn(Selected, false);
        }

        private void TakeIn(SceneConfig.SponsorDef sponsor, bool doubleClick)
        {
            if (sponsor == null) { Ui.Info("Önce listeden bir sponsor seçin."); return; }
            if (doubleClick || sponsor.NeedsData)
            {
                string question = sponsor.NeedsData
                    ? "Güncel piyasa verisi gönderilmiyor. Örnek değerler ekranda görünebilir.\n\n" +
                      sponsor.Label + " test amacıyla oynatılsın mı?"
                    : sponsor.Label + " yayına verilsin mi?";
                if (MessageBox.Show(this, question, "Sponsor onayı", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            }
            Run(() => _broadcaster.SponsorIn(sponsor));
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            Run(() => _broadcaster.SponsorOut());
        }

        public void ReloadData()
        {
            RefreshState();
        }

        private void SetState(string message, Color color, bool canStart)
        {
            tmrSponsor.Stop();
            progressTime.Value = 0;
            lblState.Text = "●  " + message;
            lblState.ForeColor = color;
            btnIn.Enabled = canStart;
        }

        public void RefreshState()
        {
            if (_broadcaster == null) return;
            if (_broadcaster.SponsorRestorePending)
            {
                SetState("Canlıya dönüş doğrulanamadı. AL ile tekrar deneyin.", Warning, false);
                return;
            }
            if (_broadcaster.ActiveSponsor != null)
            {
                btnIn.Enabled = false;
                tmrSponsor.Start();
                ShowCountdown();
                return;
            }
            if (!_broadcaster.Viz.IsConnected)
            {
                SetState("Yayın durumu bilinmiyor", Idle, true);
                return;
            }
            try
            {
                string loaded = _broadcaster.SponsorLoadedScene();
                if (loaded != "")
                    SetState(loaded + " arka katmanda. AL ile kaldırın.", Warning, false);
                else
                    SetState("Kapalı", Idle, true);
            }
            catch (VizException)
            {
                SetState("Arka katman okunamadı", Warning, true);
            }
        }

        private void ShowCountdown()
        {
            var sponsor = _broadcaster.ActiveSponsor;
            if (sponsor == null) return;
            double remaining = Math.Max(0, _broadcaster.SponsorRemaining);
            lblState.Text = "●  YAYINDA   ·   " + sponsor.Label + "   ·   " + Math.Ceiling(remaining) + " sn kaldı";
            lblState.ForeColor = OnAir;
            progressTime.Value = (int)(progressTime.Maximum * Math.Min(1, remaining / sponsor.Seconds));
        }

        private void tmrSponsor_Tick(object sender, EventArgs e)
        {
            if (_broadcaster == null) { tmrSponsor.Stop(); return; }
            try
            {
                if (_broadcaster.SponsorTick() || _broadcaster.ActiveSponsor == null)
                    RefreshState();
                else
                    ShowCountdown();
            }
            catch (Exception ex)
            {
                tmrSponsor.Stop();
                Ui.Error(ex);
                RefreshState();
            }
        }

        private void Run(Action action)
        {
            if (_broadcaster == null) { Ui.Info("Yayın bağlantısı hazır değil."); return; }
            Cursor = Cursors.WaitCursor;
            try { action(); }
            catch (Exception ex) { Ui.Error(ex); }
            finally { Cursor = Cursors.Default; }
            RefreshState();
        }
    }
}
