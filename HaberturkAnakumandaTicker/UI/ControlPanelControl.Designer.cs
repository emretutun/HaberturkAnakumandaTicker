namespace HaberturkAnakumandaTicker.UI
{
    partial class ControlPanelControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlConnection = new System.Windows.Forms.Panel();
            this.btnTickerConnect = new System.Windows.Forms.Button();
            this.lblTickerStatus = new System.Windows.Forms.Label();
            this.chkAllowWrite = new System.Windows.Forms.CheckBox();
            this.chkLegacyTr = new System.Windows.Forms.CheckBox();
            this.pnlBands = new System.Windows.Forms.Panel();
            this.lblBandTitle = new System.Windows.Forms.Label();
            this.tblBands = new System.Windows.Forms.TableLayoutPanel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblMain = new System.Windows.Forms.Label();
            this.btnSendMain = new System.Windows.Forms.Button();
            this.btnMainIn = new System.Windows.Forms.Button();
            this.btnMainOut = new System.Windows.Forms.Button();
            this.btnMainClear = new System.Windows.Forms.Button();
            this.pnlSdTek = new System.Windows.Forms.Panel();
            this.lblSdTek = new System.Windows.Forms.Label();
            this.btnSdTekSend = new System.Windows.Forms.Button();
            this.btnSdTekIn = new System.Windows.Forms.Button();
            this.btnSdTekOut = new System.Windows.Forms.Button();
            this.btnSdTekClear = new System.Windows.Forms.Button();
            this.pnlBirazdan = new System.Windows.Forms.Panel();
            this.lblBirazdan = new System.Windows.Forms.Label();
            this.btnBirazdanSend = new System.Windows.Forms.Button();
            this.btnBirazdanIn = new System.Windows.Forms.Button();
            this.btnBirazdanOut = new System.Windows.Forms.Button();
            this.btnBirazdanClear = new System.Windows.Forms.Button();
            this.pnlSdKj = new System.Windows.Forms.Panel();
            this.lblSdKj = new System.Windows.Forms.Label();
            this.btnSdKjSend = new System.Windows.Forms.Button();
            this.btnSdKjIn = new System.Windows.Forms.Button();
            this.btnSdKjOut = new System.Windows.Forms.Button();
            this.btnSdKjClear = new System.Windows.Forms.Button();
            this.pnlSdCift = new System.Windows.Forms.Panel();
            this.lblSdCift = new System.Windows.Forms.Label();
            this.btnSdCiftSend = new System.Windows.Forms.Button();
            this.btnSdCiftIn = new System.Windows.Forms.Button();
            this.btnSdCiftOut = new System.Windows.Forms.Button();
            this.btnSdCiftClear = new System.Windows.Forms.Button();
            this.pnlLog = new System.Windows.Forms.Panel();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.lblLastEvent = new System.Windows.Forms.Label();
            this.pnlConnection.SuspendLayout();
            this.pnlBands.SuspendLayout();
            this.tblBands.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSdTek.SuspendLayout();
            this.pnlBirazdan.SuspendLayout();
            this.pnlSdKj.SuspendLayout();
            this.pnlSdCift.SuspendLayout();
            this.pnlLog.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlConnection
            //
            this.pnlConnection.BackColor = System.Drawing.Color.White;
            this.pnlConnection.Controls.Add(this.btnTickerConnect);
            this.pnlConnection.Controls.Add(this.lblTickerStatus);
            this.pnlConnection.Controls.Add(this.chkAllowWrite);
            this.pnlConnection.Controls.Add(this.chkLegacyTr);
            this.pnlConnection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlConnection.Location = new System.Drawing.Point(12, 12);
            this.pnlConnection.Name = "pnlConnection";
            this.pnlConnection.Size = new System.Drawing.Size(1196, 62);
            this.pnlConnection.TabIndex = 0;
            //
            // btnTickerConnect
            //
            this.btnTickerConnect.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnTickerConnect.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTickerConnect.ForeColor = System.Drawing.Color.White;
            this.btnTickerConnect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnTickerConnect.FlatAppearance.BorderSize = 0;
            this.btnTickerConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTickerConnect.Text = "VizTicker'a bağlan";
            this.btnTickerConnect.UseVisualStyleBackColor = false;
            this.btnTickerConnect.Location = new System.Drawing.Point(14, 12);
            this.btnTickerConnect.Name = "btnTickerConnect";
            this.btnTickerConnect.Size = new System.Drawing.Size(172, 38);
            this.btnTickerConnect.TabIndex = 0;
            this.btnTickerConnect.Click += new System.EventHandler(this.btnTickerConnect_Click);
            //
            // lblTickerStatus
            //
            this.lblTickerStatus.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblTickerStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTickerStatus.AutoEllipsis = true;
            this.lblTickerStatus.Text = "VizTicker bağlı değil";
            this.lblTickerStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTickerStatus.UseMnemonic = false;
            this.lblTickerStatus.Location = new System.Drawing.Point(199, 12);
            this.lblTickerStatus.Name = "lblTickerStatus";
            this.lblTickerStatus.Size = new System.Drawing.Size(201, 38);
            this.lblTickerStatus.TabIndex = 1;
            //
            // chkAllowWrite
            //
            this.chkAllowWrite.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkAllowWrite.Text = "Yazma izni (seçili Viz hedefi)";
            this.chkAllowWrite.UseVisualStyleBackColor = true;
            this.chkAllowWrite.Location = new System.Drawing.Point(410, 12);
            this.chkAllowWrite.Name = "chkAllowWrite";
            this.chkAllowWrite.Size = new System.Drawing.Size(303, 38);
            this.chkAllowWrite.TabIndex = 2;
            this.chkAllowWrite.CheckedChanged += new System.EventHandler(this.chkAllowWrite_CheckedChanged);
            //
            // chkLegacyTr
            //
            this.chkLegacyTr.Text = "Eski Türkçe dönüşümü";
            this.chkLegacyTr.UseVisualStyleBackColor = true;
            this.chkLegacyTr.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkLegacyTr.Location = new System.Drawing.Point(951, 12);
            this.chkLegacyTr.Name = "chkLegacyTr";
            this.chkLegacyTr.Size = new System.Drawing.Size(231, 38);
            this.chkLegacyTr.TabIndex = 3;
            this.chkLegacyTr.CheckedChanged += new System.EventHandler(this.chkLegacyTr_CheckedChanged);
            //
            // pnlBands
            //
            this.pnlBands.BackColor = System.Drawing.Color.White;
            this.pnlBands.Controls.Add(this.tblBands);
            this.pnlBands.Controls.Add(this.lblBandTitle);
            this.pnlBands.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.pnlBands.Location = new System.Drawing.Point(12, 86);
            this.pnlBands.Name = "pnlBands";
            this.pnlBands.Size = new System.Drawing.Size(584, 462);
            this.pnlBands.TabIndex = 1;
            //
            // lblBandTitle
            //
            this.lblBandTitle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblBandTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBandTitle.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblBandTitle.AutoEllipsis = true;
            this.lblBandTitle.Text = "Bant kontrolleri";
            this.lblBandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBandTitle.UseMnemonic = false;
            this.lblBandTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBandTitle.Location = new System.Drawing.Point(0, 0);
            this.lblBandTitle.Name = "lblBandTitle";
            this.lblBandTitle.Size = new System.Drawing.Size(584, 46);
            this.lblBandTitle.TabIndex = 0;
            //
            // tblBands
            //
            this.tblBands.ColumnCount = 1;
            this.tblBands.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblBands.Controls.Add(this.pnlMain, 0, 0);
            this.tblBands.Controls.Add(this.pnlSdTek, 0, 1);
            this.tblBands.Controls.Add(this.pnlBirazdan, 0, 2);
            this.tblBands.Controls.Add(this.pnlSdKj, 0, 3);
            this.tblBands.Controls.Add(this.pnlSdCift, 0, 4);
            this.tblBands.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblBands.RowCount = 5;
            this.tblBands.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblBands.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblBands.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblBands.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblBands.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblBands.Location = new System.Drawing.Point(0, 46);
            this.tblBands.Name = "tblBands";
            this.tblBands.Size = new System.Drawing.Size(584, 416);
            this.tblBands.TabIndex = 1;
            //
            // pnlMain
            //
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.lblMain);
            this.pnlMain.Controls.Add(this.btnSendMain);
            this.pnlMain.Controls.Add(this.btnMainIn);
            this.pnlMain.Controls.Add(this.btnMainOut);
            this.pnlMain.Controls.Add(this.btnMainClear);
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMain.Location = new System.Drawing.Point(0, 19);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(584, 45);
            this.pnlMain.TabIndex = 0;
            //
            // lblMain
            //
            this.lblMain.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMain.AutoEllipsis = true;
            this.lblMain.Text = "Ana bant";
            this.lblMain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMain.UseMnemonic = false;
            this.lblMain.Location = new System.Drawing.Point(13, 3);
            this.lblMain.Name = "lblMain";
            this.lblMain.Size = new System.Drawing.Size(147, 39);
            this.lblMain.TabIndex = 0;
            //
            // btnSendMain
            //
            this.btnSendMain.BackColor = System.Drawing.Color.White;
            this.btnSendMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSendMain.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSendMain.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSendMain.FlatAppearance.BorderSize = 1;
            this.btnSendMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendMain.Text = "DB’den gönder";
            this.btnSendMain.UseVisualStyleBackColor = false;
            this.btnSendMain.Location = new System.Drawing.Point(164, 3);
            this.btnSendMain.Name = "btnSendMain";
            this.btnSendMain.Size = new System.Drawing.Size(139, 39);
            this.btnSendMain.TabIndex = 1;
            this.btnSendMain.Click += new System.EventHandler(this.btnSendMain_Click);
            //
            // btnMainIn
            //
            this.btnMainIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnMainIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMainIn.ForeColor = System.Drawing.Color.White;
            this.btnMainIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnMainIn.FlatAppearance.BorderSize = 0;
            this.btnMainIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainIn.Text = "VER";
            this.btnMainIn.UseVisualStyleBackColor = false;
            this.btnMainIn.Location = new System.Drawing.Point(312, 3);
            this.btnMainIn.Name = "btnMainIn";
            this.btnMainIn.Size = new System.Drawing.Size(70, 39);
            this.btnMainIn.TabIndex = 2;
            this.btnMainIn.Click += new System.EventHandler(this.btnMainIn_Click);
            //
            // btnMainOut
            //
            this.btnMainOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnMainOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMainOut.ForeColor = System.Drawing.Color.White;
            this.btnMainOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnMainOut.FlatAppearance.BorderSize = 0;
            this.btnMainOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainOut.Text = "AL";
            this.btnMainOut.UseVisualStyleBackColor = false;
            this.btnMainOut.Location = new System.Drawing.Point(390, 3);
            this.btnMainOut.Name = "btnMainOut";
            this.btnMainOut.Size = new System.Drawing.Size(70, 39);
            this.btnMainOut.TabIndex = 3;
            this.btnMainOut.Click += new System.EventHandler(this.btnMainOut_Click);
            //
            // btnMainClear
            //
            this.btnMainClear.BackColor = System.Drawing.Color.White;
            this.btnMainClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMainClear.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.btnMainClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnMainClear.FlatAppearance.BorderSize = 1;
            this.btnMainClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainClear.Text = "Temizle";
            this.btnMainClear.UseVisualStyleBackColor = false;
            this.btnMainClear.Location = new System.Drawing.Point(469, 3);
            this.btnMainClear.Name = "btnMainClear";
            this.btnMainClear.Size = new System.Drawing.Size(101, 39);
            this.btnMainClear.TabIndex = 4;
            this.btnMainClear.Click += new System.EventHandler(this.btnMainClear_Click);
            //
            // pnlSdTek
            //
            this.pnlSdTek.BackColor = System.Drawing.Color.White;
            this.pnlSdTek.Controls.Add(this.lblSdTek);
            this.pnlSdTek.Controls.Add(this.btnSdTekSend);
            this.pnlSdTek.Controls.Add(this.btnSdTekIn);
            this.pnlSdTek.Controls.Add(this.btnSdTekOut);
            this.pnlSdTek.Controls.Add(this.btnSdTekClear);
            this.pnlSdTek.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSdTek.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSdTek.Location = new System.Drawing.Point(0, 102);
            this.pnlSdTek.Name = "pnlSdTek";
            this.pnlSdTek.Size = new System.Drawing.Size(584, 45);
            this.pnlSdTek.TabIndex = 1;
            //
            // lblSdTek
            //
            this.lblSdTek.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblSdTek.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSdTek.AutoEllipsis = true;
            this.lblSdTek.Text = "Son dakika tek";
            this.lblSdTek.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSdTek.UseMnemonic = false;
            this.lblSdTek.Location = new System.Drawing.Point(13, 3);
            this.lblSdTek.Name = "lblSdTek";
            this.lblSdTek.Size = new System.Drawing.Size(147, 39);
            this.lblSdTek.TabIndex = 0;
            //
            // btnSdTekSend
            //
            this.btnSdTekSend.BackColor = System.Drawing.Color.White;
            this.btnSdTekSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdTekSend.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSdTekSend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdTekSend.FlatAppearance.BorderSize = 1;
            this.btnSdTekSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdTekSend.Text = "DB’den gönder";
            this.btnSdTekSend.UseVisualStyleBackColor = false;
            this.btnSdTekSend.Location = new System.Drawing.Point(164, 3);
            this.btnSdTekSend.Name = "btnSdTekSend";
            this.btnSdTekSend.Size = new System.Drawing.Size(139, 39);
            this.btnSdTekSend.TabIndex = 1;
            this.btnSdTekSend.Click += new System.EventHandler(this.btnSdTekSend_Click);
            //
            // btnSdTekIn
            //
            this.btnSdTekIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnSdTekIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdTekIn.ForeColor = System.Drawing.Color.White;
            this.btnSdTekIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdTekIn.FlatAppearance.BorderSize = 0;
            this.btnSdTekIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdTekIn.Text = "VER";
            this.btnSdTekIn.UseVisualStyleBackColor = false;
            this.btnSdTekIn.Location = new System.Drawing.Point(312, 3);
            this.btnSdTekIn.Name = "btnSdTekIn";
            this.btnSdTekIn.Size = new System.Drawing.Size(70, 39);
            this.btnSdTekIn.TabIndex = 2;
            this.btnSdTekIn.Click += new System.EventHandler(this.btnSdTekIn_Click);
            //
            // btnSdTekOut
            //
            this.btnSdTekOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnSdTekOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdTekOut.ForeColor = System.Drawing.Color.White;
            this.btnSdTekOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdTekOut.FlatAppearance.BorderSize = 0;
            this.btnSdTekOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdTekOut.Text = "AL";
            this.btnSdTekOut.UseVisualStyleBackColor = false;
            this.btnSdTekOut.Location = new System.Drawing.Point(390, 3);
            this.btnSdTekOut.Name = "btnSdTekOut";
            this.btnSdTekOut.Size = new System.Drawing.Size(70, 39);
            this.btnSdTekOut.TabIndex = 3;
            this.btnSdTekOut.Click += new System.EventHandler(this.btnSdTekOut_Click);
            //
            // btnSdTekClear
            //
            this.btnSdTekClear.BackColor = System.Drawing.Color.White;
            this.btnSdTekClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdTekClear.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.btnSdTekClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdTekClear.FlatAppearance.BorderSize = 1;
            this.btnSdTekClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdTekClear.Text = "Temizle";
            this.btnSdTekClear.UseVisualStyleBackColor = false;
            this.btnSdTekClear.Location = new System.Drawing.Point(469, 3);
            this.btnSdTekClear.Name = "btnSdTekClear";
            this.btnSdTekClear.Size = new System.Drawing.Size(101, 39);
            this.btnSdTekClear.TabIndex = 4;
            this.btnSdTekClear.Click += new System.EventHandler(this.btnSdTekClear_Click);
            //
            // pnlBirazdan
            //
            this.pnlBirazdan.BackColor = System.Drawing.Color.White;
            this.pnlBirazdan.Controls.Add(this.lblBirazdan);
            this.pnlBirazdan.Controls.Add(this.btnBirazdanSend);
            this.pnlBirazdan.Controls.Add(this.btnBirazdanIn);
            this.pnlBirazdan.Controls.Add(this.btnBirazdanOut);
            this.pnlBirazdan.Controls.Add(this.btnBirazdanClear);
            this.pnlBirazdan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBirazdan.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBirazdan.Location = new System.Drawing.Point(0, 185);
            this.pnlBirazdan.Name = "pnlBirazdan";
            this.pnlBirazdan.Size = new System.Drawing.Size(584, 45);
            this.pnlBirazdan.TabIndex = 2;
            //
            // lblBirazdan
            //
            this.lblBirazdan.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblBirazdan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBirazdan.AutoEllipsis = true;
            this.lblBirazdan.Text = "Birazdan";
            this.lblBirazdan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBirazdan.UseMnemonic = false;
            this.lblBirazdan.Location = new System.Drawing.Point(13, 3);
            this.lblBirazdan.Name = "lblBirazdan";
            this.lblBirazdan.Size = new System.Drawing.Size(147, 39);
            this.lblBirazdan.TabIndex = 0;
            //
            // btnBirazdanSend
            //
            this.btnBirazdanSend.BackColor = System.Drawing.Color.White;
            this.btnBirazdanSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBirazdanSend.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnBirazdanSend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnBirazdanSend.FlatAppearance.BorderSize = 1;
            this.btnBirazdanSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBirazdanSend.Text = "DB’den gönder";
            this.btnBirazdanSend.UseVisualStyleBackColor = false;
            this.btnBirazdanSend.Location = new System.Drawing.Point(164, 3);
            this.btnBirazdanSend.Name = "btnBirazdanSend";
            this.btnBirazdanSend.Size = new System.Drawing.Size(139, 39);
            this.btnBirazdanSend.TabIndex = 1;
            this.btnBirazdanSend.Click += new System.EventHandler(this.btnBirazdanSend_Click);
            //
            // btnBirazdanIn
            //
            this.btnBirazdanIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnBirazdanIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBirazdanIn.ForeColor = System.Drawing.Color.White;
            this.btnBirazdanIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnBirazdanIn.FlatAppearance.BorderSize = 0;
            this.btnBirazdanIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBirazdanIn.Text = "VER";
            this.btnBirazdanIn.UseVisualStyleBackColor = false;
            this.btnBirazdanIn.Location = new System.Drawing.Point(312, 3);
            this.btnBirazdanIn.Name = "btnBirazdanIn";
            this.btnBirazdanIn.Size = new System.Drawing.Size(70, 39);
            this.btnBirazdanIn.TabIndex = 2;
            this.btnBirazdanIn.Click += new System.EventHandler(this.btnBirazdanIn_Click);
            //
            // btnBirazdanOut
            //
            this.btnBirazdanOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnBirazdanOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBirazdanOut.ForeColor = System.Drawing.Color.White;
            this.btnBirazdanOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnBirazdanOut.FlatAppearance.BorderSize = 0;
            this.btnBirazdanOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBirazdanOut.Text = "AL";
            this.btnBirazdanOut.UseVisualStyleBackColor = false;
            this.btnBirazdanOut.Location = new System.Drawing.Point(390, 3);
            this.btnBirazdanOut.Name = "btnBirazdanOut";
            this.btnBirazdanOut.Size = new System.Drawing.Size(70, 39);
            this.btnBirazdanOut.TabIndex = 3;
            this.btnBirazdanOut.Click += new System.EventHandler(this.btnBirazdanOut_Click);
            //
            // btnBirazdanClear
            //
            this.btnBirazdanClear.BackColor = System.Drawing.Color.White;
            this.btnBirazdanClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBirazdanClear.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.btnBirazdanClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnBirazdanClear.FlatAppearance.BorderSize = 1;
            this.btnBirazdanClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBirazdanClear.Text = "Temizle";
            this.btnBirazdanClear.UseVisualStyleBackColor = false;
            this.btnBirazdanClear.Location = new System.Drawing.Point(469, 3);
            this.btnBirazdanClear.Name = "btnBirazdanClear";
            this.btnBirazdanClear.Size = new System.Drawing.Size(101, 39);
            this.btnBirazdanClear.TabIndex = 4;
            this.btnBirazdanClear.Click += new System.EventHandler(this.btnBirazdanClear_Click);
            //
            // pnlSdKj
            //
            this.pnlSdKj.BackColor = System.Drawing.Color.White;
            this.pnlSdKj.Controls.Add(this.lblSdKj);
            this.pnlSdKj.Controls.Add(this.btnSdKjSend);
            this.pnlSdKj.Controls.Add(this.btnSdKjIn);
            this.pnlSdKj.Controls.Add(this.btnSdKjOut);
            this.pnlSdKj.Controls.Add(this.btnSdKjClear);
            this.pnlSdKj.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSdKj.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSdKj.Location = new System.Drawing.Point(0, 268);
            this.pnlSdKj.Name = "pnlSdKj";
            this.pnlSdKj.Size = new System.Drawing.Size(584, 45);
            this.pnlSdKj.TabIndex = 3;
            //
            // lblSdKj
            //
            this.lblSdKj.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblSdKj.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSdKj.AutoEllipsis = true;
            this.lblSdKj.Text = "Son dakika KJ";
            this.lblSdKj.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSdKj.UseMnemonic = false;
            this.lblSdKj.Location = new System.Drawing.Point(13, 3);
            this.lblSdKj.Name = "lblSdKj";
            this.lblSdKj.Size = new System.Drawing.Size(147, 39);
            this.lblSdKj.TabIndex = 0;
            //
            // btnSdKjSend
            //
            this.btnSdKjSend.BackColor = System.Drawing.Color.White;
            this.btnSdKjSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdKjSend.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSdKjSend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdKjSend.FlatAppearance.BorderSize = 1;
            this.btnSdKjSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdKjSend.Text = "DB’den gönder";
            this.btnSdKjSend.UseVisualStyleBackColor = false;
            this.btnSdKjSend.Location = new System.Drawing.Point(164, 3);
            this.btnSdKjSend.Name = "btnSdKjSend";
            this.btnSdKjSend.Size = new System.Drawing.Size(139, 39);
            this.btnSdKjSend.TabIndex = 1;
            this.btnSdKjSend.Click += new System.EventHandler(this.btnSdKjSend_Click);
            //
            // btnSdKjIn
            //
            this.btnSdKjIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnSdKjIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdKjIn.ForeColor = System.Drawing.Color.White;
            this.btnSdKjIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdKjIn.FlatAppearance.BorderSize = 0;
            this.btnSdKjIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdKjIn.Text = "VER";
            this.btnSdKjIn.UseVisualStyleBackColor = false;
            this.btnSdKjIn.Location = new System.Drawing.Point(312, 3);
            this.btnSdKjIn.Name = "btnSdKjIn";
            this.btnSdKjIn.Size = new System.Drawing.Size(70, 39);
            this.btnSdKjIn.TabIndex = 2;
            this.btnSdKjIn.Click += new System.EventHandler(this.btnSdKjIn_Click);
            //
            // btnSdKjOut
            //
            this.btnSdKjOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnSdKjOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdKjOut.ForeColor = System.Drawing.Color.White;
            this.btnSdKjOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdKjOut.FlatAppearance.BorderSize = 0;
            this.btnSdKjOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdKjOut.Text = "AL";
            this.btnSdKjOut.UseVisualStyleBackColor = false;
            this.btnSdKjOut.Location = new System.Drawing.Point(390, 3);
            this.btnSdKjOut.Name = "btnSdKjOut";
            this.btnSdKjOut.Size = new System.Drawing.Size(70, 39);
            this.btnSdKjOut.TabIndex = 3;
            this.btnSdKjOut.Click += new System.EventHandler(this.btnSdKjOut_Click);
            //
            // btnSdKjClear
            //
            this.btnSdKjClear.BackColor = System.Drawing.Color.White;
            this.btnSdKjClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdKjClear.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.btnSdKjClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdKjClear.FlatAppearance.BorderSize = 1;
            this.btnSdKjClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdKjClear.Text = "Temizle";
            this.btnSdKjClear.UseVisualStyleBackColor = false;
            this.btnSdKjClear.Location = new System.Drawing.Point(469, 3);
            this.btnSdKjClear.Name = "btnSdKjClear";
            this.btnSdKjClear.Size = new System.Drawing.Size(101, 39);
            this.btnSdKjClear.TabIndex = 4;
            this.btnSdKjClear.Click += new System.EventHandler(this.btnSdKjClear_Click);
            //
            // pnlSdCift
            //
            this.pnlSdCift.BackColor = System.Drawing.Color.White;
            this.pnlSdCift.Controls.Add(this.lblSdCift);
            this.pnlSdCift.Controls.Add(this.btnSdCiftSend);
            this.pnlSdCift.Controls.Add(this.btnSdCiftIn);
            this.pnlSdCift.Controls.Add(this.btnSdCiftOut);
            this.pnlSdCift.Controls.Add(this.btnSdCiftClear);
            this.pnlSdCift.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSdCift.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSdCift.Location = new System.Drawing.Point(0, 351);
            this.pnlSdCift.Name = "pnlSdCift";
            this.pnlSdCift.Size = new System.Drawing.Size(584, 45);
            this.pnlSdCift.TabIndex = 4;
            //
            // lblSdCift
            //
            this.lblSdCift.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblSdCift.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSdCift.AutoEllipsis = true;
            this.lblSdCift.Text = "Son dakika çift";
            this.lblSdCift.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSdCift.UseMnemonic = false;
            this.lblSdCift.Location = new System.Drawing.Point(13, 3);
            this.lblSdCift.Name = "lblSdCift";
            this.lblSdCift.Size = new System.Drawing.Size(147, 39);
            this.lblSdCift.TabIndex = 0;
            //
            // btnSdCiftSend
            //
            this.btnSdCiftSend.BackColor = System.Drawing.Color.White;
            this.btnSdCiftSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdCiftSend.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSdCiftSend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdCiftSend.FlatAppearance.BorderSize = 1;
            this.btnSdCiftSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdCiftSend.Text = "DB’den gönder";
            this.btnSdCiftSend.UseVisualStyleBackColor = false;
            this.btnSdCiftSend.Location = new System.Drawing.Point(164, 3);
            this.btnSdCiftSend.Name = "btnSdCiftSend";
            this.btnSdCiftSend.Size = new System.Drawing.Size(139, 39);
            this.btnSdCiftSend.TabIndex = 1;
            this.btnSdCiftSend.Click += new System.EventHandler(this.btnSdCiftSend_Click);
            //
            // btnSdCiftIn
            //
            this.btnSdCiftIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnSdCiftIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdCiftIn.ForeColor = System.Drawing.Color.White;
            this.btnSdCiftIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdCiftIn.FlatAppearance.BorderSize = 0;
            this.btnSdCiftIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdCiftIn.Text = "VER";
            this.btnSdCiftIn.UseVisualStyleBackColor = false;
            this.btnSdCiftIn.Location = new System.Drawing.Point(312, 3);
            this.btnSdCiftIn.Name = "btnSdCiftIn";
            this.btnSdCiftIn.Size = new System.Drawing.Size(70, 39);
            this.btnSdCiftIn.TabIndex = 2;
            this.btnSdCiftIn.Click += new System.EventHandler(this.btnSdCiftIn_Click);
            //
            // btnSdCiftOut
            //
            this.btnSdCiftOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnSdCiftOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdCiftOut.ForeColor = System.Drawing.Color.White;
            this.btnSdCiftOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdCiftOut.FlatAppearance.BorderSize = 0;
            this.btnSdCiftOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdCiftOut.Text = "AL";
            this.btnSdCiftOut.UseVisualStyleBackColor = false;
            this.btnSdCiftOut.Location = new System.Drawing.Point(390, 3);
            this.btnSdCiftOut.Name = "btnSdCiftOut";
            this.btnSdCiftOut.Size = new System.Drawing.Size(70, 39);
            this.btnSdCiftOut.TabIndex = 3;
            this.btnSdCiftOut.Click += new System.EventHandler(this.btnSdCiftOut_Click);
            //
            // btnSdCiftClear
            //
            this.btnSdCiftClear.BackColor = System.Drawing.Color.White;
            this.btnSdCiftClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSdCiftClear.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.btnSdCiftClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSdCiftClear.FlatAppearance.BorderSize = 1;
            this.btnSdCiftClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSdCiftClear.Text = "Temizle";
            this.btnSdCiftClear.UseVisualStyleBackColor = false;
            this.btnSdCiftClear.Location = new System.Drawing.Point(469, 3);
            this.btnSdCiftClear.Name = "btnSdCiftClear";
            this.btnSdCiftClear.Size = new System.Drawing.Size(101, 39);
            this.btnSdCiftClear.TabIndex = 4;
            this.btnSdCiftClear.Click += new System.EventHandler(this.btnSdCiftClear_Click);
            //
            // pnlLog
            //
            this.pnlLog.BackColor = System.Drawing.Color.White;
            this.pnlLog.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.pnlLog.Controls.Add(this.lstLog);
            this.pnlLog.Controls.Add(this.lblLastEvent);
            this.pnlLog.Controls.Add(this.lblLogTitle);
            this.pnlLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.pnlLog.Location = new System.Drawing.Point(608, 86);
            this.pnlLog.Name = "pnlLog";
            this.pnlLog.Size = new System.Drawing.Size(600, 462);
            this.pnlLog.TabIndex = 2;
            //
            // lblLogTitle
            //
            this.lblLogTitle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLogTitle.AutoEllipsis = true;
            this.lblLogTitle.Text = "İşlem günlüğü";
            this.lblLogTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLogTitle.UseMnemonic = false;
            this.lblLogTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogTitle.Location = new System.Drawing.Point(12, 0);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Size = new System.Drawing.Size(576, 46);
            this.lblLogTitle.TabIndex = 0;
            //
            // lstLog
            //
            this.lstLog.BackColor = System.Drawing.Color.FromArgb(247, 249, 252);
            this.lstLog.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lstLog.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstLog.FormattingEnabled = true;
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.IntegralHeight = false;
            this.lstLog.ItemHeight = 18;
            this.lstLog.Location = new System.Drawing.Point(12, 46);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(576, 353);
            this.lstLog.TabIndex = 1;
            //
            // lblLastEvent
            //
            this.lblLastEvent.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblLastEvent.AutoEllipsis = true;
            this.lblLastEvent.Text = "Son ticker olayı bekleniyor";
            this.lblLastEvent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLastEvent.UseMnemonic = false;
            this.lblLastEvent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblLastEvent.Location = new System.Drawing.Point(12, 399);
            this.lblLastEvent.Name = "lblLastEvent";
            this.lblLastEvent.Size = new System.Drawing.Size(576, 63);
            this.lblLastEvent.TabIndex = 2;
            //
            // ControlPanelControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Controls.Add(this.pnlConnection);
            this.Controls.Add(this.pnlBands);
            this.Controls.Add(this.pnlLog);
            this.Name = "ControlPanelControl";
            this.Size = new System.Drawing.Size(1220, 560);
            this.pnlLog.ResumeLayout(false);
            this.pnlSdCift.ResumeLayout(false);
            this.pnlSdKj.ResumeLayout(false);
            this.pnlBirazdan.ResumeLayout(false);
            this.pnlSdTek.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.tblBands.ResumeLayout(false);
            this.pnlBands.ResumeLayout(false);
            this.pnlConnection.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlConnection;
        private System.Windows.Forms.Button btnTickerConnect;
        private System.Windows.Forms.Label lblTickerStatus;
        private System.Windows.Forms.CheckBox chkAllowWrite;
        private System.Windows.Forms.CheckBox chkLegacyTr;
        private System.Windows.Forms.Panel pnlBands;
        private System.Windows.Forms.Label lblBandTitle;
        private System.Windows.Forms.TableLayoutPanel tblBands;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblMain;
        private System.Windows.Forms.Button btnSendMain;
        private System.Windows.Forms.Button btnMainIn;
        private System.Windows.Forms.Button btnMainOut;
        private System.Windows.Forms.Button btnMainClear;
        private System.Windows.Forms.Panel pnlSdTek;
        private System.Windows.Forms.Label lblSdTek;
        private System.Windows.Forms.Button btnSdTekSend;
        private System.Windows.Forms.Button btnSdTekIn;
        private System.Windows.Forms.Button btnSdTekOut;
        private System.Windows.Forms.Button btnSdTekClear;
        private System.Windows.Forms.Panel pnlBirazdan;
        private System.Windows.Forms.Label lblBirazdan;
        private System.Windows.Forms.Button btnBirazdanSend;
        private System.Windows.Forms.Button btnBirazdanIn;
        private System.Windows.Forms.Button btnBirazdanOut;
        private System.Windows.Forms.Button btnBirazdanClear;
        private System.Windows.Forms.Panel pnlSdKj;
        private System.Windows.Forms.Label lblSdKj;
        private System.Windows.Forms.Button btnSdKjSend;
        private System.Windows.Forms.Button btnSdKjIn;
        private System.Windows.Forms.Button btnSdKjOut;
        private System.Windows.Forms.Button btnSdKjClear;
        private System.Windows.Forms.Panel pnlSdCift;
        private System.Windows.Forms.Label lblSdCift;
        private System.Windows.Forms.Button btnSdCiftSend;
        private System.Windows.Forms.Button btnSdCiftIn;
        private System.Windows.Forms.Button btnSdCiftOut;
        private System.Windows.Forms.Button btnSdCiftClear;
        private System.Windows.Forms.Panel pnlLog;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblLastEvent;
    }
}
