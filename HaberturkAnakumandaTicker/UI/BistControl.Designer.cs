namespace HaberturkAnakumandaTicker.UI
{
    partial class BistControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWarning = new System.Windows.Forms.Label();
            this.lblSymbol = new System.Windows.Forms.Label();
            this.lblLast = new System.Windows.Forms.Label();
            this.numLast = new System.Windows.Forms.NumericUpDown();
            this.lblClose = new System.Windows.Forms.Label();
            this.numClose = new System.Windows.Forms.NumericUpDown();
            this.lblVolume = new System.Windows.Forms.Label();
            this.numVolume = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.quotesTitle = new System.Windows.Forms.Label();
            this.quotesColumn0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotesColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotesColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotesColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotesColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotes = new System.Windows.Forms.DataGridView();
            this.previewTitle = new System.Windows.Forms.Label();
            this.previewSponsor = new System.Windows.Forms.ComboBox();
            this.previewHeader = new System.Windows.Forms.Panel();
            this.previewColumn0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.preview = new System.Windows.Forms.DataGridView();
            this.tables = new System.Windows.Forms.TableLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numLast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quotes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.preview)).BeginInit();
            this.tables.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(14, 9);
            this.lblTitle.Size = new System.Drawing.Size(378, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BIST 100    /    SPONSOR PROVASI";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            //
            // lblWarning
            //
            this.lblWarning.Location = new System.Drawing.Point(400, 9);
            this.lblWarning.Size = new System.Drawing.Size(550, 27);
            this.lblWarning.TabIndex = 1;
            this.lblWarning.Text = "ÖRNEK VERİ    •    Gerçek piyasa verisi içermez.";
            this.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWarning.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(166, 66, 25);
            this.lblWarning.Name = "lblWarning";
            //
            // lblSymbol
            //
            this.lblSymbol.Location = new System.Drawing.Point(14, 54);
            this.lblSymbol.Size = new System.Drawing.Size(135, 27);
            this.lblSymbol.TabIndex = 2;
            this.lblSymbol.Text = "Kayıt seçin";
            this.lblSymbol.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSymbol.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSymbol.Name = "lblSymbol";
            //
            // lblLast
            //
            this.lblLast.Location = new System.Drawing.Point(154, 33);
            this.lblLast.Size = new System.Drawing.Size(160, 27);
            this.lblLast.TabIndex = 3;
            this.lblLast.Text = "Son fiyat";
            this.lblLast.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLast.Name = "lblLast";
            //
            // numLast
            //
            this.numLast.Location = new System.Drawing.Point(154, 61);
            this.numLast.Size = new System.Drawing.Size(154, 25);
            this.numLast.TabIndex = 4;
            this.numLast.DecimalPlaces = 2;
            this.numLast.ThousandsSeparator = true;
            this.numLast.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numLast.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numLast.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numLast.Name = "numLast";
            //
            // lblClose
            //
            this.lblClose.Location = new System.Drawing.Point(326, 33);
            this.lblClose.Size = new System.Drawing.Size(160, 27);
            this.lblClose.TabIndex = 5;
            this.lblClose.Text = "Önceki kapanış";
            this.lblClose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblClose.Name = "lblClose";
            //
            // numClose
            //
            this.numClose.Location = new System.Drawing.Point(326, 61);
            this.numClose.Size = new System.Drawing.Size(154, 25);
            this.numClose.TabIndex = 6;
            this.numClose.DecimalPlaces = 2;
            this.numClose.ThousandsSeparator = true;
            this.numClose.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numClose.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numClose.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numClose.Name = "numClose";
            //
            // lblVolume
            //
            this.lblVolume.Location = new System.Drawing.Point(500, 33);
            this.lblVolume.Size = new System.Drawing.Size(160, 27);
            this.lblVolume.TabIndex = 7;
            this.lblVolume.Text = "İşlem hacmi (TL)";
            this.lblVolume.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblVolume.Name = "lblVolume";
            //
            // numVolume
            //
            this.numVolume.Location = new System.Drawing.Point(500, 61);
            this.numVolume.Size = new System.Drawing.Size(200, 25);
            this.numVolume.TabIndex = 8;
            this.numVolume.DecimalPlaces = 0;
            this.numVolume.ThousandsSeparator = true;
            this.numVolume.Maximum = new decimal(new int[] { -1, 2147483647, 0, 0 });
            this.numVolume.Name = "numVolume";
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(720, 54);
            this.btnSave.Size = new System.Drawing.Size(155, 34);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Kaydet ve sırala";
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Enabled = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(889, 54);
            this.btnRefresh.Size = new System.Drawing.Size(102, 34);
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // quotesTitle
            //
            this.quotesTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quotesTitle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.quotesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.quotesTitle.Text = "HİSSELER VE ENDEKSLER";
            this.quotesTitle.ForeColor = System.Drawing.Color.White;
            this.quotesTitle.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.quotesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.quotesTitle.Name = "quotesTitle";
            //
            // quotesColumn0
            //
            this.quotesColumn0.HeaderText = "Kod";
            this.quotesColumn0.FillWeight = 98F;
            this.quotesColumn0.MinimumWidth = 79;
            this.quotesColumn0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.quotesColumn0.Name = "quotesColumn0";
            //
            // quotesColumn1
            //
            this.quotesColumn1.HeaderText = "Son";
            this.quotesColumn1.FillWeight = 84F;
            this.quotesColumn1.MinimumWidth = 68;
            this.quotesColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.quotesColumn1.Name = "quotesColumn1";
            //
            // quotesColumn2
            //
            this.quotesColumn2.HeaderText = "Kapanış";
            this.quotesColumn2.FillWeight = 84F;
            this.quotesColumn2.MinimumWidth = 68;
            this.quotesColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.quotesColumn2.Name = "quotesColumn2";
            //
            // quotesColumn3
            //
            this.quotesColumn3.HeaderText = "Fark %";
            this.quotesColumn3.FillWeight = 66F;
            this.quotesColumn3.MinimumWidth = 53;
            this.quotesColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.quotesColumn3.Name = "quotesColumn3";
            //
            // quotesColumn4
            //
            this.quotesColumn4.HeaderText = "Hacim (TL)";
            this.quotesColumn4.FillWeight = 120F;
            this.quotesColumn4.MinimumWidth = 97;
            this.quotesColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.quotesColumn4.Name = "quotesColumn4";
            //
            // quotes
            //
            this.quotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.quotes.AllowUserToAddRows = false;
            this.quotes.AllowUserToDeleteRows = false;
            this.quotes.AllowUserToResizeRows = false;
            this.quotes.BackgroundColor = System.Drawing.Color.White;
            this.quotes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.quotes.ReadOnly = true;
            this.quotes.RowHeadersVisible = false;
            this.quotes.MultiSelect = false;
            this.quotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.quotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.quotes.ColumnHeadersHeight = 29;
            this.quotes.RowTemplate.Height = 24;
            this.quotes.TabIndex = 11;
            this.quotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.quotes.Name = "quotes";
            this.quotes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.quotesColumn0, this.quotesColumn1, this.quotesColumn2, this.quotesColumn3, this.quotesColumn4 });
            this.quotes.CurrentCellChanged += new System.EventHandler(this.quotes_CurrentCellChanged);
            //
            // previewTitle
            //
            this.previewTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewTitle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.previewTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.previewTitle.Text = "YAYIN SIRASI";
            this.previewTitle.ForeColor = System.Drawing.Color.White;
            this.previewTitle.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.previewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.previewTitle.Name = "previewTitle";
            this.previewHeader.Name = "previewHeader";
            this.previewHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewHeader.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.previewHeader.Padding = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this.previewHeader.Size = new System.Drawing.Size(680, 32);
            this.previewSponsor.Name = "previewSponsor";
            this.previewSponsor.Dock = System.Windows.Forms.DockStyle.Right;
            this.previewSponsor.Size = new System.Drawing.Size(240, 25);
            this.previewSponsor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.previewSponsor.SelectedIndexChanged += new System.EventHandler(this.previewSponsor_SelectedIndexChanged);
            this.previewHeader.Controls.Add(this.previewTitle);
            this.previewHeader.Controls.Add(this.previewSponsor);
            //
            // previewColumn0
            //
            this.previewColumn0.HeaderText = "Sayfa";
            this.previewColumn0.FillWeight = 126F;
            this.previewColumn0.MinimumWidth = 102;
            this.previewColumn0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.previewColumn0.Name = "previewColumn0";
            //
            // previewColumn1
            //
            this.previewColumn1.HeaderText = "Sıra";
            this.previewColumn1.FillWeight = 38F;
            this.previewColumn1.MinimumWidth = 30;
            this.previewColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.previewColumn1.Name = "previewColumn1";
            //
            // previewColumn2
            //
            this.previewColumn2.HeaderText = "Kod";
            this.previewColumn2.FillWeight = 96F;
            this.previewColumn2.MinimumWidth = 77;
            this.previewColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.previewColumn2.Name = "previewColumn2";
            //
            // previewColumn3
            //
            this.previewColumn3.HeaderText = "Son";
            this.previewColumn3.FillWeight = 81F;
            this.previewColumn3.MinimumWidth = 65;
            this.previewColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.previewColumn3.Name = "previewColumn3";
            //
            // previewColumn4
            //
            this.previewColumn4.HeaderText = "Fark %";
            this.previewColumn4.FillWeight = 66F;
            this.previewColumn4.MinimumWidth = 53;
            this.previewColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.previewColumn4.Name = "previewColumn4";
            //
            // previewColumn5
            //
            this.previewColumn5.HeaderText = "Fark";
            this.previewColumn5.FillWeight = 65F;
            this.previewColumn5.MinimumWidth = 52;
            this.previewColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.previewColumn5.Name = "previewColumn5";
            //
            // previewColumn6
            //
            this.previewColumn6.HeaderText = "Adres";
            this.previewColumn6.FillWeight = 58F;
            this.previewColumn6.MinimumWidth = 46;
            this.previewColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.previewColumn6.Name = "previewColumn6";
            //
            // preview
            //
            this.preview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.preview.AllowUserToAddRows = false;
            this.preview.AllowUserToDeleteRows = false;
            this.preview.AllowUserToResizeRows = false;
            this.preview.BackgroundColor = System.Drawing.Color.White;
            this.preview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.preview.ReadOnly = true;
            this.preview.RowHeadersVisible = false;
            this.preview.MultiSelect = false;
            this.preview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.preview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.preview.ColumnHeadersHeight = 29;
            this.preview.RowTemplate.Height = 19;
            this.preview.TabIndex = 12;
            this.preview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.preview.Name = "preview";
            this.preview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.previewColumn0, this.previewColumn1, this.previewColumn2, this.previewColumn3, this.previewColumn4, this.previewColumn5, this.previewColumn6 });
            //
            // tables
            //
            this.tables.ColumnCount = 2;
            this.tables.RowCount = 2;
            this.tables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tables.TabIndex = 13;
            this.tables.Name = "tables";
            this.tables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tables.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tables.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tables.Controls.Add(this.quotesTitle, 0, 0);
            this.tables.Controls.Add(this.previewHeader, 1, 0);
            this.tables.Controls.Add(this.quotes, 0, 1);
            this.tables.Controls.Add(this.preview, 1, 1);
            //
            // lblStatus
            //
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Height = 40;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Text = "Veriler bekleniyor";
            this.lblStatus.Name = "lblStatus";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Name = "BistControl";
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Padding = new System.Windows.Forms.Padding(10, 99, 10, 0);
            this.Size = new System.Drawing.Size(1264, 572);
            this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.Controls.Add(this.tables);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.lblSymbol);
            this.Controls.Add(this.lblLast);
            this.Controls.Add(this.numLast);
            this.Controls.Add(this.lblClose);
            this.Controls.Add(this.numClose);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.numVolume);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnRefresh);
            this.tables.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quotes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLast)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Label lblSymbol;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.NumericUpDown numLast;
        private System.Windows.Forms.Label lblClose;
        private System.Windows.Forms.NumericUpDown numClose;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.NumericUpDown numVolume;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label quotesTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotesColumn0;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotesColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotesColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotesColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotesColumn4;
        private System.Windows.Forms.DataGridView quotes;
        private System.Windows.Forms.Label previewTitle;
        private System.Windows.Forms.ComboBox previewSponsor;
        private System.Windows.Forms.Panel previewHeader;
        private System.Windows.Forms.DataGridViewTextBoxColumn previewColumn0;
        private System.Windows.Forms.DataGridViewTextBoxColumn previewColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn previewColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn previewColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn previewColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn previewColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn previewColumn6;
        private System.Windows.Forms.DataGridView preview;
        private System.Windows.Forms.TableLayoutPanel tables;
        private System.Windows.Forms.Label lblStatus;
    }
}
