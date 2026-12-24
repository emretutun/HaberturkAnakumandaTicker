using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker
{
    /// <summary>
    /// Tek ekrandaki yayın kontrolleri aynı bağlantı ve katman durumlarını kullanır.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color Ok = Color.FromArgb(46, 204, 113);
        private static readonly Color Off = Color.Silver;
        private static readonly Color Warn = Color.FromArgb(241, 196, 15);
        private static readonly Color OnAir = Color.FromArgb(231, 76, 60);

        private readonly VizEngineClient _viz = new VizEngineClient();
        private VizTickerManager _ticker;
        private Broadcaster _broadcaster;
        private TobleronController _tobleron;
        private CancellationTokenSource _allOut;
        private bool _takingAllOut => _allOut != null;
        private bool _dbAvailable;

        // Açılışta ticker servisi arka planda beklenirken durum "bağlanıyor" görünür.
        private bool _tickerConnecting;

        public MainForm()
        {
            InitializeComponent();
            InitializeDashboard();
        }

        internal MainForm(bool previewOnly) : this() { _previewOnly = previewOnly; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || _broadcaster != null) return;
            if (_previewOnly)
            {
                Text = "Panel provası   •   Viz ve Newscast bağlantıları kapalı";
                lblConnState.Text = "PROVA • Viz kapalı";
                lblDbStatus.Text = "Panel provası";
                playlistControl.ShowPanelPreview();
                btnDbTest.Enabled = cmbHost.Enabled = btnConnect.Enabled = btnAllOut.Enabled = false;
                pnlDesk.Enabled = btnManage.Enabled = btnLogoIn.Enabled = btnLogoOut.Enabled = btnLogoReklam.Enabled = false;
                RestorePanel();
                return;
            }

            // Açılışta yalnızca yerel test hedefi seçili. Elle kapatılan izni komutlar geri açamaz.
            _viz.ReadOnly = false;
            _ticker = new VizTickerManager(() => _viz.IsLocal && !_viz.ReadOnly);
            _broadcaster = new Broadcaster(_viz, _ticker);
            _broadcaster.SonDakikaBusyChanged += busy =>
            {
                quickSonDakika.Enabled = msgSdKj.Enabled = controlPanel.Enabled = !busy;
                cmbHost.Enabled = btnConnect.Enabled = !busy;
            };
            _viz.CommandSent += OnVizCommand;

            foreach (var h in VizEngineClient.AllowedHosts()) cmbHost.Items.Add(h);
            cmbHost.SelectedItem = _viz.Host;

            playlistControl.Initialize(_broadcaster);
            quickSonDakika.Initialize(_broadcaster);
            quickBirazdan.Initialize(_broadcaster);
            _tobleron = new TobleronController(_broadcaster);
            tobleronControl.Initialize(_tobleron);

            _graphics.Initialize(_broadcaster);
            _azSonra.Initialize(_broadcaster);
            playlistControl.AzSonraChanged += _azSonra.ShowNewscast;
            _sponsor.Initialize(_broadcaster);

            // Yönetim sekmeleri
            controlPanel.Initialize(_broadcaster);
            msgSdTek.InitializeTicker(_broadcaster);
            msgSdKj.InitializeTicker(_broadcaster);
            msgBirazdan.InitializeTicker(_broadcaster);
            tmrClock_Tick(this, EventArgs.Empty);
            tmrClock.Start();
            TestDb(false);
            if (_dbAvailable) RestorePanel();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && _broadcaster?.ActiveSponsor != null &&
                !Ui.Confirm("Sponsor açık. Uygulama kapanırsa canlı pencereye otomatik dönülemeyecek. Yine de kapatılsın mı?"))
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _sequence?.Cancel();
            _allOut?.Cancel();
            tmrStatus.Stop();
            tmrWidgetTransition.Stop();
            _monitor.Clear();
            playlistControl.PauseListener();
            tmrClock.Stop();
            if (_tobleron != null) _tobleron.Dispose();
            if (_ticker != null) _ticker.Dispose();
            _viz.Dispose();
            base.OnFormClosed(e);
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_previewOnly) { btnLayout_Click(this, EventArgs.Empty); return; }
            if (_broadcaster == null || DesignMode) return;
            // Servisin COM nesnesi ~7 sn'de geliyor; pencere donmasın diye arka planda beklenir.
            _tickerConnecting = true;
            RefreshStatus();
            try { await _ticker.PrewarmAsync(); }
            catch (Exception ex) { lblVizStatus.Text = "Ticker ön bağlantısı: " + ex.Message; }
            finally { _tickerConnecting = false; }
            if (IsDisposed || Disposing) return;
            Connect(false);
            playlistControl.StartListening(() => !_takingAllOut && btnConnect.Enabled && !IsDisposed);
            tmrStatus.Start();
        }

        // ------------------------------------------------------------------ bağlantı

        private void btnConnect_Click(object sender, EventArgs e)
        {
            Connect(true);
        }

        /// <summary>
        /// Hedef engine seçimi. Liste App.config > VizHosts'tan gelir (127.0.0.1 her zaman var).
        /// Yerel olmayan hedef ayrıca onay ister; vazgeçilirse ya da hata olursa seçim geri alınır.
        /// </summary>
        private void cmbHost_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string host = Convert.ToString(cmbHost.SelectedItem);
            if (host == _viz.Host) return;
            try
            {
                if (host != VizEngineClient.Loopback && !Ui.Confirm(
                        "DİKKAT: komutlar bu bilgisayar yerine " + host + " adresindeki Viz Engine'e gidecek.\n\n" +
                        "Yazma izni açıksa uzak hedefe Viz komutları gönderilebilir. Ticker ve ekonomi verileri yalnızca yerelde çalışır.\n\n" +
                        "Devam edilsin mi?"))
                {
                    cmbHost.SelectedItem = _viz.Host;
                    return;
                }
                bool readOnly = _viz.ReadOnly;
                _broadcaster.ChangeHost(host);
                _viz.ReadOnly = readOnly;
                playlistControl.InvalidateSentList();
                tobleronControl.ResetSession();
                _graphics.RefreshStates(false);
                _azSonra.RefreshState();
                _sponsor.RefreshState();
                lblVizStatus.Text = "Hedef: " + _viz.Host + ":" + VizEngineClient.Port + " (bağlı değil)";
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
            }
            cmbHost.SelectedItem = _viz.Host;
            RefreshStatus();
        }

        private void Connect(bool showErrors)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                // Açılıştaki otomatik bağlantı başka sahnenin üzerine yazmaz. Bağlan düğmesi onayla yükler.
                bool replace = false;
                if (showErrors)
                {
                    string other = _broadcaster.OtherMainScene();
                    if (other != null)
                    {
                        if (!Ui.Confirm("Ana katmanda başka bir sahne yüklü: " + other + "\n\n" +
                                "Yerine ticker sahnesi (" + SceneConfig.SceneName + ") yüklensin mi?\n" +
                                "Ekrandaki mevcut sahne kalkar."))
                        {
                            RefreshStatus();
                            return;
                        }
                        replace = true;
                    }
                }
                _broadcaster.Connect(replace);
                _graphics.RefreshStates(true);
                _azSonra.RefreshState();
                _sponsor.RefreshState();
                lblVizStatus.Text = "Viz: " + _viz.Host + ":" + VizEngineClient.Port + " | Sahne: " + SceneConfig.SceneName;
                RefreshStatus();
            }
            catch (Exception ex)
            {
                if (showErrors) Ui.Error(ex);
                else lblVizStatus.Text = "Otomatik bağlanılamadı: " + ex.Message;
                RefreshStatus();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>Yazma komutlarını ve Viz cevabını alt çubukta gösterir (GET'ler gösterilmez).</summary>
        private void OnVizCommand(string command, string answer)
        {
            if (VizEngineClient.IsReadCommand(command)) return;
            string text = DateTime.Now.ToString("HH:mm:ss") + "  " + command + "  →  " + (answer == "" ? "OK" : answer);
            void Report()
            {
                if (IsDisposed || Disposing) return;
                lblVizStatus.Text = text;
                if (!answer.TrimStart().StartsWith("ERROR",StringComparison.OrdinalIgnoreCase) &&
                    _monitor.Sent(command)) tmrWidgetTransition.Start();
            }
            if (InvokeRequired) BeginInvoke((Action)Report);
            else Report();
        }

        // ------------------------------------------------------------------ logo (doğrudan engine komutu)

        private void btnLogoIn_Click(object sender, EventArgs e) { LogoCommand(_broadcaster.LogoIn); }
        private void btnLogoOut_Click(object sender, EventArgs e) { LogoCommand(_broadcaster.LogoOut); }
        private void btnLogoReklam_Click(object sender, EventArgs e) { LogoCommand(_broadcaster.LogoReklam); }

        // ------------------------------------------------------------------ tümünü al

        private void btnAllOut_Click(object sender, EventArgs e) { TakeAllOut(); }

        /// <summary>F12: ekrandaki her şeyi al (yas modu ve reklam geçişi hariç).</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (PanelShortcut(keyData)) return true;
            if (_broadcaster != null && keyData == Keys.F1)
            {
                ShowGuide();
                return true;
            }
            if (_broadcaster != null && (keyData & Keys.Modifiers) == Keys.Alt)
            {
                int index = (int)(keyData & Keys.KeyCode) - (int)Keys.D1;
                if (index == 7)
                {
                    ToggleManagement();
                    return true;
                }
                Control[] sections = { playlistControl, quickSonDakika, quickBirazdan, tobleronControl, _azSonra, _sponsor, _graphics };
                if (index >= 0 && index < sections.Length)
                {
                    if (tabYonetim.Visible) ToggleManagement();
                    if (!sections[index].Visible) { lblVizStatus.Text = "Bu kutu etkin düzende gizli."; return true; }
                    if (_profile == null) pnlDesk.ScrollControlIntoView(sections[index]);
                    else customDesk.ScrollControlIntoView(sections[index]);
                    sections[index].Select();
                    return true;
                }
            }
            if (keyData == Keys.Escape && tabYonetim.Visible)
            {
                ToggleManagement();
                return true;
            }
            if (keyData == Keys.F12 && _broadcaster != null)
            {
                TakeAllOut();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void TakeAllOut()
        {
            if (_takingAllOut) return;
            _allOut = new CancellationTokenSource();
            _sequence?.Cancel();
            playlistControl.PauseListener();
            Cursor = Cursors.WaitCursor;
            try
            {
                await _broadcaster.TakeAllOutAsync(_tobleron.TakeOut, _allOut.Token);
                lblVizStatus.Text = "F12   •   Standart grafikler ve etkin özel çıkışlar işlendi.";
            }
            catch (OperationCanceledException) when (_allOut.IsCancellationRequested) { return; }
            catch (Exception ex) { Ui.Error(ex); }
            finally
            {
                _allOut.Dispose();
                _allOut = null;
                if (!IsDisposed) Cursor = Cursors.Default;
            }
            if (IsDisposed || Disposing) return;
            RefreshStatus();
            _graphics.RefreshStates(false);
            _azSonra.RefreshState();
            _sponsor.RefreshState();
        }

        private void LogoCommand(Action action)
        {
            try { action(); }
            catch (Exception ex) { Ui.Error(ex); }
            RefreshStatus();
        }

        private void tmrStatus_Tick(object sender, EventArgs e)
        {
            RefreshStatus(refreshGraphics: true);
        }

        /// <summary>Bağlantı ve katman durumlarını üst panele yazar (salt okuma).</summary>
        private void RefreshStatus(bool refreshGraphics = false)
        {
            string[] st = null;
            try { st = _broadcaster?.ReadLayerStates(); }
            catch (VizException ex) { lblVizStatus.Text = "Viz durumu okunamadı: " + ex.Message; }
            if (refreshGraphics) _graphics.RefreshStates(false, st != null);
            RefreshWidgetStatus(false,st!=null);

            bool ready = st != null && _broadcaster.IsReady && !_viz.ReadOnly;
            playlistControl.SetTargetReady(ready && _viz.IsLocal && btnConnect.Enabled);
            lblConnState.Text = !_viz.IsConnected ? "●  Viz bağlantısı yok" : st == null ? "●  Sahne yüklü değil" :
                _viz.ReadOnly ? "●  Salt okunur" : !_viz.IsLocal ? "●  Uzak Viz bağlı" :
                ready ? "●  Viz ve ticker bağlı" : "●  Ticker bağlı değil";
            lblConnState.ForeColor = ready ? Ok : _viz.IsConnected ? Warn : Off;
            bool connecting = _tickerConnecting && !_ticker.IsConnected;
            if (connecting)
            {
                lblConnState.Text = "●  VizTicker bağlanıyor…";
                lblConnState.ForeColor = Warn;
            }
            else if (ready && _viz.IsLocal) lblConnState.Text = "●  VizTicker bağlı";
            btnConnect.Text = ready ? "Yeniden bağlan" : "Bağlan";
            controlPanel.UpdateState(connecting);
            quickSonDakika.RefreshOnAir(st);
            quickBirazdan.RefreshOnAir(st);
            if (st == null || !ready) tobleronControl.ResetSession();
            if (!_broadcaster.MainHasData) playlistControl.InvalidateSentList();

            if (st == null)
            {
                SetState(lblMainState, "Ana bant   /   Durum bilinmiyor", Off);
                SetState(lblSdState, "Son dakika   /   Durum bilinmiyor", Off);
                return;
            }

            string main = st[0];
            if (main == SceneConfig.StopMainTicker) SetState(lblMainState, "Ana bant: HABER BANDI", Ok);
            else if (main == SceneConfig.StopSdTek) SetState(lblMainState, "Ana bant: SON DAKİKA (tek)", OnAir);
            else if (main == SceneConfig.StopBirazdan) SetState(lblMainState, "Ana bant: BİRAZDAN", Warn);
            else if (main == SceneConfig.StopOut) SetState(lblMainState, "Ana bant: kapalı", Off);
            else SetState(lblMainState, "Ana bant: geçişte…", Off);

            string sd = st[1];
            if (sd == SceneConfig.StopSdKj) SetState(lblSdState, "Son dakika KJ: EKRANDA", OnAir);
            else if (sd == SceneConfig.StopLegacySd) SetState(lblSdState, "Diğer son dakika grafiği ekranda", OnAir);
            else if (sd == SceneConfig.StopOut) SetState(lblSdState, "Son dakika KJ kapalı", Off);
            else SetState(lblSdState, "Son dakika geçişte…", Warn);
        }

        private static void SetState(Label l, string text, Color c)
        {
            l.Text = text;
            l.ForeColor = c;
        }

        // ------------------------------------------------------------------ kumanda ve yönetim

        private void btnManage_Click(object sender, EventArgs e)
        {
            ToggleManagement();
        }

        private void ToggleManagement()
        {
            bool opening = !tabYonetim.Visible;
            ShowDashboard(!opening);
            tabYonetim.Visible = opening;
            btnManage.Text = opening ? "Kumanda   Esc" : "Yönetim   Alt+8";
            ReloadWorkspace();
        }

        private void tabYonetim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabYonetim.Visible) ReloadManagement();
        }

        private void btnDbTest_Click(object sender, EventArgs e)
        {
            TestDb(true);
        }

        /// <summary>Yönetimden dönüşte kumandadaki dört veri listesini birlikte yeniler.</summary>
        private void ReloadWorkspace()
        {
            if (tabYonetim.Visible)
            {
                ReloadManagement();
                return;
            }
            if (!_dbAvailable) return;
            playlistControl.ReloadData();
            quickSonDakika.ReloadData();
            quickBirazdan.ReloadData();
            tobleronControl.ReloadData();
        }

        private void ReloadManagement()
        {
            var page = tabYonetim.SelectedTab;
            if (page == null || !_dbAvailable || _broadcaster == null || DesignMode) return;
            foreach (Control c in page.Controls)
            {
                var r = c as IReloadable;
                if (r != null) r.ReloadData();
            }
        }

        private void btnGuide_Click(object sender, EventArgs e) { ShowGuide(); }

        private void lblVizStatus_TextChanged(object sender, EventArgs e)
        {
            lblVizStatus.ToolTipText = lblVizStatus.Text;
        }

        private void ShowGuide()
        {
            using (var guide = new GuideForm()) guide.ShowDialog(this);
        }

        private void SetDatabaseState(bool available, string version)
        {
            _dbAvailable = available;
            playlistControl.SetDatabaseAvailable(available);
            quickSonDakika.SetDatabaseAvailable(available);
            quickBirazdan.SetDatabaseAvailable(available);
            tobleronControl.SetDatabaseAvailable(available);
            controlPanel.SetDatabaseAvailable(available);
            foreach (TabPage page in tabYonetim.TabPages)
                if (page != tpGelismis) page.Enabled = available;
            lblDbStatus.Text = available ? "●  MySQL bağlı" : "●  MySQL bağlı değil";
            lblDbStatus.ToolTipText = available ? "MySQL " + version : "MySQL bağlantısını yeniden sınayın.";
            lblDbStatus.ForeColor = available ? Color.DarkGreen : Color.Firebrick;
            if (available) ReloadWorkspace();
        }

        private void TestDb(bool showMessage)
        {
            try
            {
                string version = Db.TestConnection();
                SetDatabaseState(true, version);
                if (showMessage) Ui.Info("MySQL bağlantısı başarılı.\nSürüm: " + version);
            }
            catch (Exception ex)
            {
                SetDatabaseState(false, null);
                if (showMessage) Ui.Error(ex);
            }
        }
    }
}
