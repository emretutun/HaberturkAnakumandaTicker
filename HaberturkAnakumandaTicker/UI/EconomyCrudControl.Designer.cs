namespace HaberturkAnakumandaTicker.UI
{
    partial class EconomyCrudControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblShm = new System.Windows.Forms.Label();
            this.txtShm = new System.Windows.Forms.TextBox();
            this.lblSec = new System.Windows.Forms.Label();
            this.txtSec = new System.Windows.Forms.TextBox();
            this.lblDecimal = new System.Windows.Forms.Label();
            this.numDecimal = new System.Windows.Forms.NumericUpDown();
            this.chkDefaultDecimal = new System.Windows.Forms.CheckBox();
            this.lblSort = new System.Windows.Forms.Label();
            this.numSort = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDecimal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSort = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDecimal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSort)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblMode);
            this.pnlHeader.Controls.Add(this.btnRefresh);
            this.pnlHeader.Controls.Add(this.btnNew);
            this.pnlHeader.Controls.Add(this.btnSave);
            this.pnlHeader.Controls.Add(this.btnDelete);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(12, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1196, 58);
            this.pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.Text = "Ekonomi verileri";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(170, 40);
            this.lblTitle.TabIndex = 0;
            //
            // lblMode
            //
            this.lblMode.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.lblMode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMode.AutoEllipsis = true;
            this.lblMode.Text = "Yeni kayıt";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMode.UseMnemonic = false;
            this.lblMode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMode.Location = new System.Drawing.Point(188, 10);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(568, 38);
            this.lblMode.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(774, 11);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(97, 36);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnNew
            //
            this.btnNew.BackColor = System.Drawing.Color.White;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnNew.FlatAppearance.BorderSize = 1;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Text = "Yeni";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNew.Location = new System.Drawing.Point(879, 11);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(80, 36);
            this.btnNew.TabIndex = 3;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Text = "Kaydet";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(967, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(108, 36);
            this.btnSave.TabIndex = 4;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(233, 183, 191);
            this.btnDelete.FlatAppearance.BorderSize = 1;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Text = "Sil";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.Location = new System.Drawing.Point(1083, 11);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(97, 36);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // pnlEditor
            //
            this.pnlEditor.BackColor = System.Drawing.Color.White;
            this.pnlEditor.Controls.Add(this.lblName);
            this.pnlEditor.Controls.Add(this.txtName);
            this.pnlEditor.Controls.Add(this.lblShm);
            this.pnlEditor.Controls.Add(this.txtShm);
            this.pnlEditor.Controls.Add(this.lblSec);
            this.pnlEditor.Controls.Add(this.txtSec);
            this.pnlEditor.Controls.Add(this.lblDecimal);
            this.pnlEditor.Controls.Add(this.numDecimal);
            this.pnlEditor.Controls.Add(this.chkDefaultDecimal);
            this.pnlEditor.Controls.Add(this.lblSort);
            this.pnlEditor.Controls.Add(this.numSort);
            this.pnlEditor.Controls.Add(this.chkActive);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditor.Location = new System.Drawing.Point(12, 70);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Size = new System.Drawing.Size(1196, 79);
            this.pnlEditor.TabIndex = 1;
            //
            // lblName
            //
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblName.AutoEllipsis = true;
            this.lblName.Text = "Görünen ad";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName.UseMnemonic = false;
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblName.Location = new System.Drawing.Point(13, 3);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(190, 24);
            this.lblName.TabIndex = 0;
            //
            // txtName
            //
            this.txtName.MaxLength = 50;
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Location = new System.Drawing.Point(16, 31);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(188, 25);
            this.txtName.TabIndex = 1;
            //
            // lblShm
            //
            this.lblShm.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblShm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblShm.AutoEllipsis = true;
            this.lblShm.Text = "SHM anahtarı  /economy/LOGO";
            this.lblShm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShm.UseMnemonic = false;
            this.lblShm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblShm.Location = new System.Drawing.Point(429, 3);
            this.lblShm.Name = "lblShm";
            this.lblShm.Size = new System.Drawing.Size(282, 24);
            this.lblShm.TabIndex = 2;
            //
            // txtShm
            //
            this.txtShm.MaxLength = 100;
            this.txtShm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtShm.Location = new System.Drawing.Point(432, 31);
            this.txtShm.Name = "txtShm";
            this.txtShm.Size = new System.Drawing.Size(278, 25);
            this.txtShm.TabIndex = 3;
            //
            // lblSec
            //
            this.lblSec.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblSec.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSec.AutoEllipsis = true;
            this.lblSec.Text = "Fiyat kodu (boşsa elle)";
            this.lblSec.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSec.UseMnemonic = false;
            this.lblSec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSec.Location = new System.Drawing.Point(217, 3);
            this.lblSec.Name = "lblSec";
            this.lblSec.Size = new System.Drawing.Size(200, 24);
            this.lblSec.TabIndex = 10;
            //
            // txtSec
            //
            this.txtSec.MaxLength = 100;
            this.txtSec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSec.Location = new System.Drawing.Point(220, 31);
            this.txtSec.Name = "txtSec";
            this.txtSec.Size = new System.Drawing.Size(196, 25);
            this.txtSec.TabIndex = 11;
            //
            // lblDecimal
            //
            this.lblDecimal.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblDecimal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDecimal.AutoEllipsis = true;
            this.lblDecimal.Text = "Ondalık basamak";
            this.lblDecimal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDecimal.UseMnemonic = false;
            this.lblDecimal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDecimal.Location = new System.Drawing.Point(723, 3);
            this.lblDecimal.Name = "lblDecimal";
            this.lblDecimal.Size = new System.Drawing.Size(216, 24);
            this.lblDecimal.TabIndex = 4;
            //
            // numDecimal
            //
            this.numDecimal.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numDecimal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numDecimal.Location = new System.Drawing.Point(726, 31);
            this.numDecimal.Name = "numDecimal";
            this.numDecimal.Size = new System.Drawing.Size(82, 25);
            this.numDecimal.TabIndex = 5;
            //
            // chkDefaultDecimal
            //
            this.chkDefaultDecimal.Text = "Varsayılan (2)";
            this.chkDefaultDecimal.UseVisualStyleBackColor = true;
            this.chkDefaultDecimal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkDefaultDecimal.Location = new System.Drawing.Point(818, 30);
            this.chkDefaultDecimal.Name = "chkDefaultDecimal";
            this.chkDefaultDecimal.Size = new System.Drawing.Size(145, 28);
            this.chkDefaultDecimal.TabIndex = 6;
            this.chkDefaultDecimal.CheckedChanged += new System.EventHandler(this.chkDefaultDecimal_CheckedChanged);
            //
            // lblSort
            //
            this.lblSort.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblSort.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSort.AutoEllipsis = true;
            this.lblSort.Text = "Sıra";
            this.lblSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSort.UseMnemonic = false;
            this.lblSort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSort.Location = new System.Drawing.Point(963, 3);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(94, 24);
            this.lblSort.TabIndex = 7;
            //
            // numSort
            //
            this.numSort.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numSort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSort.Location = new System.Drawing.Point(966, 31);
            this.numSort.Name = "numSort";
            this.numSort.Size = new System.Drawing.Size(94, 25);
            this.numSort.TabIndex = 8;
            //
            // chkActive
            //
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Text = "Aktif";
            this.chkActive.UseVisualStyleBackColor = true;
            this.chkActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkActive.Location = new System.Drawing.Point(1079, 30);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(101, 28);
            this.chkActive.TabIndex = 9;
            //
            // pnlGrid
            //
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGrid.Controls.Add(this.dgvItems);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(12, 149);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(1196, 399);
            this.pnlGrid.TabIndex = 2;
            //
            // dgvItems
            //
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(247, 249, 252);
            this.dgvItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(228, 235, 243);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(228, 235, 243);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItems.ColumnHeadersHeight = 38;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId,
                this.colName,
                this.colShm,
                this.colSec,
                this.colDecimal,
                this.colSort,
                this.colActive});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(5, 0, 3, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(223, 237, 255);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvItems.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvItems.ReadOnly = true;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.GridColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.dgvItems.MultiSelect = false;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowTemplate.Height = 32;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.Location = new System.Drawing.Point(1, 1);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Size = new System.Drawing.Size(1194, 397);
            this.dgvItems.TabIndex = 0;
            this.dgvItems.SelectionChanged += new System.EventHandler(this.dgvItems_SelectionChanged);
            //
            // colId
            //
            this.colId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colId.Width = 74;
            this.colId.HeaderText = "ID";
            this.colId.MinimumWidth = 48;
            this.colId.ReadOnly = true;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colId.Name = "colId";
            //
            // colName
            //
            this.colName.FillWeight = 138F;
            this.colName.HeaderText = "Görünen ad";
            this.colName.MinimumWidth = 155;
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colName.Name = "colName";
            //
            // colShm
            //
            this.colShm.FillWeight = 157F;
            this.colShm.HeaderText = "SHM anahtarı";
            this.colShm.MinimumWidth = 190;
            this.colShm.ReadOnly = true;
            this.colShm.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colShm.Name = "colShm";
            //
            // colSec
            //
            this.colSec.FillWeight = 130F;
            this.colSec.HeaderText = "Fiyat kodu";
            this.colSec.MinimumWidth = 150;
            this.colSec.ReadOnly = true;
            this.colSec.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSec.Name = "colSec";
            //
            // colDecimal
            //
            this.colDecimal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDecimal.Width = 111;
            this.colDecimal.HeaderText = "Ondalık";
            this.colDecimal.MinimumWidth = 48;
            this.colDecimal.ReadOnly = true;
            this.colDecimal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDecimal.Name = "colDecimal";
            //
            // colSort
            //
            this.colSort.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colSort.Width = 92;
            this.colSort.HeaderText = "Sıra";
            this.colSort.MinimumWidth = 48;
            this.colSort.ReadOnly = true;
            this.colSort.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSort.Name = "colSort";
            //
            // colActive
            //
            this.colActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colActive.Width = 94;
            this.colActive.HeaderText = "Aktif";
            this.colActive.MinimumWidth = 48;
            this.colActive.ReadOnly = true;
            this.colActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActive.Name = "colActive";
            //
            // EconomyCrudControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlHeader);
            this.Name = "EconomyCrudControl";
            this.Size = new System.Drawing.Size(1220, 560);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numSort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDecimal)).EndInit();
            this.pnlEditor.ResumeLayout(false);
            this.pnlEditor.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblShm;
        private System.Windows.Forms.TextBox txtShm;
        private System.Windows.Forms.Label lblSec;
        private System.Windows.Forms.TextBox txtSec;
        private System.Windows.Forms.Label lblDecimal;
        private System.Windows.Forms.NumericUpDown numDecimal;
        private System.Windows.Forms.CheckBox chkDefaultDecimal;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.NumericUpDown numSort;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShm;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSec;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDecimal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSort;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
    }
}
