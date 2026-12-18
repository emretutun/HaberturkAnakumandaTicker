namespace HaberturkAnakumandaTicker.UI
{
    partial class SponsorControl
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(234, 240, 247);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(234, 240, 247);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            headerStyle.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 235, 252);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            rowStyle.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.lblCatalog = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.gridSponsors = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblKind = new System.Windows.Forms.Label();
            this.lblPath = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.progressTime = new System.Windows.Forms.ProgressBar();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnOut = new System.Windows.Forms.Button();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKind = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tmrSponsor = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.gridSponsors)).BeginInit();
            this.SuspendLayout();
            //
            // lblCatalog
            //
            this.lblCatalog.AutoEllipsis = true;
            this.lblCatalog.ForeColor = System.Drawing.Color.White;
            this.lblCatalog.Text = "SPONSOR";
            this.lblCatalog.UseMnemonic = false;
            this.lblCatalog.Name = "lblCatalog";
            this.lblCatalog.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblCatalog.Location = new System.Drawing.Point(0, 0);
            this.lblCatalog.Size = new System.Drawing.Size(106, 28);
            this.lblCatalog.TabIndex = 0;
            this.lblCatalog.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCatalog.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.lblCatalog.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            //
            // lblState
            //
            this.lblState.AutoEllipsis = true;
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(52, 71, 86);
            this.lblState.Text = "●  Bağlantı bekleniyor";
            this.lblState.UseMnemonic = false;
            this.lblState.Name = "lblState";
            this.lblState.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblState.Location = new System.Drawing.Point(106, 0);
            this.lblState.Size = new System.Drawing.Size(304, 28);
            this.lblState.TabIndex = 1;
            this.lblState.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblState.BackColor = System.Drawing.Color.FromArgb(236, 242, 247);
            //
            // gridSponsors
            //
            this.gridSponsors.AllowUserToAddRows = false;
            this.gridSponsors.AllowUserToDeleteRows = false;
            this.gridSponsors.AllowUserToResizeRows = false;
            this.gridSponsors.AllowUserToResizeColumns = false;
            this.gridSponsors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridSponsors.BackgroundColor = System.Drawing.Color.White;
            this.gridSponsors.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridSponsors.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridSponsors.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridSponsors.ColumnHeadersDefaultCellStyle = headerStyle;
            this.gridSponsors.ColumnHeadersHeight = 23;
            this.gridSponsors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridSponsors.DefaultCellStyle = rowStyle;
            this.gridSponsors.EnableHeadersVisualStyles = false;
            this.gridSponsors.GridColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.gridSponsors.MultiSelect = false;
            this.gridSponsors.ReadOnly = true;
            this.gridSponsors.RowHeadersVisible = false;
            this.gridSponsors.RowTemplate.Height = 23;
            this.gridSponsors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSponsors.AccessibleName = "Sponsor seçimi";
            this.gridSponsors.Name = "gridSponsors";
            this.gridSponsors.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.gridSponsors.Location = new System.Drawing.Point(8, 34);
            this.gridSponsors.Size = new System.Drawing.Size(394, 66);
            this.gridSponsors.TabIndex = 2;
            this.gridSponsors.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.gridSponsors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colName,
                this.colKind,
                this.colDuration});
            //
            // lblTitle
            //
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblTitle.Text = "Sponsor seçin";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.lblTitle.Location = new System.Drawing.Point(8, 102);
            this.lblTitle.Size = new System.Drawing.Size(145, 21);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblKind
            //
            this.lblKind.AutoEllipsis = true;
            this.lblKind.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblKind.Text = "İçerik ve süre";
            this.lblKind.UseMnemonic = false;
            this.lblKind.Name = "lblKind";
            this.lblKind.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblKind.Location = new System.Drawing.Point(155, 102);
            this.lblKind.Size = new System.Drawing.Size(247, 21);
            this.lblKind.TabIndex = 4;
            this.lblKind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblKind.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblPath
            //
            this.lblPath.AutoEllipsis = true;
            this.lblPath.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblPath.Text = "Sahne yolu";
            this.lblPath.UseMnemonic = false;
            this.lblPath.Name = "lblPath";
            this.lblPath.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblPath.Location = new System.Drawing.Point(8, 122);
            this.lblPath.Size = new System.Drawing.Size(394, 18);
            this.lblPath.TabIndex = 5;
            this.lblPath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNote
            //
            this.lblNote.AutoEllipsis = true;
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblNote.Text = "Sponsor canlı pencerenin yerinde oynar. Bittiğinde canlı pencere otomatik olarak geri gelir.";
            this.lblNote.UseMnemonic = false;
            this.lblNote.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.lblNote.Name = "lblNote";
            this.lblNote.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblNote.Location = new System.Drawing.Point(8, 143);
            this.lblNote.Size = new System.Drawing.Size(394, 45);
            this.lblNote.TabIndex = 6;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNote.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            //
            // progressTime
            //
            this.progressTime.AccessibleName = "Sponsorun kalan süresi";
            this.progressTime.Maximum = 1000;
            this.progressTime.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressTime.Name = "progressTime";
            this.progressTime.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.progressTime.Location = new System.Drawing.Point(8, 191);
            this.progressTime.Size = new System.Drawing.Size(394, 7);
            this.progressTime.TabIndex = 7;
            this.progressTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // btnIn
            //
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(8, 117, 83);
            this.btnIn.FlatAppearance.BorderSize = 0;
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Text = "SPONSOR VER";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Name = "btnIn";
            this.btnIn.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.btnIn.Location = new System.Drawing.Point(8, 203);
            this.btnIn.Size = new System.Drawing.Size(253, 30);
            this.btnIn.TabIndex = 8;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnOut
            //
            this.btnOut.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnOut.FlatAppearance.BorderSize = 0;
            this.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOut.ForeColor = System.Drawing.Color.White;
            this.btnOut.Text = "SPONSOR AL";
            this.btnOut.UseVisualStyleBackColor = false;
            this.btnOut.Name = "btnOut";
            this.btnOut.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnOut.Location = new System.Drawing.Point(266, 203);
            this.btnOut.Size = new System.Drawing.Size(136, 30);
            this.btnOut.TabIndex = 9;
            this.btnOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // colName
            //
            this.colName.FillWeight = 46F;
            this.colName.HeaderText = "Sponsor";
            this.colName.MinimumWidth = 88;
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colName.Name = "colName";
            //
            // colKind
            //
            this.colKind.FillWeight = 34F;
            this.colKind.HeaderText = "İçerik";
            this.colKind.MinimumWidth = 83;
            this.colKind.ReadOnly = true;
            this.colKind.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colKind.Name = "colKind";
            //
            // colDuration
            //
            this.colDuration.FillWeight = 20F;
            this.colDuration.HeaderText = "Süre";
            this.colDuration.MinimumWidth = 42;
            this.colDuration.ReadOnly = true;
            this.colDuration.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDuration.Name = "colDuration";
            //
            // tmrSponsor
            //
            this.tmrSponsor.Interval = 250;
            this.Controls.Add(this.btnOut);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.progressTime);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.lblKind);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.gridSponsors);
            this.Controls.Add(this.lblState);
            this.Controls.Add(this.lblCatalog);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.Name = "SponsorControl";
            this.Size = new System.Drawing.Size(410, 239);
            this.gridSponsors.CurrentCellChanged += new System.EventHandler(this.gridSponsors_CurrentCellChanged);
            this.gridSponsors.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gridSponsors_CellMouseDoubleClick);
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            this.btnOut.Click += new System.EventHandler(this.btnOut_Click);
            this.tmrSponsor.Tick += new System.EventHandler(this.tmrSponsor_Tick);
            ((System.ComponentModel.ISupportInitialize)(this.gridSponsors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCatalog;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.DataGridView gridSponsors;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKind;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.ProgressBar progressTime;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKind;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.Timer tmrSponsor;
    }
}
