namespace HaberturkAnakumandaTicker.UI
{
    partial class TobleronControl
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(247, 249, 252);
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(228, 235, 243);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(228, 235, 243);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(223, 237, 255);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(242, 248, 255);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPoll = new System.Windows.Forms.Label();
            this.chkAuto = new System.Windows.Forms.CheckBox();
            this.lblNow = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.btnSaveSend = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnOut = new System.Windows.Forms.Button();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChange = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colLogo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tmrPoll = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.Text = "TOBLERON";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Size = new System.Drawing.Size(153, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.lblTitle.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            //
            // lblPoll
            //
            this.lblPoll.ForeColor = System.Drawing.Color.White;
            this.lblPoll.AutoEllipsis = true;
            this.lblPoll.Text = "Bağlantı bekleniyor";
            this.lblPoll.UseMnemonic = false;
            this.lblPoll.Name = "lblPoll";
            this.lblPoll.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblPoll.Location = new System.Drawing.Point(153, 0);
            this.lblPoll.Size = new System.Drawing.Size(337, 28);
            this.lblPoll.TabIndex = 1;
            this.lblPoll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPoll.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPoll.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            //
            // chkAuto
            //
            this.chkAuto.Checked = true;
            this.chkAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAuto.Text = "Veritabanından güncelle (2 sn)";
            this.chkAuto.UseVisualStyleBackColor = true;
            this.chkAuto.Name = "chkAuto";
            this.chkAuto.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.chkAuto.Location = new System.Drawing.Point(8, 30);
            this.chkAuto.Size = new System.Drawing.Size(201, 23);
            this.chkAuto.TabIndex = 2;
            this.chkAuto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblNow
            //
            this.lblNow.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblNow.AutoEllipsis = true;
            this.lblNow.Text = "Yayında değil";
            this.lblNow.UseMnemonic = false;
            this.lblNow.Name = "lblNow";
            this.lblNow.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblNow.Location = new System.Drawing.Point(215, 30);
            this.lblNow.Size = new System.Drawing.Size(266, 23);
            this.lblNow.TabIndex = 3;
            this.lblNow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblNow.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dgvItems
            //
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AllowUserToResizeRows = false;
            this.dgvItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvItems.ColumnHeadersHeight = 23;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvItems.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvItems.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.GridColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.dgvItems.MultiSelect = false;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowTemplate.Height = 23;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.dgvItems.Location = new System.Drawing.Point(8, 55);
            this.dgvItems.Size = new System.Drawing.Size(474, 123);
            this.dgvItems.TabIndex = 4;
            this.dgvItems.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colName,
                this.colValue,
                this.colChange,
                this.colActive,
                this.colLogo});
            //
            // btnSaveSend
            //
            this.btnSaveSend.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSaveSend.ForeColor = System.Drawing.Color.White;
            this.btnSaveSend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSaveSend.FlatAppearance.BorderSize = 0;
            this.btnSaveSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSend.Text = "Kaydet ve gönder";
            this.btnSaveSend.UseVisualStyleBackColor = false;
            this.btnSaveSend.Name = "btnSaveSend";
            this.btnSaveSend.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.btnSaveSend.Location = new System.Drawing.Point(8, 183);
            this.btnSaveSend.Size = new System.Drawing.Size(212, 32);
            this.btnSaveSend.TabIndex = 5;
            this.btnSaveSend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnIn
            //
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnIn.FlatAppearance.BorderSize = 0;
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Text = "TOBLERON VER";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Name = "btnIn";
            this.btnIn.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnIn.Location = new System.Drawing.Point(226, 183);
            this.btnIn.Size = new System.Drawing.Size(127, 32);
            this.btnIn.TabIndex = 6;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnOut
            //
            this.btnOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnOut.ForeColor = System.Drawing.Color.White;
            this.btnOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnOut.FlatAppearance.BorderSize = 0;
            this.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOut.Text = "TOBLERON AL";
            this.btnOut.UseVisualStyleBackColor = false;
            this.btnOut.Name = "btnOut";
            this.btnOut.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnOut.Location = new System.Drawing.Point(358, 183);
            this.btnOut.Size = new System.Drawing.Size(124, 32);
            this.btnOut.TabIndex = 7;
            this.btnOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // colName
            //
            this.colName.FillWeight = 150F;
            this.colName.HeaderText = "Veri";
            this.colName.MinimumWidth = 88;
            this.colName.ReadOnly = true;
            this.colName.Name = "colName";
            //
            // colValue
            //
            this.colValue.FillWeight = 120F;
            this.colValue.HeaderText = "Değer";
            this.colValue.MinimumWidth = 75;
            this.colValue.DefaultCellStyle = dataGridViewCellStyle1;
            this.colValue.Name = "colValue";
            //
            // colChange
            //
            this.colChange.FillWeight = 110F;
            this.colChange.HeaderText = "Yön";
            this.colChange.MinimumWidth = 76;
            this.colChange.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colChange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colChange.Name = "colChange";
            this.colChange.Items.AddRange(new object[] {
                "▲ Arttı",
                "▼ Düştü",
                "= Değişmedi"});
            //
            // colActive
            //
            this.colActive.FillWeight = 55F;
            this.colActive.HeaderText = "Göster";
            this.colActive.MinimumWidth = 54;
            this.colActive.Name = "colActive";
            //
            // colLogo
            //
            this.colLogo.FillWeight = 88F;
            this.colLogo.HeaderText = "Logo kodu";
            this.colLogo.MinimumWidth = 60;
            this.colLogo.ReadOnly = true;
            this.colLogo.Name = "colLogo";
            //
            // tmrPoll
            //
            this.tmrPoll.Interval = 2000;
            this.Controls.Add(this.btnOut);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.btnSaveSend);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.lblNow);
            this.Controls.Add(this.chkAuto);
            this.Controls.Add(this.lblPoll);
            this.Controls.Add(this.lblTitle);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.Name = "TobleronControl";
            this.Size = new System.Drawing.Size(490, 221);
            this.chkAuto.CheckedChanged += new System.EventHandler(this.chkAuto_CheckedChanged);
            this.dgvItems.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellValueChanged);
            this.dgvItems.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvItems_CurrentCellDirtyStateChanged);
            this.btnSaveSend.Click += new System.EventHandler(this.btnSaveSend_Click);
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            this.btnOut.Click += new System.EventHandler(this.btnOut_Click);
            this.tmrPoll.Tick += new System.EventHandler(this.tmrPoll_Tick);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPoll;
        private System.Windows.Forms.CheckBox chkAuto;
        private System.Windows.Forms.Label lblNow;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Button btnSaveSend;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
        private System.Windows.Forms.DataGridViewComboBoxColumn colChange;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogo;
        private System.Windows.Forms.Timer tmrPoll;
    }
}
