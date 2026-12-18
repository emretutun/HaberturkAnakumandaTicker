namespace HaberturkAnakumandaTicker.UI
{
    partial class AzSonraControl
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
            this.lblEditorTitle = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.rbLive = new System.Windows.Forms.RadioButton();
            this.rbLogo = new System.Windows.Forms.RadioButton();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.txtHeader = new System.Windows.Forms.TextBox();
            this.lblPreviewHeader = new System.Windows.Forms.Label();
            this.lblTop = new System.Windows.Forms.Label();
            this.txtTop = new System.Windows.Forms.TextBox();
            this.lblPreviewTop = new System.Windows.Forms.Label();
            this.lblBottom = new System.Windows.Forms.Label();
            this.txtBottom = new System.Windows.Forms.TextBox();
            this.lblPreviewBottom = new System.Windows.Forms.Label();
            this.lblShortcut = new System.Windows.Forms.Label();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnOut = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblEditorTitle
            //
            this.lblEditorTitle.AutoEllipsis = true;
            this.lblEditorTitle.ForeColor = System.Drawing.Color.White;
            this.lblEditorTitle.Text = "AZ SONRA";
            this.lblEditorTitle.UseMnemonic = false;
            this.lblEditorTitle.Name = "lblEditorTitle";
            this.lblEditorTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblEditorTitle.Location = new System.Drawing.Point(0, 0);
            this.lblEditorTitle.Size = new System.Drawing.Size(111, 28);
            this.lblEditorTitle.TabIndex = 0;
            this.lblEditorTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEditorTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEditorTitle.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.lblEditorTitle.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            //
            // lblState
            //
            this.lblState.AutoEllipsis = true;
            this.lblState.ForeColor = System.Drawing.Color.White;
            this.lblState.Text = "●  Bağlantı bekleniyor";
            this.lblState.UseMnemonic = false;
            this.lblState.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.lblState.Name = "lblState";
            this.lblState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblState.Location = new System.Drawing.Point(111, 0);
            this.lblState.Size = new System.Drawing.Size(299, 28);
            this.lblState.TabIndex = 1;
            this.lblState.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // rbLive
            //
            this.rbLive.Checked = true;
            this.rbLive.TabStop = true;
            this.rbLive.Tag = "AZ_SONRA_LIVE_v03";
            this.rbLive.Text = "Canlı görüntülü";
            this.rbLive.UseVisualStyleBackColor = true;
            this.rbLive.Name = "rbLive";
            this.rbLive.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.rbLive.Location = new System.Drawing.Point(8, 31);
            this.rbLive.Size = new System.Drawing.Size(124, 23);
            this.rbLive.TabIndex = 2;
            this.rbLive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // rbLogo
            //
            this.rbLogo.Tag = "AZ_SONRA_LOGOLU_v02";
            this.rbLogo.Text = "Logolu";
            this.rbLogo.UseVisualStyleBackColor = true;
            this.rbLogo.Name = "rbLogo";
            this.rbLogo.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.rbLogo.Location = new System.Drawing.Point(137, 31);
            this.rbLogo.Size = new System.Drawing.Size(71, 23);
            this.rbLogo.TabIndex = 3;
            this.rbLogo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblPreviewTitle
            //
            this.lblPreviewTitle.AutoEllipsis = true;
            this.lblPreviewTitle.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblPreviewTitle.Text = "Metin önizlemesi";
            this.lblPreviewTitle.UseMnemonic = false;
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblPreviewTitle.Location = new System.Drawing.Point(239, 31);
            this.lblPreviewTitle.Size = new System.Drawing.Size(163, 22);
            this.lblPreviewTitle.TabIndex = 4;
            this.lblPreviewTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreviewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHeader
            //
            this.lblHeader.AutoEllipsis = true;
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblHeader.Text = "Başlık";
            this.lblHeader.UseMnemonic = false;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblHeader.Location = new System.Drawing.Point(8, 56);
            this.lblHeader.Size = new System.Drawing.Size(58, 23);
            this.lblHeader.TabIndex = 5;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtHeader
            //
            this.txtHeader.AccessibleName = "Başlık";
            this.txtHeader.BackColor = System.Drawing.Color.White;
            this.txtHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHeader.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.txtHeader.Text = "AZ SONRA";
            this.txtHeader.Name = "txtHeader";
            this.txtHeader.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtHeader.Location = new System.Drawing.Point(66, 56);
            this.txtHeader.Size = new System.Drawing.Size(166, 23);
            this.txtHeader.TabIndex = 6;
            this.txtHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblPreviewHeader
            //
            this.lblPreviewHeader.AutoEllipsis = true;
            this.lblPreviewHeader.ForeColor = System.Drawing.Color.White;
            this.lblPreviewHeader.Text = "AZ SONRA";
            this.lblPreviewHeader.UseMnemonic = false;
            this.lblPreviewHeader.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.lblPreviewHeader.Name = "lblPreviewHeader";
            this.lblPreviewHeader.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblPreviewHeader.Location = new System.Drawing.Point(239, 56);
            this.lblPreviewHeader.Size = new System.Drawing.Size(163, 26);
            this.lblPreviewHeader.TabIndex = 7;
            this.lblPreviewHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreviewHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTop
            //
            this.lblTop.AutoEllipsis = true;
            this.lblTop.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblTop.Text = "Üst satır";
            this.lblTop.UseMnemonic = false;
            this.lblTop.Name = "lblTop";
            this.lblTop.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblTop.Location = new System.Drawing.Point(8, 82);
            this.lblTop.Size = new System.Drawing.Size(58, 23);
            this.lblTop.TabIndex = 8;
            this.lblTop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTop
            //
            this.txtTop.AccessibleName = "Üst satır";
            this.txtTop.BackColor = System.Drawing.Color.White;
            this.txtTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTop.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.txtTop.Name = "txtTop";
            this.txtTop.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtTop.Location = new System.Drawing.Point(66, 82);
            this.txtTop.Size = new System.Drawing.Size(166, 23);
            this.txtTop.TabIndex = 9;
            this.txtTop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblPreviewTop
            //
            this.lblPreviewTop.AutoEllipsis = true;
            this.lblPreviewTop.ForeColor = System.Drawing.Color.White;
            this.lblPreviewTop.Text = "Üst satırı yazın";
            this.lblPreviewTop.UseMnemonic = false;
            this.lblPreviewTop.Name = "lblPreviewTop";
            this.lblPreviewTop.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblPreviewTop.Location = new System.Drawing.Point(239, 82);
            this.lblPreviewTop.Size = new System.Drawing.Size(163, 26);
            this.lblPreviewTop.TabIndex = 10;
            this.lblPreviewTop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreviewTop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPreviewTop.BackColor = System.Drawing.Color.FromArgb(34, 65, 85);
            //
            // lblBottom
            //
            this.lblBottom.AutoEllipsis = true;
            this.lblBottom.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblBottom.Text = "Alt satır";
            this.lblBottom.UseMnemonic = false;
            this.lblBottom.Name = "lblBottom";
            this.lblBottom.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblBottom.Location = new System.Drawing.Point(8, 108);
            this.lblBottom.Size = new System.Drawing.Size(58, 23);
            this.lblBottom.TabIndex = 11;
            this.lblBottom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBottom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtBottom
            //
            this.txtBottom.AccessibleName = "Alt satır  ·  İsteğe bağlı";
            this.txtBottom.BackColor = System.Drawing.Color.White;
            this.txtBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBottom.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.txtBottom.Name = "txtBottom";
            this.txtBottom.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtBottom.Location = new System.Drawing.Point(66, 108);
            this.txtBottom.Size = new System.Drawing.Size(166, 23);
            this.txtBottom.TabIndex = 12;
            this.txtBottom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblPreviewBottom
            //
            this.lblPreviewBottom.AutoEllipsis = true;
            this.lblPreviewBottom.ForeColor = System.Drawing.Color.White;
            this.lblPreviewBottom.Text = "";
            this.lblPreviewBottom.UseMnemonic = false;
            this.lblPreviewBottom.Name = "lblPreviewBottom";
            this.lblPreviewBottom.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblPreviewBottom.Location = new System.Drawing.Point(239, 108);
            this.lblPreviewBottom.Size = new System.Drawing.Size(163, 26);
            this.lblPreviewBottom.TabIndex = 13;
            this.lblPreviewBottom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreviewBottom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPreviewBottom.BackColor = System.Drawing.Color.FromArgb(34, 65, 85);
            //
            // lblShortcut
            //
            this.lblShortcut.AutoEllipsis = true;
            this.lblShortcut.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblShortcut.Text = "Enter ile yayına ver veya güncelle. Alt satır isteğe bağlı.";
            this.lblShortcut.UseMnemonic = false;
            this.lblShortcut.Name = "lblShortcut";
            this.lblShortcut.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.lblShortcut.Location = new System.Drawing.Point(8, 135);
            this.lblShortcut.Size = new System.Drawing.Size(394, 15);
            this.lblShortcut.TabIndex = 14;
            this.lblShortcut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnIn
            //
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnIn.FlatAppearance.BorderSize = 0;
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Text = "VER";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Name = "btnIn";
            this.btnIn.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.btnIn.Location = new System.Drawing.Point(8, 153);
            this.btnIn.Size = new System.Drawing.Size(253, 30);
            this.btnIn.TabIndex = 15;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnOut
            //
            this.btnOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnOut.FlatAppearance.BorderSize = 0;
            this.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOut.ForeColor = System.Drawing.Color.White;
            this.btnOut.Text = "AL";
            this.btnOut.UseVisualStyleBackColor = false;
            this.btnOut.Name = "btnOut";
            this.btnOut.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnOut.Location = new System.Drawing.Point(266, 153);
            this.btnOut.Size = new System.Drawing.Size(136, 30);
            this.btnOut.TabIndex = 16;
            this.btnOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnOut);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.lblShortcut);
            this.Controls.Add(this.lblPreviewBottom);
            this.Controls.Add(this.txtBottom);
            this.Controls.Add(this.lblBottom);
            this.Controls.Add(this.lblPreviewTop);
            this.Controls.Add(this.txtTop);
            this.Controls.Add(this.lblTop);
            this.Controls.Add(this.lblPreviewHeader);
            this.Controls.Add(this.txtHeader);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblPreviewTitle);
            this.Controls.Add(this.rbLogo);
            this.Controls.Add(this.rbLive);
            this.Controls.Add(this.lblState);
            this.Controls.Add(this.lblEditorTitle);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.Name = "AzSonraControl";
            this.Size = new System.Drawing.Size(410, 189);
            this.rbLive.CheckedChanged += new System.EventHandler(this.scene_CheckedChanged);
            this.rbLogo.CheckedChanged += new System.EventHandler(this.scene_CheckedChanged);
            this.txtHeader.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtContent_KeyDown);
            this.txtHeader.TextChanged += new System.EventHandler(this.txtContent_TextChanged);
            this.txtTop.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtContent_KeyDown);
            this.txtTop.TextChanged += new System.EventHandler(this.txtContent_TextChanged);
            this.txtBottom.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtContent_KeyDown);
            this.txtBottom.TextChanged += new System.EventHandler(this.txtContent_TextChanged);
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            this.btnOut.Click += new System.EventHandler(this.btnOut_Click);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEditorTitle;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.RadioButton rbLive;
        private System.Windows.Forms.RadioButton rbLogo;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TextBox txtHeader;
        private System.Windows.Forms.Label lblPreviewHeader;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.TextBox txtTop;
        private System.Windows.Forms.Label lblPreviewTop;
        private System.Windows.Forms.Label lblBottom;
        private System.Windows.Forms.TextBox txtBottom;
        private System.Windows.Forms.Label lblPreviewBottom;
        private System.Windows.Forms.Label lblShortcut;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnOut;
    }
}
