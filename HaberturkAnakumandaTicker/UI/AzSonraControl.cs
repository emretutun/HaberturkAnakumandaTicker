using System;
using System.Drawing;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    /// <summary>Ön katmandaki Az Sonra grafiğinin metnini hazırlar ve günceller.</summary>
    public sealed partial class AzSonraControl : UserControl, IReloadable
    {
        private Broadcaster _broadcaster;
        private string _onAirScene;

        public AzSonraControl()
        {
            InitializeComponent();
        }

        public void Initialize(Broadcaster broadcaster)
        {
            _broadcaster = broadcaster;
            UpdatePreview();
        }

        private string SelectedScene
        {
            get { return (string)(rbLogo.Checked ? rbLogo.Tag : rbLive.Tag); }
        }

        private void txtContent_TextChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            lblPreviewHeader.Text = string.IsNullOrWhiteSpace(txtHeader.Text)
                ? SceneConfig.AzSonraDefaultHeader : txtHeader.Text.Trim();
            lblPreviewTop.Text = string.IsNullOrWhiteSpace(txtTop.Text)
                ? "Üst satırı yazın" : txtTop.Text.Trim();
            lblPreviewBottom.Text = txtBottom.Text.Trim();
        }

        private void scene_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked) UpdateAction();
        }

        private void UpdateAction()
        {
            bool on = !string.IsNullOrEmpty(_onAirScene);
            btnIn.Text = on ? "GÜNCELLE" : "VER";
            btnIn.Enabled = !on || _onAirScene == SelectedScene;
        }

        private void txtContent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (btnIn.Enabled) Run(TakeIn);
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            Run(TakeIn);
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            Run(() => _broadcaster.AzSonraOut());
        }

        private void TakeIn()
        {
            if (string.IsNullOrWhiteSpace(txtTop.Text))
            {
                Ui.Info("Yayına vermek için üst satırı doldurun.");
                txtTop.Focus();
                return;
            }
            _broadcaster.AzSonraIn(SelectedScene, txtHeader.Text, txtTop.Text, txtBottom.Text);
        }

        /// <summary>Newscast dinleyicisinin verdiği kaydı panelde gösterir (null: Newscast aldı). Yayın durumunu yeniler.</summary>
        internal void ShowNewscast(Data.AzSonraRequest request)
        {
            if (request != null)
            {
                rbLogo.Checked = request.Scene == (string)rbLogo.Tag;
                rbLive.Checked = !rbLogo.Checked;
                txtHeader.Text = SceneConfig.AzSonraDefaultHeader;
                txtTop.Text = request.Top;
                txtBottom.Text = request.Bottom;
                UpdatePreview();
            }
            RefreshState();
        }

        public void ReloadData()
        {
            RefreshState();
        }

        public void RefreshState()
        {
            if (_broadcaster == null) return;
            _onAirScene = null;
            bool connected = _broadcaster.Viz.IsConnected;
            try
            {
                if (connected && _broadcaster.IsAzSonraOn())
                    _onAirScene = _broadcaster.AzSonraLoadedScene();
            }
            catch (VizException)
            {
                connected = false;
            }

            if (!string.IsNullOrEmpty(_onAirScene))
            {
                var scene = Array.Find(SceneConfig.AzSonraScenes, s => s[0] == _onAirScene);
                lblState.Text = "●  YAYINDA   ·   " + (scene == null ? _onAirScene : scene[1]);
                lblState.ForeColor = Color.FromArgb(184, 46, 64);
                lblState.BackColor = Color.FromArgb(253, 236, 239);
            }
            else
            {
                lblState.Text = connected ? "●  Kapalı" : "●  Yayın durumu bilinmiyor";
                lblState.ForeColor = Color.FromArgb(82, 102, 125);
                lblState.BackColor = Color.FromArgb(241, 244, 248);
            }
            UpdateAction();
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
