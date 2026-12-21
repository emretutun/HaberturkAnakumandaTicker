namespace HaberturkAnakumandaTicker.UI
{
    partial class GraphicsControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tmrTransition = new System.Windows.Forms.Timer(this.components);
            this.lblGroup = new System.Windows.Forms.Label();
            this.lblLive = new System.Windows.Forms.Label();
            this.txtLive = new System.Windows.Forms.TextBox();
            this.lblLiveState = new System.Windows.Forms.Label();
            this.btnLiveIn = new System.Windows.Forms.Button();
            this.btnLiveOut = new System.Windows.Forms.Button();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblLocationState = new System.Windows.Forms.Label();
            this.btnLocationIn = new System.Windows.Forms.Button();
            this.btnLocationOut = new System.Windows.Forms.Button();
            this.lblTopLeft = new System.Windows.Forms.Label();
            this.txtTopLeft = new System.Windows.Forms.TextBox();
            this.lblTopLeftState = new System.Windows.Forms.Label();
            this.btnTopLeftIn = new System.Windows.Forms.Button();
            this.btnTopLeftOut = new System.Windows.Forms.Button();
            this.lblSocial = new System.Windows.Forms.Label();
            this.txtSocial = new System.Windows.Forms.TextBox();
            this.lblSocialState = new System.Windows.Forms.Label();
            this.btnSocialIn = new System.Windows.Forms.Button();
            this.btnSocialOut = new System.Windows.Forms.Button();
            this.lblClock = new System.Windows.Forms.Label();
            this.lblClockState = new System.Windows.Forms.Label();
            this.btnClockIn = new System.Windows.Forms.Button();
            this.btnClockOut = new System.Windows.Forms.Button();
            this.lblElection = new System.Windows.Forms.Label();
            this.lblElectionState = new System.Windows.Forms.Label();
            this.btnElectionIn = new System.Windows.Forms.Button();
            this.btnElectionOut = new System.Windows.Forms.Button();
            this.lblOctober = new System.Windows.Forms.Label();
            this.lblOctoberState = new System.Windows.Forms.Label();
            this.btnOctoberIn = new System.Windows.Forms.Button();
            this.btnOctoberOut = new System.Windows.Forms.Button();
            this.lblMourning = new System.Windows.Forms.Label();
            this.lblMourningState = new System.Windows.Forms.Label();
            this.btnMourningIn = new System.Windows.Forms.Button();
            this.btnMourningOut = new System.Windows.Forms.Button();
            this.lblAdBreak = new System.Windows.Forms.Label();
            this.lblAdBreakState = new System.Windows.Forms.Label();
            this.btnAdBreakIn = new System.Windows.Forms.Button();
            this.btnAdBreakOut = new System.Windows.Forms.Button();
            this.lblSigns = new System.Windows.Forms.Label();
            this.lblSignsState = new System.Windows.Forms.Label();
            this.btnSignsIn = new System.Windows.Forms.Button();
            this.btnSignsOut = new System.Windows.Forms.Button();
            this.flowSigns = new System.Windows.Forms.Panel();
            this.chkGeneral = new System.Windows.Forms.CheckBox();
            this.chkAge7 = new System.Windows.Forms.CheckBox();
            this.chkAge13 = new System.Windows.Forms.CheckBox();
            this.chkAge18 = new System.Windows.Forms.CheckBox();
            this.chkViolence = new System.Windows.Forms.CheckBox();
            this.chkAdult = new System.Windows.Forms.CheckBox();
            this.chkNegative = new System.Windows.Forms.CheckBox();
            this.flowSigns.SuspendLayout();
            this.SuspendLayout();
            //
            // tmrTransition
            //
            this.tmrTransition.Interval = 150;
            this.tmrTransition.Tick += new System.EventHandler(this.tmrTransition_Tick);
            //
            // lblGroup
            //
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblGroup.Location = new System.Drawing.Point(0, 0);
            this.lblGroup.Size = new System.Drawing.Size(410, 28);
            this.lblGroup.TabIndex = 0;
            this.lblGroup.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGroup.AutoEllipsis = true;
            this.lblGroup.ForeColor = System.Drawing.Color.White;
            this.lblGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGroup.UseMnemonic = false;
            this.lblGroup.Text = "GRAFİKLER VE MODLAR";
            this.lblGroup.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.lblGroup.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            //
            // lblLive
            //
            this.lblLive.AutoEllipsis = true;
            this.lblLive.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblLive.Text = "Canlı";
            this.lblLive.UseMnemonic = false;
            this.lblLive.Name = "lblLive";
            this.lblLive.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblLive.Location = new System.Drawing.Point(8, 33);
            this.lblLive.Size = new System.Drawing.Size(91, 29);
            this.lblLive.TabIndex = 1;
            this.lblLive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtLive
            //
            this.txtLive.AccessibleName = "Canlı metni";
            this.txtLive.BackColor = System.Drawing.Color.White;
            this.txtLive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLive.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.txtLive.Text = "CANLI";
            this.txtLive.Name = "txtLive";
            this.txtLive.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtLive.Location = new System.Drawing.Point(101, 36);
            this.txtLive.Size = new System.Drawing.Size(78, 23);
            this.txtLive.TabIndex = 2;
            this.txtLive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblLiveState
            //
            this.lblLiveState.AutoEllipsis = true;
            this.lblLiveState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblLiveState.Text = "●  Bekliyor";
            this.lblLiveState.UseMnemonic = false;
            this.lblLiveState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblLiveState.Name = "lblLiveState";
            this.lblLiveState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblLiveState.Location = new System.Drawing.Point(184, 33);
            this.lblLiveState.Size = new System.Drawing.Size(88, 29);
            this.lblLiveState.TabIndex = 3;
            this.lblLiveState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLiveState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnLiveIn
            //
            this.btnLiveIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnLiveIn.FlatAppearance.BorderSize = 0;
            this.btnLiveIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiveIn.ForeColor = System.Drawing.Color.White;
            this.btnLiveIn.Text = "VER";
            this.btnLiveIn.UseVisualStyleBackColor = false;
            this.btnLiveIn.AccessibleName = "Canlı ver";
            this.btnLiveIn.Name = "btnLiveIn";
            this.btnLiveIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLiveIn.Location = new System.Drawing.Point(277, 33);
            this.btnLiveIn.Size = new System.Drawing.Size(60, 29);
            this.btnLiveIn.TabIndex = 4;
            this.btnLiveIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnLiveOut
            //
            this.btnLiveOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnLiveOut.FlatAppearance.BorderSize = 0;
            this.btnLiveOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiveOut.ForeColor = System.Drawing.Color.White;
            this.btnLiveOut.Text = "AL";
            this.btnLiveOut.UseVisualStyleBackColor = false;
            this.btnLiveOut.AccessibleName = "Canlı al";
            this.btnLiveOut.Name = "btnLiveOut";
            this.btnLiveOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLiveOut.Location = new System.Drawing.Point(342, 33);
            this.btnLiveOut.Size = new System.Drawing.Size(60, 29);
            this.btnLiveOut.TabIndex = 5;
            this.btnLiveOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblLocation
            //
            this.lblLocation.AutoEllipsis = true;
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblLocation.Text = "Lokasyon";
            this.lblLocation.UseMnemonic = false;
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblLocation.Location = new System.Drawing.Point(8, 69);
            this.lblLocation.Size = new System.Drawing.Size(91, 29);
            this.lblLocation.TabIndex = 6;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtLocation
            //
            this.txtLocation.AccessibleName = "Lokasyon metni";
            this.txtLocation.BackColor = System.Drawing.Color.White;
            this.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLocation.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtLocation.Location = new System.Drawing.Point(101, 72);
            this.txtLocation.Size = new System.Drawing.Size(78, 23);
            this.txtLocation.TabIndex = 7;
            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblLocationState
            //
            this.lblLocationState.AutoEllipsis = true;
            this.lblLocationState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblLocationState.Text = "●  Bekliyor";
            this.lblLocationState.UseMnemonic = false;
            this.lblLocationState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblLocationState.Name = "lblLocationState";
            this.lblLocationState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblLocationState.Location = new System.Drawing.Point(184, 69);
            this.lblLocationState.Size = new System.Drawing.Size(88, 29);
            this.lblLocationState.TabIndex = 8;
            this.lblLocationState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLocationState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnLocationIn
            //
            this.btnLocationIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnLocationIn.FlatAppearance.BorderSize = 0;
            this.btnLocationIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocationIn.ForeColor = System.Drawing.Color.White;
            this.btnLocationIn.Text = "VER";
            this.btnLocationIn.UseVisualStyleBackColor = false;
            this.btnLocationIn.AccessibleName = "Lokasyon ver";
            this.btnLocationIn.Name = "btnLocationIn";
            this.btnLocationIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLocationIn.Location = new System.Drawing.Point(277, 69);
            this.btnLocationIn.Size = new System.Drawing.Size(60, 29);
            this.btnLocationIn.TabIndex = 9;
            this.btnLocationIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnLocationOut
            //
            this.btnLocationOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnLocationOut.FlatAppearance.BorderSize = 0;
            this.btnLocationOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocationOut.ForeColor = System.Drawing.Color.White;
            this.btnLocationOut.Text = "AL";
            this.btnLocationOut.UseVisualStyleBackColor = false;
            this.btnLocationOut.AccessibleName = "Lokasyon al";
            this.btnLocationOut.Name = "btnLocationOut";
            this.btnLocationOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnLocationOut.Location = new System.Drawing.Point(342, 69);
            this.btnLocationOut.Size = new System.Drawing.Size(60, 29);
            this.btnLocationOut.TabIndex = 10;
            this.btnLocationOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblTopLeft
            //
            this.lblTopLeft.AutoEllipsis = true;
            this.lblTopLeft.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblTopLeft.Text = "Sol üst yazı";
            this.lblTopLeft.UseMnemonic = false;
            this.lblTopLeft.Name = "lblTopLeft";
            this.lblTopLeft.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblTopLeft.Location = new System.Drawing.Point(8, 105);
            this.lblTopLeft.Size = new System.Drawing.Size(91, 29);
            this.lblTopLeft.TabIndex = 11;
            this.lblTopLeft.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTopLeft.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTopLeft
            //
            this.txtTopLeft.AccessibleName = "Sol üst yazı metni";
            this.txtTopLeft.BackColor = System.Drawing.Color.White;
            this.txtTopLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTopLeft.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.txtTopLeft.Text = "SON DURUM";
            this.txtTopLeft.Name = "txtTopLeft";
            this.txtTopLeft.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtTopLeft.Location = new System.Drawing.Point(101, 108);
            this.txtTopLeft.Size = new System.Drawing.Size(78, 23);
            this.txtTopLeft.TabIndex = 12;
            this.txtTopLeft.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblTopLeftState
            //
            this.lblTopLeftState.AutoEllipsis = true;
            this.lblTopLeftState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblTopLeftState.Text = "●  Bekliyor";
            this.lblTopLeftState.UseMnemonic = false;
            this.lblTopLeftState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblTopLeftState.Name = "lblTopLeftState";
            this.lblTopLeftState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblTopLeftState.Location = new System.Drawing.Point(184, 105);
            this.lblTopLeftState.Size = new System.Drawing.Size(88, 29);
            this.lblTopLeftState.TabIndex = 13;
            this.lblTopLeftState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTopLeftState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnTopLeftIn
            //
            this.btnTopLeftIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnTopLeftIn.FlatAppearance.BorderSize = 0;
            this.btnTopLeftIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopLeftIn.ForeColor = System.Drawing.Color.White;
            this.btnTopLeftIn.Text = "VER";
            this.btnTopLeftIn.UseVisualStyleBackColor = false;
            this.btnTopLeftIn.AccessibleName = "Sol üst yazı ver";
            this.btnTopLeftIn.Name = "btnTopLeftIn";
            this.btnTopLeftIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnTopLeftIn.Location = new System.Drawing.Point(277, 105);
            this.btnTopLeftIn.Size = new System.Drawing.Size(60, 29);
            this.btnTopLeftIn.TabIndex = 14;
            this.btnTopLeftIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnTopLeftOut
            //
            this.btnTopLeftOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnTopLeftOut.FlatAppearance.BorderSize = 0;
            this.btnTopLeftOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopLeftOut.ForeColor = System.Drawing.Color.White;
            this.btnTopLeftOut.Text = "AL";
            this.btnTopLeftOut.UseVisualStyleBackColor = false;
            this.btnTopLeftOut.AccessibleName = "Sol üst yazı al";
            this.btnTopLeftOut.Name = "btnTopLeftOut";
            this.btnTopLeftOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnTopLeftOut.Location = new System.Drawing.Point(342, 105);
            this.btnTopLeftOut.Size = new System.Drawing.Size(60, 29);
            this.btnTopLeftOut.TabIndex = 15;
            this.btnTopLeftOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblSocial
            //
            this.lblSocial.AutoEllipsis = true;
            this.lblSocial.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblSocial.Text = "Sosyal medya";
            this.lblSocial.UseMnemonic = false;
            this.lblSocial.Name = "lblSocial";
            this.lblSocial.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblSocial.Location = new System.Drawing.Point(8, 141);
            this.lblSocial.Size = new System.Drawing.Size(91, 29);
            this.lblSocial.TabIndex = 16;
            this.lblSocial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSocial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtSocial
            //
            this.txtSocial.AccessibleName = "Sosyal medya metni";
            this.txtSocial.BackColor = System.Drawing.Color.White;
            this.txtSocial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSocial.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.txtSocial.Text = "@HaberturkTV";
            this.txtSocial.Name = "txtSocial";
            this.txtSocial.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtSocial.Location = new System.Drawing.Point(101, 144);
            this.txtSocial.Size = new System.Drawing.Size(78, 23);
            this.txtSocial.TabIndex = 17;
            this.txtSocial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblSocialState
            //
            this.lblSocialState.AutoEllipsis = true;
            this.lblSocialState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblSocialState.Text = "●  Bekliyor";
            this.lblSocialState.UseMnemonic = false;
            this.lblSocialState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblSocialState.Name = "lblSocialState";
            this.lblSocialState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblSocialState.Location = new System.Drawing.Point(184, 141);
            this.lblSocialState.Size = new System.Drawing.Size(88, 29);
            this.lblSocialState.TabIndex = 18;
            this.lblSocialState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSocialState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnSocialIn
            //
            this.btnSocialIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnSocialIn.FlatAppearance.BorderSize = 0;
            this.btnSocialIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSocialIn.ForeColor = System.Drawing.Color.White;
            this.btnSocialIn.Text = "VER";
            this.btnSocialIn.UseVisualStyleBackColor = false;
            this.btnSocialIn.AccessibleName = "Sosyal medya ver";
            this.btnSocialIn.Name = "btnSocialIn";
            this.btnSocialIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnSocialIn.Location = new System.Drawing.Point(277, 141);
            this.btnSocialIn.Size = new System.Drawing.Size(60, 29);
            this.btnSocialIn.TabIndex = 19;
            this.btnSocialIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnSocialOut
            //
            this.btnSocialOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnSocialOut.FlatAppearance.BorderSize = 0;
            this.btnSocialOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSocialOut.ForeColor = System.Drawing.Color.White;
            this.btnSocialOut.Text = "AL";
            this.btnSocialOut.UseVisualStyleBackColor = false;
            this.btnSocialOut.AccessibleName = "Sosyal medya al";
            this.btnSocialOut.Name = "btnSocialOut";
            this.btnSocialOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnSocialOut.Location = new System.Drawing.Point(342, 141);
            this.btnSocialOut.Size = new System.Drawing.Size(60, 29);
            this.btnSocialOut.TabIndex = 20;
            this.btnSocialOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblClock
            //
            this.lblClock.AutoEllipsis = true;
            this.lblClock.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblClock.Text = "Dijital saat";
            this.lblClock.UseMnemonic = false;
            this.lblClock.Name = "lblClock";
            this.lblClock.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblClock.Location = new System.Drawing.Point(8, 177);
            this.lblClock.Size = new System.Drawing.Size(167, 29);
            this.lblClock.TabIndex = 21;
            this.lblClock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblClockState
            //
            this.lblClockState.AutoEllipsis = true;
            this.lblClockState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblClockState.Text = "●  Bekliyor";
            this.lblClockState.UseMnemonic = false;
            this.lblClockState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblClockState.Name = "lblClockState";
            this.lblClockState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblClockState.Location = new System.Drawing.Point(184, 177);
            this.lblClockState.Size = new System.Drawing.Size(88, 29);
            this.lblClockState.TabIndex = 22;
            this.lblClockState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblClockState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnClockIn
            //
            this.btnClockIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnClockIn.FlatAppearance.BorderSize = 0;
            this.btnClockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClockIn.ForeColor = System.Drawing.Color.White;
            this.btnClockIn.Text = "VER";
            this.btnClockIn.UseVisualStyleBackColor = false;
            this.btnClockIn.AccessibleName = "Dijital saat ver";
            this.btnClockIn.Name = "btnClockIn";
            this.btnClockIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnClockIn.Location = new System.Drawing.Point(277, 177);
            this.btnClockIn.Size = new System.Drawing.Size(60, 29);
            this.btnClockIn.TabIndex = 23;
            this.btnClockIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnClockOut
            //
            this.btnClockOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnClockOut.FlatAppearance.BorderSize = 0;
            this.btnClockOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClockOut.ForeColor = System.Drawing.Color.White;
            this.btnClockOut.Text = "AL";
            this.btnClockOut.UseVisualStyleBackColor = false;
            this.btnClockOut.AccessibleName = "Dijital saat al";
            this.btnClockOut.Name = "btnClockOut";
            this.btnClockOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnClockOut.Location = new System.Drawing.Point(342, 177);
            this.btnClockOut.Size = new System.Drawing.Size(60, 29);
            this.btnClockOut.TabIndex = 24;
            this.btnClockOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblElection
            //
            this.lblElection.AutoEllipsis = true;
            this.lblElection.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblElection.Text = "Seçim sayacı";
            this.lblElection.UseMnemonic = false;
            this.lblElection.Name = "lblElection";
            this.lblElection.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblElection.Location = new System.Drawing.Point(8, 213);
            this.lblElection.Size = new System.Drawing.Size(167, 29);
            this.lblElection.TabIndex = 25;
            this.lblElection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblElection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElectionState
            //
            this.lblElectionState.AutoEllipsis = true;
            this.lblElectionState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblElectionState.Text = "●  Bekliyor";
            this.lblElectionState.UseMnemonic = false;
            this.lblElectionState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblElectionState.Name = "lblElectionState";
            this.lblElectionState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblElectionState.Location = new System.Drawing.Point(184, 213);
            this.lblElectionState.Size = new System.Drawing.Size(88, 29);
            this.lblElectionState.TabIndex = 26;
            this.lblElectionState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblElectionState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnElectionIn
            //
            this.btnElectionIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnElectionIn.FlatAppearance.BorderSize = 0;
            this.btnElectionIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElectionIn.ForeColor = System.Drawing.Color.White;
            this.btnElectionIn.Text = "VER";
            this.btnElectionIn.UseVisualStyleBackColor = false;
            this.btnElectionIn.AccessibleName = "Seçim sayacı ver";
            this.btnElectionIn.Name = "btnElectionIn";
            this.btnElectionIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnElectionIn.Location = new System.Drawing.Point(277, 213);
            this.btnElectionIn.Size = new System.Drawing.Size(60, 29);
            this.btnElectionIn.TabIndex = 27;
            this.btnElectionIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnElectionOut
            //
            this.btnElectionOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnElectionOut.FlatAppearance.BorderSize = 0;
            this.btnElectionOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElectionOut.ForeColor = System.Drawing.Color.White;
            this.btnElectionOut.Text = "AL";
            this.btnElectionOut.UseVisualStyleBackColor = false;
            this.btnElectionOut.AccessibleName = "Seçim sayacı al";
            this.btnElectionOut.Name = "btnElectionOut";
            this.btnElectionOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnElectionOut.Location = new System.Drawing.Point(342, 213);
            this.btnElectionOut.Size = new System.Drawing.Size(60, 29);
            this.btnElectionOut.TabIndex = 28;
            this.btnElectionOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblOctober
            //
            this.lblOctober.AutoEllipsis = true;
            this.lblOctober.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblOctober.Text = "29 Ekim logosu";
            this.lblOctober.UseMnemonic = false;
            this.lblOctober.Name = "lblOctober";
            this.lblOctober.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblOctober.Location = new System.Drawing.Point(8, 249);
            this.lblOctober.Size = new System.Drawing.Size(167, 29);
            this.lblOctober.TabIndex = 29;
            this.lblOctober.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOctober.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOctoberState
            //
            this.lblOctoberState.AutoEllipsis = true;
            this.lblOctoberState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblOctoberState.Text = "●  Bekliyor";
            this.lblOctoberState.UseMnemonic = false;
            this.lblOctoberState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblOctoberState.Name = "lblOctoberState";
            this.lblOctoberState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblOctoberState.Location = new System.Drawing.Point(184, 249);
            this.lblOctoberState.Size = new System.Drawing.Size(88, 29);
            this.lblOctoberState.TabIndex = 30;
            this.lblOctoberState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOctoberState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnOctoberIn
            //
            this.btnOctoberIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnOctoberIn.FlatAppearance.BorderSize = 0;
            this.btnOctoberIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOctoberIn.ForeColor = System.Drawing.Color.White;
            this.btnOctoberIn.Text = "VER";
            this.btnOctoberIn.UseVisualStyleBackColor = false;
            this.btnOctoberIn.AccessibleName = "29 Ekim logosu ver";
            this.btnOctoberIn.Name = "btnOctoberIn";
            this.btnOctoberIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnOctoberIn.Location = new System.Drawing.Point(277, 249);
            this.btnOctoberIn.Size = new System.Drawing.Size(60, 29);
            this.btnOctoberIn.TabIndex = 31;
            this.btnOctoberIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnOctoberOut
            //
            this.btnOctoberOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnOctoberOut.FlatAppearance.BorderSize = 0;
            this.btnOctoberOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOctoberOut.ForeColor = System.Drawing.Color.White;
            this.btnOctoberOut.Text = "AL";
            this.btnOctoberOut.UseVisualStyleBackColor = false;
            this.btnOctoberOut.AccessibleName = "29 Ekim logosu al";
            this.btnOctoberOut.Name = "btnOctoberOut";
            this.btnOctoberOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnOctoberOut.Location = new System.Drawing.Point(342, 249);
            this.btnOctoberOut.Size = new System.Drawing.Size(60, 29);
            this.btnOctoberOut.TabIndex = 32;
            this.btnOctoberOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblMourning
            //
            this.lblMourning.AutoEllipsis = true;
            this.lblMourning.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblMourning.Text = "Yas modu";
            this.lblMourning.UseMnemonic = false;
            this.lblMourning.Name = "lblMourning";
            this.lblMourning.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblMourning.Location = new System.Drawing.Point(8, 285);
            this.lblMourning.Size = new System.Drawing.Size(167, 29);
            this.lblMourning.TabIndex = 33;
            this.lblMourning.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMourning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMourningState
            //
            this.lblMourningState.AutoEllipsis = true;
            this.lblMourningState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblMourningState.Text = "●  Bekliyor";
            this.lblMourningState.UseMnemonic = false;
            this.lblMourningState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblMourningState.Name = "lblMourningState";
            this.lblMourningState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblMourningState.Location = new System.Drawing.Point(184, 285);
            this.lblMourningState.Size = new System.Drawing.Size(88, 29);
            this.lblMourningState.TabIndex = 34;
            this.lblMourningState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMourningState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnMourningIn
            //
            this.btnMourningIn.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnMourningIn.FlatAppearance.BorderSize = 0;
            this.btnMourningIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMourningIn.ForeColor = System.Drawing.Color.White;
            this.btnMourningIn.Text = "AÇ";
            this.btnMourningIn.UseVisualStyleBackColor = false;
            this.btnMourningIn.AccessibleName = "Yas modu aç";
            this.btnMourningIn.Name = "btnMourningIn";
            this.btnMourningIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnMourningIn.Location = new System.Drawing.Point(277, 285);
            this.btnMourningIn.Size = new System.Drawing.Size(60, 29);
            this.btnMourningIn.TabIndex = 35;
            this.btnMourningIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnMourningOut
            //
            this.btnMourningOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnMourningOut.FlatAppearance.BorderSize = 0;
            this.btnMourningOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMourningOut.ForeColor = System.Drawing.Color.White;
            this.btnMourningOut.Text = "KAPAT";
            this.btnMourningOut.UseVisualStyleBackColor = false;
            this.btnMourningOut.AccessibleName = "Yas modu kapat";
            this.btnMourningOut.Name = "btnMourningOut";
            this.btnMourningOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnMourningOut.Location = new System.Drawing.Point(342, 285);
            this.btnMourningOut.Size = new System.Drawing.Size(60, 29);
            this.btnMourningOut.TabIndex = 36;
            this.btnMourningOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblAdBreak
            //
            this.lblAdBreak.AutoEllipsis = true;
            this.lblAdBreak.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblAdBreak.Text = "Reklam geçişi";
            this.lblAdBreak.UseMnemonic = false;
            this.lblAdBreak.Name = "lblAdBreak";
            this.lblAdBreak.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblAdBreak.Location = new System.Drawing.Point(8, 321);
            this.lblAdBreak.Size = new System.Drawing.Size(167, 29);
            this.lblAdBreak.TabIndex = 37;
            this.lblAdBreak.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdBreak.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAdBreakState
            //
            this.lblAdBreakState.AutoEllipsis = true;
            this.lblAdBreakState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblAdBreakState.Text = "●  Bekliyor";
            this.lblAdBreakState.UseMnemonic = false;
            this.lblAdBreakState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblAdBreakState.Name = "lblAdBreakState";
            this.lblAdBreakState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblAdBreakState.Location = new System.Drawing.Point(184, 321);
            this.lblAdBreakState.Size = new System.Drawing.Size(88, 29);
            this.lblAdBreakState.TabIndex = 38;
            this.lblAdBreakState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAdBreakState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnAdBreakIn
            //
            this.btnAdBreakIn.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnAdBreakIn.FlatAppearance.BorderSize = 0;
            this.btnAdBreakIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdBreakIn.ForeColor = System.Drawing.Color.White;
            this.btnAdBreakIn.Text = "AÇ";
            this.btnAdBreakIn.UseVisualStyleBackColor = false;
            this.btnAdBreakIn.AccessibleName = "Reklam geçişi aç";
            this.btnAdBreakIn.Name = "btnAdBreakIn";
            this.btnAdBreakIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnAdBreakIn.Location = new System.Drawing.Point(277, 321);
            this.btnAdBreakIn.Size = new System.Drawing.Size(60, 29);
            this.btnAdBreakIn.TabIndex = 39;
            this.btnAdBreakIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnAdBreakOut
            //
            this.btnAdBreakOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnAdBreakOut.FlatAppearance.BorderSize = 0;
            this.btnAdBreakOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdBreakOut.ForeColor = System.Drawing.Color.White;
            this.btnAdBreakOut.Text = "KAPAT";
            this.btnAdBreakOut.UseVisualStyleBackColor = false;
            this.btnAdBreakOut.AccessibleName = "Reklam geçişi kapat";
            this.btnAdBreakOut.Name = "btnAdBreakOut";
            this.btnAdBreakOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnAdBreakOut.Location = new System.Drawing.Point(342, 321);
            this.btnAdBreakOut.Size = new System.Drawing.Size(60, 29);
            this.btnAdBreakOut.TabIndex = 40;
            this.btnAdBreakOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblSigns
            //
            this.lblSigns.AutoEllipsis = true;
            this.lblSigns.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblSigns.Text = "Akıllı işaretler";
            this.lblSigns.UseMnemonic = false;
            this.lblSigns.Name = "lblSigns";
            this.lblSigns.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblSigns.Location = new System.Drawing.Point(8, 357);
            this.lblSigns.Size = new System.Drawing.Size(167, 29);
            this.lblSigns.TabIndex = 41;
            this.lblSigns.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSigns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSignsState
            //
            this.lblSignsState.AutoEllipsis = true;
            this.lblSignsState.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblSignsState.Text = "●  Bekliyor";
            this.lblSignsState.UseMnemonic = false;
            this.lblSignsState.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblSignsState.Name = "lblSignsState";
            this.lblSignsState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblSignsState.Location = new System.Drawing.Point(184, 357);
            this.lblSignsState.Size = new System.Drawing.Size(88, 29);
            this.lblSignsState.TabIndex = 42;
            this.lblSignsState.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSignsState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnSignsIn
            //
            this.btnSignsIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnSignsIn.FlatAppearance.BorderSize = 0;
            this.btnSignsIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignsIn.ForeColor = System.Drawing.Color.White;
            this.btnSignsIn.Text = "VER";
            this.btnSignsIn.UseVisualStyleBackColor = false;
            this.btnSignsIn.AccessibleName = "Akıllı işaretler ver";
            this.btnSignsIn.Name = "btnSignsIn";
            this.btnSignsIn.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnSignsIn.Location = new System.Drawing.Point(277, 357);
            this.btnSignsIn.Size = new System.Drawing.Size(60, 29);
            this.btnSignsIn.TabIndex = 43;
            this.btnSignsIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnSignsOut
            //
            this.btnSignsOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnSignsOut.FlatAppearance.BorderSize = 0;
            this.btnSignsOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignsOut.ForeColor = System.Drawing.Color.White;
            this.btnSignsOut.Text = "AL";
            this.btnSignsOut.UseVisualStyleBackColor = false;
            this.btnSignsOut.AccessibleName = "Akıllı işaretler al";
            this.btnSignsOut.Name = "btnSignsOut";
            this.btnSignsOut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnSignsOut.Location = new System.Drawing.Point(342, 357);
            this.btnSignsOut.Size = new System.Drawing.Size(60, 29);
            this.btnSignsOut.TabIndex = 44;
            this.btnSignsOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // flowSigns
            //
            this.flowSigns.Name = "flowSigns";
            this.flowSigns.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.flowSigns.Location = new System.Drawing.Point(6, 387);
            this.flowSigns.Size = new System.Drawing.Size(398, 51);
            this.flowSigns.TabIndex = 45;
            this.flowSigns.BackColor = System.Drawing.Color.FromArgb(238, 244, 248);
            //
            // chkGeneral
            //
            this.chkGeneral.Checked = true;
            this.chkGeneral.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGeneral.Tag = "genel_izleyici";
            this.chkGeneral.Text = "Genel izleyici";
            this.chkGeneral.UseVisualStyleBackColor = true;
            this.chkGeneral.Name = "chkGeneral";
            this.chkGeneral.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkGeneral.Location = new System.Drawing.Point(6, 2);
            this.chkGeneral.Size = new System.Drawing.Size(107, 22);
            this.chkGeneral.TabIndex = 46;
            this.chkGeneral.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // chkAge7
            //
            this.chkAge7.Tag = "yas_7";
            this.chkAge7.Text = "7+";
            this.chkAge7.UseVisualStyleBackColor = true;
            this.chkAge7.Name = "chkAge7";
            this.chkAge7.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkAge7.Location = new System.Drawing.Point(120, 2);
            this.chkAge7.Size = new System.Drawing.Size(50, 22);
            this.chkAge7.TabIndex = 47;
            this.chkAge7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // chkAge13
            //
            this.chkAge13.Tag = "yas_13";
            this.chkAge13.Text = "13+";
            this.chkAge13.UseVisualStyleBackColor = true;
            this.chkAge13.Name = "chkAge13";
            this.chkAge13.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkAge13.Location = new System.Drawing.Point(180, 2);
            this.chkAge13.Size = new System.Drawing.Size(55, 22);
            this.chkAge13.TabIndex = 48;
            this.chkAge13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // chkAge18
            //
            this.chkAge18.Tag = "yas_18";
            this.chkAge18.Text = "18+";
            this.chkAge18.UseVisualStyleBackColor = true;
            this.chkAge18.Name = "chkAge18";
            this.chkAge18.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkAge18.Location = new System.Drawing.Point(244, 2);
            this.chkAge18.Size = new System.Drawing.Size(60, 22);
            this.chkAge18.TabIndex = 49;
            this.chkAge18.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // chkViolence
            //
            this.chkViolence.Tag = "siddet";
            this.chkViolence.Text = "Şiddet";
            this.chkViolence.UseVisualStyleBackColor = true;
            this.chkViolence.Name = "chkViolence";
            this.chkViolence.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkViolence.Location = new System.Drawing.Point(6, 25);
            this.chkViolence.Size = new System.Drawing.Size(83, 22);
            this.chkViolence.TabIndex = 50;
            this.chkViolence.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // chkAdult
            //
            this.chkAdult.Tag = "cinsellik";
            this.chkAdult.Text = "Cinsellik";
            this.chkAdult.UseVisualStyleBackColor = true;
            this.chkAdult.Name = "chkAdult";
            this.chkAdult.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkAdult.Location = new System.Drawing.Point(120, 25);
            this.chkAdult.Size = new System.Drawing.Size(85, 22);
            this.chkAdult.TabIndex = 51;
            this.chkAdult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // chkNegative
            //
            this.chkNegative.Tag = "olumsuz";
            this.chkNegative.Text = "Olumsuz örnek";
            this.chkNegative.UseVisualStyleBackColor = true;
            this.chkNegative.Name = "chkNegative";
            this.chkNegative.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkNegative.Location = new System.Drawing.Point(216, 25);
            this.chkNegative.Size = new System.Drawing.Size(127, 22);
            this.chkNegative.TabIndex = 52;
            this.chkNegative.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.flowSigns.Controls.Add(this.chkNegative);
            this.flowSigns.Controls.Add(this.chkAdult);
            this.flowSigns.Controls.Add(this.chkViolence);
            this.flowSigns.Controls.Add(this.chkAge18);
            this.flowSigns.Controls.Add(this.chkAge13);
            this.flowSigns.Controls.Add(this.chkAge7);
            this.flowSigns.Controls.Add(this.chkGeneral);
            this.Controls.Add(this.flowSigns);
            this.Controls.Add(this.btnSignsOut);
            this.Controls.Add(this.btnSignsIn);
            this.Controls.Add(this.lblSignsState);
            this.Controls.Add(this.lblSigns);
            this.Controls.Add(this.btnAdBreakOut);
            this.Controls.Add(this.btnAdBreakIn);
            this.Controls.Add(this.lblAdBreakState);
            this.Controls.Add(this.lblAdBreak);
            this.Controls.Add(this.btnMourningOut);
            this.Controls.Add(this.btnMourningIn);
            this.Controls.Add(this.lblMourningState);
            this.Controls.Add(this.lblMourning);
            this.Controls.Add(this.btnOctoberOut);
            this.Controls.Add(this.btnOctoberIn);
            this.Controls.Add(this.lblOctoberState);
            this.Controls.Add(this.lblOctober);
            this.Controls.Add(this.btnElectionOut);
            this.Controls.Add(this.btnElectionIn);
            this.Controls.Add(this.lblElectionState);
            this.Controls.Add(this.lblElection);
            this.Controls.Add(this.btnClockOut);
            this.Controls.Add(this.btnClockIn);
            this.Controls.Add(this.lblClockState);
            this.Controls.Add(this.lblClock);
            this.Controls.Add(this.btnSocialOut);
            this.Controls.Add(this.btnSocialIn);
            this.Controls.Add(this.lblSocialState);
            this.Controls.Add(this.txtSocial);
            this.Controls.Add(this.lblSocial);
            this.Controls.Add(this.btnTopLeftOut);
            this.Controls.Add(this.btnTopLeftIn);
            this.Controls.Add(this.lblTopLeftState);
            this.Controls.Add(this.txtTopLeft);
            this.Controls.Add(this.lblTopLeft);
            this.Controls.Add(this.btnLocationOut);
            this.Controls.Add(this.btnLocationIn);
            this.Controls.Add(this.lblLocationState);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.btnLiveOut);
            this.Controls.Add(this.btnLiveIn);
            this.Controls.Add(this.lblLiveState);
            this.Controls.Add(this.txtLive);
            this.Controls.Add(this.lblLive);
            this.Controls.Add(this.lblGroup);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.Name = "GraphicsControl";
            this.Size = new System.Drawing.Size(410, 444);
            this.txtLive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGraphic_KeyDown);
            this.btnLiveIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnLiveOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.txtLocation.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGraphic_KeyDown);
            this.btnLocationIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnLocationOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.txtTopLeft.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGraphic_KeyDown);
            this.btnTopLeftIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnTopLeftOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.txtSocial.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGraphic_KeyDown);
            this.btnSocialIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnSocialOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.btnClockIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnClockOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.btnElectionIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnElectionOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.btnOctoberIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnOctoberOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.btnMourningIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnMourningOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.btnAdBreakIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnAdBreakOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.btnSignsIn.Click += new System.EventHandler(this.btnGraphicIn_Click);
            this.btnSignsOut.Click += new System.EventHandler(this.btnGraphicOut_Click);
            this.flowSigns.ResumeLayout(false);
            this.flowSigns.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer tmrTransition;
        private System.Windows.Forms.Label lblGroup;
        private System.Windows.Forms.Label lblLive;
        private System.Windows.Forms.TextBox txtLive;
        private System.Windows.Forms.Label lblLiveState;
        private System.Windows.Forms.Button btnLiveIn;
        private System.Windows.Forms.Button btnLiveOut;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblLocationState;
        private System.Windows.Forms.Button btnLocationIn;
        private System.Windows.Forms.Button btnLocationOut;
        private System.Windows.Forms.Label lblTopLeft;
        private System.Windows.Forms.TextBox txtTopLeft;
        private System.Windows.Forms.Label lblTopLeftState;
        private System.Windows.Forms.Button btnTopLeftIn;
        private System.Windows.Forms.Button btnTopLeftOut;
        private System.Windows.Forms.Label lblSocial;
        private System.Windows.Forms.TextBox txtSocial;
        private System.Windows.Forms.Label lblSocialState;
        private System.Windows.Forms.Button btnSocialIn;
        private System.Windows.Forms.Button btnSocialOut;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Label lblClockState;
        private System.Windows.Forms.Button btnClockIn;
        private System.Windows.Forms.Button btnClockOut;
        private System.Windows.Forms.Label lblElection;
        private System.Windows.Forms.Label lblElectionState;
        private System.Windows.Forms.Button btnElectionIn;
        private System.Windows.Forms.Button btnElectionOut;
        private System.Windows.Forms.Label lblOctober;
        private System.Windows.Forms.Label lblOctoberState;
        private System.Windows.Forms.Button btnOctoberIn;
        private System.Windows.Forms.Button btnOctoberOut;
        private System.Windows.Forms.Label lblMourning;
        private System.Windows.Forms.Label lblMourningState;
        private System.Windows.Forms.Button btnMourningIn;
        private System.Windows.Forms.Button btnMourningOut;
        private System.Windows.Forms.Label lblAdBreak;
        private System.Windows.Forms.Label lblAdBreakState;
        private System.Windows.Forms.Button btnAdBreakIn;
        private System.Windows.Forms.Button btnAdBreakOut;
        private System.Windows.Forms.Label lblSigns;
        private System.Windows.Forms.Label lblSignsState;
        private System.Windows.Forms.Button btnSignsIn;
        private System.Windows.Forms.Button btnSignsOut;
        private System.Windows.Forms.Panel flowSigns;
        private System.Windows.Forms.CheckBox chkGeneral;
        private System.Windows.Forms.CheckBox chkAge7;
        private System.Windows.Forms.CheckBox chkAge13;
        private System.Windows.Forms.CheckBox chkAge18;
        private System.Windows.Forms.CheckBox chkViolence;
        private System.Windows.Forms.CheckBox chkAdult;
        private System.Windows.Forms.CheckBox chkNegative;
    }
}
