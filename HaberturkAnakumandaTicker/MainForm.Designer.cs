namespace HaberturkAnakumandaTicker
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnManage = new System.Windows.Forms.Button();
            this.btnLayout = new System.Windows.Forms.ToolStripButton();
            this.panelStudio = new HaberturkAnakumandaTicker.UI.DashboardStudio();
            this.customDesk = new System.Windows.Forms.Panel();
            this.widgetPlane = new System.Windows.Forms.Panel();
            this.pnlDesk = new System.Windows.Forms.Panel();
            this.deskLayout = new System.Windows.Forms.TableLayoutPanel();
            this.deskNews = new System.Windows.Forms.TableLayoutPanel();
            this.deskMessages = new System.Windows.Forms.TableLayoutPanel();
            this.deskVisuals = new System.Windows.Forms.TableLayoutPanel();
            this.tips = new System.Windows.Forms.ToolTip(this.components);
            this.tmrClock = new System.Windows.Forms.Timer(this.components);
            this.tmrStatus = new System.Windows.Forms.Timer(this.components);
            this.tmrWidgetTransition = new System.Windows.Forms.Timer(this.components);
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEdition = new System.Windows.Forms.Label();
            this.lblEngine = new System.Windows.Forms.Label();
            this.cmbHost = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnLogoIn = new System.Windows.Forms.Button();
            this.btnLogoOut = new System.Windows.Forms.Button();
            this.btnLogoReklam = new System.Windows.Forms.Button();
            this.btnAllOut = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblConnState = new System.Windows.Forms.Label();
            this.lblMainState = new System.Windows.Forms.Label();
            this.lblSdState = new System.Windows.Forms.Label();
            this.lblClockTitle = new System.Windows.Forms.Label();
            this.lblClock = new System.Windows.Forms.Label();
            this.pnlSignals = new System.Windows.Forms.Panel();
            this.msgMain = new HaberturkAnakumandaTicker.UI.MessageCrudControl();
            this.tpHaberler = new System.Windows.Forms.TabPage();
            this.categoryCrud = new HaberturkAnakumandaTicker.UI.CategoryCrudControl();
            this.tpCategories = new System.Windows.Forms.TabPage();
            this.msgSdTek = new HaberturkAnakumandaTicker.UI.MessageCrudControl();
            this.tpSdTek = new System.Windows.Forms.TabPage();
            this.msgSdKj = new HaberturkAnakumandaTicker.UI.MessageCrudControl();
            this.tpSdKj = new System.Windows.Forms.TabPage();
            this.msgBirazdan = new HaberturkAnakumandaTicker.UI.MessageCrudControl();
            this.tpBirazdanList = new System.Windows.Forms.TabPage();
            this.economyCrud = new HaberturkAnakumandaTicker.UI.EconomyCrudControl();
            this.tpEconomy = new System.Windows.Forms.TabPage();
            this.bistControl = new HaberturkAnakumandaTicker.UI.BistControl();
            this.tpBist = new System.Windows.Forms.TabPage();
            this.settingsControl = new HaberturkAnakumandaTicker.UI.SettingsControl();
            this.tpSettings = new System.Windows.Forms.TabPage();
            this.controlPanel = new HaberturkAnakumandaTicker.UI.ControlPanelControl();
            this.tpGelismis = new System.Windows.Forms.TabPage();
            this.tabYonetim = new System.Windows.Forms.TabControl();
            this.playlistControl = new HaberturkAnakumandaTicker.UI.PlaylistControl();
            this.quickSonDakika = new HaberturkAnakumandaTicker.UI.QuickBroadcastControl();
            this.quickBirazdan = new HaberturkAnakumandaTicker.UI.QuickBroadcastControl();
            this.tobleronControl = new HaberturkAnakumandaTicker.UI.TobleronControl();
            this._azSonra = new HaberturkAnakumandaTicker.UI.AzSonraControl();
            this._sponsor = new HaberturkAnakumandaTicker.UI.SponsorControl();
            this._graphics = new HaberturkAnakumandaTicker.UI.GraphicsControl();
            this.lblDbStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnDbTest = new System.Windows.Forms.ToolStripButton();
            this.lblVizStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnGuide = new System.Windows.Forms.ToolStripButton();
            this.statusMain = new System.Windows.Forms.StatusStrip();
            this.pnlTop.SuspendLayout();
            this.pnlSignals.SuspendLayout();
            this.tpHaberler.SuspendLayout();
            this.tpCategories.SuspendLayout();
            this.tpSdTek.SuspendLayout();
            this.tpSdKj.SuspendLayout();
            this.tpBirazdanList.SuspendLayout();
            this.tpEconomy.SuspendLayout();
            this.tpBist.SuspendLayout();
            this.tpSettings.SuspendLayout();
            this.tpGelismis.SuspendLayout();
            this.tabYonetim.SuspendLayout();
            this.statusMain.SuspendLayout();
            this.pnlDesk.SuspendLayout();
            this.deskLayout.SuspendLayout();
            this.deskNews.SuspendLayout();
            this.deskMessages.SuspendLayout();
            this.deskVisuals.SuspendLayout();
            this.SuspendLayout();
            //
            // tips
            //
            this.tips.AutoPopDelay = 9000;
            this.tips.InitialDelay = 400;
            this.tips.ReshowDelay = 100;
            //
            // tmrClock
            //
            this.tmrClock.Interval = 1000;
            this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);
            //
            // tmrStatus
            //
            this.tmrWidgetTransition.Interval = 200;
            this.tmrWidgetTransition.Tick += new System.EventHandler(this.tmrWidgetTransition_Tick);
            this.tmrStatus.Interval = 2000;
            this.tmrStatus.Tick += new System.EventHandler(this.tmrStatus_Tick);
            //
            // lblBrand
            //
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(16, 12);
            this.lblBrand.Size = new System.Drawing.Size(43, 40);
            this.lblBrand.Text = "HT";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrand.UseMnemonic = false;
            this.lblBrand.BackColor = System.Drawing.Color.FromArgb(202, 38, 56);
            this.lblBrand.Name = "lblBrand";
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(70, 8);
            this.lblTitle.Size = new System.Drawing.Size(143, 27);
            this.lblTitle.Text = "Ana Kumanda";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            //
            // lblEdition
            //
            this.lblEdition.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEdition.ForeColor = System.Drawing.Color.FromArgb(185, 204, 226);
            this.lblEdition.Location = new System.Drawing.Point(71, 35);
            this.lblEdition.Size = new System.Drawing.Size(143, 18);
            this.lblEdition.Text = "HABERTÜRK    /    TEST";
            this.lblEdition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEdition.UseMnemonic = false;
            this.lblEdition.Name = "lblEdition";
            //
            // lblEngine
            //
            this.lblEngine.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEngine.ForeColor = System.Drawing.Color.FromArgb(185, 204, 226);
            this.lblEngine.Location = new System.Drawing.Point(218, 6);
            this.lblEngine.Size = new System.Drawing.Size(128, 17);
            this.lblEngine.Text = "VIZ HEDEFİ";
            this.lblEngine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEngine.UseMnemonic = false;
            this.lblEngine.Name = "lblEngine";
            //
            // cmbHost
            //
            this.cmbHost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHost.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHost.FormattingEnabled = true;
            this.cmbHost.Location = new System.Drawing.Point(218, 25);
            this.cmbHost.Size = new System.Drawing.Size(135, 25);
            this.cmbHost.TabIndex = 0;
            this.cmbHost.Name = "cmbHost";
            this.tips.SetToolTip(this.cmbHost, "Komutların gideceği Viz Engine. Ticker yalnızca yerel hedefte çalışır.");
            this.cmbHost.SelectionChangeCommitted += new System.EventHandler(this.cmbHost_SelectionChangeCommitted);
            //
            // btnConnect
            //
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(37, 105, 198);
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(363, 15);
            this.btnConnect.Size = new System.Drawing.Size(132, 36);
            this.btnConnect.TabIndex = 1;
            this.btnConnect.Text = "Bağlan";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Name = "btnConnect";
            this.tips.SetToolTip(this.btnConnect, "Seçili Viz Engine ve yerel hedefte VizTicker bağlantısını kurar.");
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // btnLogoIn
            //
            this.btnLogoIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnLogoIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoIn.FlatAppearance.BorderSize = 0;
            this.btnLogoIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLogoIn.ForeColor = System.Drawing.Color.White;
            this.btnLogoIn.Location = new System.Drawing.Point(792, 13);
            this.btnLogoIn.Size = new System.Drawing.Size(94, 38);
            this.btnLogoIn.TabIndex = 2;
            this.btnLogoIn.Text = "Logo VER";
            this.btnLogoIn.UseVisualStyleBackColor = false;
            this.btnLogoIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLogoIn.Name = "btnLogoIn";
            this.tips.SetToolTip(this.btnLogoIn, "Kanal logosunu ekrana getirir.");
            this.btnLogoIn.Click += new System.EventHandler(this.btnLogoIn_Click);
            //
            // btnLogoOut
            //
            this.btnLogoOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnLogoOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoOut.FlatAppearance.BorderSize = 0;
            this.btnLogoOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLogoOut.ForeColor = System.Drawing.Color.White;
            this.btnLogoOut.Location = new System.Drawing.Point(892, 13);
            this.btnLogoOut.Size = new System.Drawing.Size(90, 38);
            this.btnLogoOut.TabIndex = 3;
            this.btnLogoOut.Text = "Logo AL";
            this.btnLogoOut.UseVisualStyleBackColor = false;
            this.btnLogoOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLogoOut.Name = "btnLogoOut";
            this.tips.SetToolTip(this.btnLogoOut, "Kanal logosunu ekrandan kaldırır.");
            this.btnLogoOut.Click += new System.EventHandler(this.btnLogoOut_Click);
            //
            // btnLogoReklam
            //
            this.btnLogoReklam.BackColor = System.Drawing.Color.FromArgb(56, 83, 114);
            this.btnLogoReklam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogoReklam.FlatAppearance.BorderSize = 0;
            this.btnLogoReklam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoReklam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLogoReklam.ForeColor = System.Drawing.Color.White;
            this.btnLogoReklam.Location = new System.Drawing.Point(988, 13);
            this.btnLogoReklam.Size = new System.Drawing.Size(114, 38);
            this.btnLogoReklam.TabIndex = 4;
            this.btnLogoReklam.Text = "Reklam logo";
            this.btnLogoReklam.UseVisualStyleBackColor = false;
            this.btnLogoReklam.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLogoReklam.Name = "btnLogoReklam";
            this.tips.SetToolTip(this.btnLogoReklam, "Logoyu reklam konumuna geçirir.");
            this.btnLogoReklam.Click += new System.EventHandler(this.btnLogoReklam_Click);
            //
            // btnAllOut
            //
            this.btnAllOut.BackColor = System.Drawing.Color.FromArgb(197, 40, 61);
            this.btnAllOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAllOut.FlatAppearance.BorderSize = 0;
            this.btnAllOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAllOut.ForeColor = System.Drawing.Color.White;
            this.btnAllOut.Location = new System.Drawing.Point(1118, 13);
            this.btnAllOut.Size = new System.Drawing.Size(146, 38);
            this.btnAllOut.TabIndex = 5;
            this.btnAllOut.Text = "TÜMÜNÜ AL   F12";
            this.btnAllOut.UseVisualStyleBackColor = false;
            this.btnAllOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnAllOut.Name = "btnAllOut";
            this.tips.SetToolTip(this.btnAllOut, "Yayın grafiklerini kaldırır. Logo, yas modu ve reklam geçişi korunur.");
            this.btnAllOut.Click += new System.EventHandler(this.btnAllOut_Click);
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(19, 39, 63);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Size = new System.Drawing.Size(1280, 64);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Controls.Add(this.btnManage);
            this.pnlTop.Controls.Add(this.lblBrand);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblEdition);
            this.pnlTop.Controls.Add(this.lblEngine);
            this.pnlTop.Controls.Add(this.cmbHost);
            this.pnlTop.Controls.Add(this.btnConnect);
            this.pnlTop.Controls.Add(this.btnLogoIn);
            this.pnlTop.Controls.Add(this.btnLogoOut);
            this.pnlTop.Controls.Add(this.btnLogoReklam);
            this.pnlTop.Controls.Add(this.btnAllOut);
            //
            // lblConnState
            //
            this.lblConnState.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblConnState.ForeColor = System.Drawing.Color.FromArgb(185, 204, 226);
            this.lblConnState.Location = new System.Drawing.Point(16, 0);
            this.lblConnState.Size = new System.Drawing.Size(195, 34);
            this.lblConnState.Text = "●  Viz bağlantısı yok";
            this.lblConnState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConnState.UseMnemonic = false;
            this.lblConnState.Name = "lblConnState";
            //
            // lblMainState
            //
            this.lblMainState.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMainState.ForeColor = System.Drawing.Color.FromArgb(185, 204, 226);
            this.lblMainState.Location = new System.Drawing.Point(218, 0);
            this.lblMainState.Size = new System.Drawing.Size(275, 34);
            this.lblMainState.Text = "Ana bant   /   Durum bilinmiyor";
            this.lblMainState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMainState.UseMnemonic = false;
            this.lblMainState.Name = "lblMainState";
            //
            // lblSdState
            //
            this.lblSdState.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSdState.ForeColor = System.Drawing.Color.FromArgb(185, 204, 226);
            this.lblSdState.Location = new System.Drawing.Point(510, 0);
            this.lblSdState.Size = new System.Drawing.Size(298, 34);
            this.lblSdState.Text = "Son dakika   /   Durum bilinmiyor";
            this.lblSdState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSdState.UseMnemonic = false;
            this.lblSdState.Name = "lblSdState";
            //
            // lblClockTitle
            //
            this.lblClockTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblClockTitle.ForeColor = System.Drawing.Color.FromArgb(185, 204, 226);
            this.lblClockTitle.Location = new System.Drawing.Point(1092, 0);
            this.lblClockTitle.Size = new System.Drawing.Size(82, 34);
            this.lblClockTitle.Text = "YEREL SAAT";
            this.lblClockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblClockTitle.UseMnemonic = false;
            this.lblClockTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblClockTitle.Name = "lblClockTitle";
            //
            // lblClock
            //
            this.lblClock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblClock.ForeColor = System.Drawing.Color.White;
            this.lblClock.Location = new System.Drawing.Point(1180, 0);
            this.lblClock.Size = new System.Drawing.Size(84, 34);
            this.lblClock.Text = "--:--:--";
            this.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblClock.UseMnemonic = false;
            this.lblClock.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblClock.Name = "lblClock";
            //
            // pnlSignals
            //
            this.pnlSignals.BackColor = System.Drawing.Color.FromArgb(35, 59, 86);
            this.pnlSignals.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSignals.Location = new System.Drawing.Point(0, 64);
            this.pnlSignals.Size = new System.Drawing.Size(1280, 34);
            this.pnlSignals.TabIndex = 1;
            this.pnlSignals.Name = "pnlSignals";
            this.pnlSignals.Controls.Add(this.lblConnState);
            this.pnlSignals.Controls.Add(this.lblMainState);
            this.pnlSignals.Controls.Add(this.lblSdState);
            this.pnlSignals.Controls.Add(this.lblClockTitle);
            this.pnlSignals.Controls.Add(this.lblClock);
            //
            // msgMain
            //
            this.msgMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.msgMain.Location = new System.Drawing.Point(0, 0);
            this.msgMain.MessageType = HaberturkAnakumandaTicker.Models.MessageType.MAIN;
            this.msgMain.Size = new System.Drawing.Size(1264, 572);
            this.msgMain.TabIndex = 0;
            this.msgMain.Name = "msgMain";
            //
            // tpHaberler
            //
            this.tpHaberler.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpHaberler.Location = new System.Drawing.Point(4, 36);
            this.tpHaberler.Size = new System.Drawing.Size(1264, 572);
            this.tpHaberler.TabIndex = 0;
            this.tpHaberler.Text = "Haberler";
            this.tpHaberler.ToolTipText = "Ana bant haberleri";
            this.tpHaberler.Name = "tpHaberler";
            this.tpHaberler.Controls.Add(this.msgMain);
            //
            // categoryCrud
            //
            this.categoryCrud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.categoryCrud.Location = new System.Drawing.Point(0, 0);
            this.categoryCrud.Size = new System.Drawing.Size(1264, 572);
            this.categoryCrud.TabIndex = 0;
            this.categoryCrud.Name = "categoryCrud";
            //
            // tpCategories
            //
            this.tpCategories.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpCategories.Location = new System.Drawing.Point(4, 36);
            this.tpCategories.Size = new System.Drawing.Size(1264, 572);
            this.tpCategories.TabIndex = 1;
            this.tpCategories.Text = "Kategoriler";
            this.tpCategories.ToolTipText = "Haber kategorileri";
            this.tpCategories.Name = "tpCategories";
            this.tpCategories.Controls.Add(this.categoryCrud);
            //
            // msgSdTek
            //
            this.msgSdTek.Dock = System.Windows.Forms.DockStyle.Fill;
            this.msgSdTek.Location = new System.Drawing.Point(0, 0);
            this.msgSdTek.MessageType = HaberturkAnakumandaTicker.Models.MessageType.SD_TEK;
            this.msgSdTek.Size = new System.Drawing.Size(1264, 572);
            this.msgSdTek.TabIndex = 0;
            this.msgSdTek.Name = "msgSdTek";
            //
            // tpSdTek
            //
            this.tpSdTek.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpSdTek.Location = new System.Drawing.Point(4, 36);
            this.tpSdTek.Size = new System.Drawing.Size(1264, 572);
            this.tpSdTek.TabIndex = 2;
            this.tpSdTek.Text = "SD Tek";
            this.tpSdTek.ToolTipText = "Son Dakika tek satır";
            this.tpSdTek.Name = "tpSdTek";
            this.tpSdTek.Controls.Add(this.msgSdTek);
            //
            // msgSdKj
            //
            this.msgSdKj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.msgSdKj.Location = new System.Drawing.Point(0, 0);
            this.msgSdKj.MessageType = HaberturkAnakumandaTicker.Models.MessageType.SD_KJ;
            this.msgSdKj.Size = new System.Drawing.Size(1264, 572);
            this.msgSdKj.TabIndex = 0;
            this.msgSdKj.Name = "msgSdKj";
            //
            // tpSdKj
            //
            this.tpSdKj.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpSdKj.Location = new System.Drawing.Point(4, 36);
            this.tpSdKj.Size = new System.Drawing.Size(1264, 572);
            this.tpSdKj.TabIndex = 3;
            this.tpSdKj.Text = "SD KJ";
            this.tpSdKj.ToolTipText = "Son Dakika KJ";
            this.tpSdKj.Name = "tpSdKj";
            this.tpSdKj.Controls.Add(this.msgSdKj);
            //
            // msgBirazdan
            //
            this.msgBirazdan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.msgBirazdan.Location = new System.Drawing.Point(0, 0);
            this.msgBirazdan.MessageType = HaberturkAnakumandaTicker.Models.MessageType.BIRAZDAN;
            this.msgBirazdan.Size = new System.Drawing.Size(1264, 572);
            this.msgBirazdan.TabIndex = 0;
            this.msgBirazdan.Name = "msgBirazdan";
            //
            // tpBirazdanList
            //
            this.tpBirazdanList.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpBirazdanList.Location = new System.Drawing.Point(4, 36);
            this.tpBirazdanList.Size = new System.Drawing.Size(1264, 572);
            this.tpBirazdanList.TabIndex = 5;
            this.tpBirazdanList.Text = "Birazdan";
            this.tpBirazdanList.ToolTipText = "Birazdan kayıtları";
            this.tpBirazdanList.Name = "tpBirazdanList";
            this.tpBirazdanList.Controls.Add(this.msgBirazdan);
            //
            // economyCrud
            //
            this.economyCrud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.economyCrud.Location = new System.Drawing.Point(0, 0);
            this.economyCrud.Size = new System.Drawing.Size(1264, 572);
            this.economyCrud.TabIndex = 0;
            this.economyCrud.Name = "economyCrud";
            //
            // tpEconomy
            //
            this.tpEconomy.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpEconomy.Location = new System.Drawing.Point(4, 36);
            this.tpEconomy.Size = new System.Drawing.Size(1264, 572);
            this.tpEconomy.TabIndex = 6;
            this.tpEconomy.Text = "Ekonomi";
            this.tpEconomy.ToolTipText = "Tobleron değerleri";
            this.tpEconomy.Name = "tpEconomy";
            this.tpEconomy.Controls.Add(this.economyCrud);
            //
            // tpBist
            //
            this.bistControl.Name = "bistControl";
            this.bistControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bistControl.Size = new System.Drawing.Size(1264, 572);
            this.tpBist.Name = "tpBist";
            this.tpBist.Text = "BIST 100";
            this.tpBist.ToolTipText = "Örnek hisseler ve sponsorların yayın sırası";
            this.tpBist.Controls.Add(this.bistControl);
            //
            // settingsControl
            //
            this.settingsControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsControl.Location = new System.Drawing.Point(0, 0);
            this.settingsControl.Size = new System.Drawing.Size(1264, 572);
            this.settingsControl.TabIndex = 0;
            this.settingsControl.Name = "settingsControl";
            //
            // tpSettings
            //
            this.tpSettings.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpSettings.Location = new System.Drawing.Point(4, 36);
            this.tpSettings.Size = new System.Drawing.Size(1264, 572);
            this.tpSettings.TabIndex = 7;
            this.tpSettings.Text = "Ayarlar";
            this.tpSettings.ToolTipText = "Yayın ayarları";
            this.tpSettings.Name = "tpSettings";
            this.tpSettings.Controls.Add(this.settingsControl);
            //
            // controlPanel
            //
            this.controlPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controlPanel.Location = new System.Drawing.Point(0, 0);
            this.controlPanel.Size = new System.Drawing.Size(1264, 572);
            this.controlPanel.TabIndex = 0;
            this.controlPanel.Name = "controlPanel";
            //
            // tpGelismis
            //
            this.tpGelismis.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.tpGelismis.Location = new System.Drawing.Point(4, 36);
            this.tpGelismis.Size = new System.Drawing.Size(1264, 572);
            this.tpGelismis.TabIndex = 8;
            this.tpGelismis.Text = "Gelişmiş";
            this.tpGelismis.ToolTipText = "Bağlantı, sahne yönetimi ve komut günlüğü";
            this.tpGelismis.Name = "tpGelismis";
            this.tpGelismis.Controls.Add(this.controlPanel);
            //
            // tabYonetim
            //
            this.tabYonetim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabYonetim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabYonetim.ItemSize = new System.Drawing.Size(0, 32);
            this.tabYonetim.Location = new System.Drawing.Point(0, 0);
            this.tabYonetim.Multiline = true;
            this.tabYonetim.Padding = new System.Drawing.Point(17, 5);
            this.tabYonetim.SelectedIndex = 0;
            this.tabYonetim.ShowToolTips = true;
            this.tabYonetim.Size = new System.Drawing.Size(1272, 612);
            this.tabYonetim.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
            this.tabYonetim.TabIndex = 0;
            this.tabYonetim.Name = "tabYonetim";
            this.tabYonetim.Controls.Add(this.tpHaberler);
            this.tabYonetim.Controls.Add(this.tpCategories);
            this.tabYonetim.Controls.Add(this.tpSdTek);
            this.tabYonetim.Controls.Add(this.tpSdKj);
            this.tabYonetim.Controls.Add(this.tpBirazdanList);
            this.tabYonetim.Controls.Add(this.tpEconomy);
            this.tabYonetim.Controls.Add(this.tpBist);
            this.tabYonetim.Controls.Add(this.tpSettings);
            this.tabYonetim.Controls.Add(this.tpGelismis);
            this.tabYonetim.SelectedIndexChanged += new System.EventHandler(this.tabYonetim_SelectedIndexChanged);
            //
            // playlistControl
            //
            this.playlistControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playlistControl.Location = new System.Drawing.Point(0, 0);
            this.playlistControl.Size = new System.Drawing.Size(1272, 612);
            this.playlistControl.TabIndex = 0;
            this.playlistControl.Name = "playlistControl";
            //
            // quickSonDakika
            //
            this.quickSonDakika.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quickSonDakika.Location = new System.Drawing.Point(0, 0);
            this.quickSonDakika.Mode = HaberturkAnakumandaTicker.UI.QuickMode.SonDakika;
            this.quickSonDakika.Size = new System.Drawing.Size(1272, 612);
            this.quickSonDakika.TabIndex = 0;
            this.quickSonDakika.Name = "quickSonDakika";
            //
            // quickBirazdan
            //
            this.quickBirazdan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quickBirazdan.Location = new System.Drawing.Point(0, 0);
            this.quickBirazdan.Mode = HaberturkAnakumandaTicker.UI.QuickMode.Birazdan;
            this.quickBirazdan.Size = new System.Drawing.Size(1272, 612);
            this.quickBirazdan.TabIndex = 0;
            this.quickBirazdan.Name = "quickBirazdan";
            //
            // tobleronControl
            //
            this.tobleronControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tobleronControl.Location = new System.Drawing.Point(0, 0);
            this.tobleronControl.Size = new System.Drawing.Size(1272, 612);
            this.tobleronControl.TabIndex = 0;
            this.tobleronControl.Name = "tobleronControl";
            //
            // _azSonra
            //
            this._azSonra.Dock = System.Windows.Forms.DockStyle.Fill;
            this._azSonra.Location = new System.Drawing.Point(0, 0);
            this._azSonra.Size = new System.Drawing.Size(1272, 612);
            this._azSonra.TabIndex = 0;
            this._azSonra.Name = "_azSonra";
            //
            // _sponsor
            //
            this._sponsor.Dock = System.Windows.Forms.DockStyle.Fill;
            this._sponsor.Location = new System.Drawing.Point(0, 0);
            this._sponsor.Size = new System.Drawing.Size(1272, 612);
            this._sponsor.TabIndex = 0;
            this._sponsor.Name = "_sponsor";
            //
            // _graphics
            //
            this._graphics.Dock = System.Windows.Forms.DockStyle.Fill;
            this._graphics.Location = new System.Drawing.Point(0, 0);
            this._graphics.Size = new System.Drawing.Size(1272, 612);
            this._graphics.TabIndex = 0;
            this._graphics.Name = "_graphics";
            //
            // lblDbStatus
            //
            this.lblDbStatus.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.lblDbStatus.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblDbStatus.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDbStatus.Text = "●  MySQL bağlı değil";
            this.lblDbStatus.ToolTipText = "MySQL bağlantı durumu";
            this.lblDbStatus.Name = "lblDbStatus";
            //
            //
            // btnDbTest
            //
            this.btnDbTest.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDbTest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDbTest.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnDbTest.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnDbTest.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnDbTest.Text = "Bağlantıyı sına";
            this.btnDbTest.ToolTipText = "MySQL bağlantısını yeniden kontrol edin.";
            this.btnDbTest.Name = "btnDbTest";
            this.btnDbTest.Click += new System.EventHandler(this.btnDbTest_Click);
            //
            // lblVizStatus
            //
            this.lblVizStatus.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.lblVizStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVizStatus.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblVizStatus.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblVizStatus.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVizStatus.Spring = true;
            this.lblVizStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblVizStatus.Text = "Viz bağlantısı bekleniyor";
            this.lblVizStatus.ToolTipText = "Bağlantı ve son komut bilgisi";
            this.lblVizStatus.Name = "lblVizStatus";
            this.lblVizStatus.TextChanged += new System.EventHandler(this.lblVizStatus_TextChanged);
            //
            // btnGuide
            //
            this.btnGuide.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnGuide.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuide.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnGuide.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnGuide.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnGuide.Text = "F1   Yardım";
            this.btnGuide.ToolTipText = "Hızlı kullanım ve klavye kısayolları";
            this.btnGuide.Name = "btnGuide";
            this.btnGuide.Click += new System.EventHandler(this.btnGuide_Click);
            //
            // statusMain
            //
            this.statusMain.AutoSize = false;
            this.statusMain.BackColor = System.Drawing.Color.White;
            this.statusMain.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusMain.Location = new System.Drawing.Point(0, 756);
            this.statusMain.Size = new System.Drawing.Size(1280, 34);
            this.statusMain.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.statusMain.ShowItemToolTips = true;
            this.statusMain.SizingGrip = false;
            this.statusMain.TabIndex = 3;
            this.statusMain.Name = "statusMain";
            this.btnLayout.Name = "btnLayout";
            this.btnLayout.Text = "Paneli düzenle   Ctrl+D";
            this.btnLayout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLayout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLayout.BackColor = System.Drawing.Color.FromArgb(222, 237, 247);
            this.btnLayout.ForeColor = System.Drawing.Color.FromArgb(24, 73, 129);
            this.btnLayout.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnLayout.Click += new System.EventHandler(this.btnLayout_Click);
            this.statusMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblDbStatus,
                this.btnDbTest,
                this.btnLayout,
                this.lblVizStatus,
                this.btnGuide});
            //
            // btnManage
            //
            this.btnManage.Name = "btnManage";
            this.btnManage.Location = new System.Drawing.Point(512, 15);
            this.btnManage.Size = new System.Drawing.Size(146, 36);
            this.btnManage.Text = "Yönetim   Alt+8";
            this.btnManage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManage.FlatAppearance.BorderSize = 0;
            this.btnManage.BackColor = System.Drawing.Color.FromArgb(56, 83, 114);
            this.btnManage.ForeColor = System.Drawing.Color.White;
            this.btnManage.TabIndex = 6;
            this.btnManage.Click += new System.EventHandler(this.btnManage_Click);
            //
            // pnlDesk
            //
            this.pnlDesk.Name = "pnlDesk";
            this.pnlDesk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDesk.AutoScroll = true;
            this.pnlDesk.AutoScrollMinSize = new System.Drawing.Size(1352, 770);
            this.pnlDesk.Size = new System.Drawing.Size(1280, 658);
            this.pnlDesk.BackColor = System.Drawing.Color.FromArgb(204, 215, 222);
            this.pnlDesk.Controls.Add(this.deskLayout);
            //
            // deskLayout
            //
            this.deskLayout.Name = "deskLayout";
            this.deskLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deskLayout.Margin = new System.Windows.Forms.Padding(0);
            this.deskLayout.Size = new System.Drawing.Size(1390, 770);
            this.deskLayout.ColumnCount = 3;
            this.deskLayout.RowCount = 1;
            this.deskLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.deskLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.deskLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            this.deskLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.deskLayout.Padding = new System.Windows.Forms.Padding(4);
            this.deskLayout.MinimumSize = new System.Drawing.Size(1352, 770);
            //
            // deskNews
            //
            this.deskNews.Name = "deskNews";
            this.deskNews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deskNews.Margin = new System.Windows.Forms.Padding(0);
            this.deskNews.Size = new System.Drawing.Size(510, 762);
            this.deskNews.ColumnCount = 1;
            this.deskNews.RowCount = 2;
            this.deskNews.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.deskNews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.deskNews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.deskLayout.Controls.Add(this.deskNews, 0, 0);
            this.deskNews.Controls.Add(this.playlistControl, 0, 0);
            this.playlistControl.Margin = new System.Windows.Forms.Padding(3);
            this.deskNews.Controls.Add(this.tobleronControl, 0, 1);
            this.tobleronControl.Margin = new System.Windows.Forms.Padding(3);
            //
            // deskMessages
            //
            this.deskMessages.Name = "deskMessages";
            this.deskMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deskMessages.Margin = new System.Windows.Forms.Padding(0);
            this.deskMessages.Size = new System.Drawing.Size(440, 762);
            this.deskMessages.ColumnCount = 1;
            this.deskMessages.RowCount = 3;
            this.deskMessages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.deskMessages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.deskMessages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.deskMessages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 198F));
            this.deskLayout.Controls.Add(this.deskMessages, 1, 0);
            this.deskMessages.Controls.Add(this.quickSonDakika, 0, 0);
            this.quickSonDakika.Margin = new System.Windows.Forms.Padding(3);
            this.deskMessages.Controls.Add(this.quickBirazdan, 0, 1);
            this.quickBirazdan.Margin = new System.Windows.Forms.Padding(3);
            this.deskMessages.Controls.Add(this._azSonra, 0, 2);
            this._azSonra.Margin = new System.Windows.Forms.Padding(3);
            //
            // deskVisuals
            //
            this.deskVisuals.Name = "deskVisuals";
            this.deskVisuals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deskVisuals.Margin = new System.Windows.Forms.Padding(0);
            this.deskVisuals.Size = new System.Drawing.Size(427, 762);
            this.deskVisuals.ColumnCount = 1;
            this.deskVisuals.RowCount = 2;
            this.deskVisuals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.deskVisuals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.deskVisuals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.deskLayout.Controls.Add(this.deskVisuals, 2, 0);
            this.deskVisuals.Controls.Add(this._graphics, 0, 0);
            this._graphics.Margin = new System.Windows.Forms.Padding(3);
            this.deskVisuals.Controls.Add(this._sponsor, 0, 1);
            this._sponsor.Margin = new System.Windows.Forms.Padding(3);
            this.tabYonetim.Visible = false;
            this.panelStudio.Name = "panelStudio";
            this.panelStudio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStudio.Size = new System.Drawing.Size(1280, 658);
            this.panelStudio.Visible = false;
            this.customDesk.Name = "customDesk";
            this.customDesk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customDesk.Size = new System.Drawing.Size(1280, 658);
            this.customDesk.AutoScroll = true;
            this.customDesk.BackColor = System.Drawing.Color.FromArgb(204, 215, 222);
            this.customDesk.Visible = false;
            this.customDesk.Controls.Add(this.widgetPlane);
            this.widgetPlane.Name = "widgetPlane";
            this.widgetPlane.Location = new System.Drawing.Point(0, 0);
            this.widgetPlane.Size = new System.Drawing.Size(1280, 658);
            this.customDesk.SizeChanged += new System.EventHandler(this.customDesk_SizeChanged);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.ClientSize = new System.Drawing.Size(1280, 790);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.MinimumSize = new System.Drawing.Size(1180, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Habertürk   |   Ana Kumanda    •    TEST";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "MainForm";
            this.Controls.Add(this.pnlDesk);
            this.Controls.Add(this.panelStudio);
            this.Controls.Add(this.customDesk);
            this.Controls.Add(this.tabYonetim);
            this.Controls.Add(this.pnlSignals);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.statusMain);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.statusMain.ResumeLayout(false);
            this.tabYonetim.ResumeLayout(false);
            this.tpGelismis.ResumeLayout(false);
            this.tpSettings.ResumeLayout(false);
            this.tpEconomy.ResumeLayout(false);
            this.tpBist.ResumeLayout(false);
            this.tpBirazdanList.ResumeLayout(false);
            this.tpSdKj.ResumeLayout(false);
            this.tpSdTek.ResumeLayout(false);
            this.tpCategories.ResumeLayout(false);
            this.tpHaberler.ResumeLayout(false);
            this.pnlSignals.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.deskVisuals.ResumeLayout(false);
            this.deskMessages.ResumeLayout(false);
            this.deskNews.ResumeLayout(false);
            this.deskLayout.ResumeLayout(false);
            this.pnlDesk.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnManage;
        private System.Windows.Forms.ToolStripButton btnLayout;
        private HaberturkAnakumandaTicker.UI.DashboardStudio panelStudio;
        private System.Windows.Forms.Panel customDesk;
        private System.Windows.Forms.Panel widgetPlane;
        private System.Windows.Forms.Panel pnlDesk;
        private System.Windows.Forms.TableLayoutPanel deskLayout;
        private System.Windows.Forms.TableLayoutPanel deskNews;
        private System.Windows.Forms.TableLayoutPanel deskMessages;
        private System.Windows.Forms.TableLayoutPanel deskVisuals;
        private System.Windows.Forms.ToolTip tips;
        private System.Windows.Forms.Timer tmrClock;
        private System.Windows.Forms.Timer tmrStatus;
        private System.Windows.Forms.Timer tmrWidgetTransition;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEdition;
        private System.Windows.Forms.Label lblEngine;
        private System.Windows.Forms.ComboBox cmbHost;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnLogoIn;
        private System.Windows.Forms.Button btnLogoOut;
        private System.Windows.Forms.Button btnLogoReklam;
        private System.Windows.Forms.Button btnAllOut;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblConnState;
        private System.Windows.Forms.Label lblMainState;
        private System.Windows.Forms.Label lblSdState;
        private System.Windows.Forms.Label lblClockTitle;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Panel pnlSignals;
        private HaberturkAnakumandaTicker.UI.MessageCrudControl msgMain;
        private System.Windows.Forms.TabPage tpHaberler;
        private HaberturkAnakumandaTicker.UI.CategoryCrudControl categoryCrud;
        private System.Windows.Forms.TabPage tpCategories;
        private HaberturkAnakumandaTicker.UI.MessageCrudControl msgSdTek;
        private System.Windows.Forms.TabPage tpSdTek;
        private HaberturkAnakumandaTicker.UI.MessageCrudControl msgSdKj;
        private System.Windows.Forms.TabPage tpSdKj;
        private HaberturkAnakumandaTicker.UI.MessageCrudControl msgBirazdan;
        private System.Windows.Forms.TabPage tpBirazdanList;
        private HaberturkAnakumandaTicker.UI.EconomyCrudControl economyCrud;
        private System.Windows.Forms.TabPage tpEconomy;
        private HaberturkAnakumandaTicker.UI.BistControl bistControl;
        private System.Windows.Forms.TabPage tpBist;
        private HaberturkAnakumandaTicker.UI.SettingsControl settingsControl;
        private System.Windows.Forms.TabPage tpSettings;
        private HaberturkAnakumandaTicker.UI.ControlPanelControl controlPanel;
        private System.Windows.Forms.TabPage tpGelismis;
        private System.Windows.Forms.TabControl tabYonetim;
        private HaberturkAnakumandaTicker.UI.PlaylistControl playlistControl;
        private HaberturkAnakumandaTicker.UI.QuickBroadcastControl quickSonDakika;
        private HaberturkAnakumandaTicker.UI.QuickBroadcastControl quickBirazdan;
        private HaberturkAnakumandaTicker.UI.TobleronControl tobleronControl;
        private HaberturkAnakumandaTicker.UI.AzSonraControl _azSonra;
        private HaberturkAnakumandaTicker.UI.SponsorControl _sponsor;
        private HaberturkAnakumandaTicker.UI.GraphicsControl _graphics;
        private System.Windows.Forms.ToolStripStatusLabel lblDbStatus;
        private System.Windows.Forms.ToolStripButton btnDbTest;
        private System.Windows.Forms.ToolStripStatusLabel lblVizStatus;
        private System.Windows.Forms.ToolStripButton btnGuide;
        private System.Windows.Forms.StatusStrip statusMain;
    }
}
