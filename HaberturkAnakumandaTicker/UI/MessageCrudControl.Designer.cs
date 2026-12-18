namespace HaberturkAnakumandaTicker.UI
{
    partial class MessageCrudControl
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
            this.lblText1 = new System.Windows.Forms.Label();
            this.txtText1 = new System.Windows.Forms.TextBox();
            this.lblSort = new System.Windows.Forms.Label();
            this.numSort = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.pnlKj = new System.Windows.Forms.Panel();
            this.lblText2 = new System.Windows.Forms.Label();
            this.txtText2 = new System.Windows.Forms.TextBox();
            this.lblBumper = new System.Windows.Forms.Label();
            this.cmbBumper = new System.Windows.Forms.ComboBox();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lblList = new System.Windows.Forms.Label();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.btnSendSelected = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colText1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colText2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBumper = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSort = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSort)).BeginInit();
            this.pnlKj.SuspendLayout();
            this.pnlList.SuspendLayout();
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
            this.lblTitle.Text = "Mesajlar";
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
            this.pnlEditor.Controls.Add(this.lblText1);
            this.pnlEditor.Controls.Add(this.txtText1);
            this.pnlEditor.Controls.Add(this.lblSort);
            this.pnlEditor.Controls.Add(this.numSort);
            this.pnlEditor.Controls.Add(this.chkActive);
            this.pnlEditor.Controls.Add(this.lblFrom);
            this.pnlEditor.Controls.Add(this.dtpFrom);
            this.pnlEditor.Controls.Add(this.lblTo);
            this.pnlEditor.Controls.Add(this.dtpTo);
            this.pnlEditor.Controls.Add(this.lblCategory);
            this.pnlEditor.Controls.Add(this.cmbCategory);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditor.Location = new System.Drawing.Point(12, 70);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Size = new System.Drawing.Size(1196, 82);
            this.pnlEditor.TabIndex = 1;
            //
            // lblText1
            //
            this.lblText1.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblText1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblText1.AutoEllipsis = true;
            this.lblText1.Text = "Metin";
            this.lblText1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblText1.UseMnemonic = false;
            this.lblText1.Location = new System.Drawing.Point(13, 3);
            this.lblText1.Name = "lblText1";
            this.lblText1.Size = new System.Drawing.Size(101, 27);
            this.lblText1.TabIndex = 0;
            //
            // txtText1
            //
            this.txtText1.MaxLength = 500;
            this.txtText1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtText1.Location = new System.Drawing.Point(119, 4);
            this.txtText1.Name = "txtText1";
            this.txtText1.Size = new System.Drawing.Size(743, 25);
            this.txtText1.TabIndex = 1;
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
            this.lblSort.Location = new System.Drawing.Point(878, 3);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(47, 27);
            this.lblSort.TabIndex = 2;
            //
            // numSort
            //
            this.numSort.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numSort.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numSort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSort.Location = new System.Drawing.Point(929, 4);
            this.numSort.Name = "numSort";
            this.numSort.Size = new System.Drawing.Size(105, 25);
            this.numSort.TabIndex = 3;
            //
            // chkActive
            //
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Text = "Yayında (aktif)";
            this.chkActive.UseVisualStyleBackColor = true;
            this.chkActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkActive.Location = new System.Drawing.Point(1054, 2);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(127, 28);
            this.chkActive.TabIndex = 4;
            //
            // lblFrom
            //
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFrom.AutoEllipsis = true;
            this.lblFrom.Text = "Başlangıç";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFrom.UseMnemonic = false;
            this.lblFrom.Location = new System.Drawing.Point(13, 40);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(101, 27);
            this.lblFrom.TabIndex = 5;
            //
            // dtpFrom
            //
            this.dtpFrom.Checked = false;
            this.dtpFrom.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.ShowCheckBox = true;
            this.dtpFrom.Location = new System.Drawing.Point(119, 41);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(199, 25);
            this.dtpFrom.TabIndex = 6;
            //
            // lblTo
            //
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTo.AutoEllipsis = true;
            this.lblTo.Text = "Bitiş";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTo.UseMnemonic = false;
            this.lblTo.Location = new System.Drawing.Point(334, 40);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(57, 27);
            this.lblTo.TabIndex = 7;
            //
            // dtpTo
            //
            this.dtpTo.Checked = false;
            this.dtpTo.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.ShowCheckBox = true;
            this.dtpTo.Location = new System.Drawing.Point(394, 41);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(199, 25);
            this.dtpTo.TabIndex = 8;
            //
            // lblCategory
            //
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCategory.AutoEllipsis = true;
            this.lblCategory.Text = "Kategori";
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCategory.UseMnemonic = false;
            this.lblCategory.Location = new System.Drawing.Point(612, 40);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(95, 27);
            this.lblCategory.TabIndex = 9;
            //
            // cmbCategory
            //
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbCategory.Location = new System.Drawing.Point(710, 40);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(470, 27);
            this.cmbCategory.TabIndex = 10;
            //
            // pnlKj
            //
            this.pnlKj.BackColor = System.Drawing.Color.White;
            this.pnlKj.Controls.Add(this.lblText2);
            this.pnlKj.Controls.Add(this.txtText2);
            this.pnlKj.Controls.Add(this.lblBumper);
            this.pnlKj.Controls.Add(this.cmbBumper);
            this.pnlKj.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKj.Location = new System.Drawing.Point(12, 152);
            this.pnlKj.Name = "pnlKj";
            this.pnlKj.Size = new System.Drawing.Size(1196, 43);
            this.pnlKj.TabIndex = 2;
            //
            // lblText2
            //
            this.lblText2.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblText2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblText2.AutoEllipsis = true;
            this.lblText2.Text = "Alt satır";
            this.lblText2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblText2.UseMnemonic = false;
            this.lblText2.Location = new System.Drawing.Point(13, 0);
            this.lblText2.Name = "lblText2";
            this.lblText2.Size = new System.Drawing.Size(101, 27);
            this.lblText2.TabIndex = 0;
            //
            // txtText2
            //
            this.txtText2.MaxLength = 500;
            this.txtText2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtText2.Location = new System.Drawing.Point(119, 1);
            this.txtText2.Name = "txtText2";
            this.txtText2.Size = new System.Drawing.Size(743, 25);
            this.txtText2.TabIndex = 1;
            //
            // lblBumper
            //
            this.lblBumper.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblBumper.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBumper.AutoEllipsis = true;
            this.lblBumper.Text = "Bumper";
            this.lblBumper.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBumper.UseMnemonic = false;
            this.lblBumper.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBumper.Location = new System.Drawing.Point(878, 0);
            this.lblBumper.Name = "lblBumper";
            this.lblBumper.Size = new System.Drawing.Size(92, 27);
            this.lblBumper.TabIndex = 2;
            //
            // cmbBumper
            //
            this.cmbBumper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBumper.FormattingEnabled = true;
            this.cmbBumper.Items.AddRange(new object[] {
                "Yok (0)",
                "Sessiz (1)",
                "Sesli (2)"});
            this.cmbBumper.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBumper.Location = new System.Drawing.Point(975, 0);
            this.cmbBumper.Name = "cmbBumper";
            this.cmbBumper.Size = new System.Drawing.Size(205, 27);
            this.cmbBumper.TabIndex = 3;
            //
            // pnlList
            //
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.pnlList.Controls.Add(this.lblList);
            this.pnlList.Controls.Add(this.btnUp);
            this.pnlList.Controls.Add(this.btnDown);
            this.pnlList.Controls.Add(this.lblFilter);
            this.pnlList.Controls.Add(this.cmbFilter);
            this.pnlList.Controls.Add(this.btnSendSelected);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlList.Location = new System.Drawing.Point(12, 195);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(1196, 52);
            this.pnlList.TabIndex = 3;
            //
            // lblList
            //
            this.lblList.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblList.AutoEllipsis = true;
            this.lblList.Text = "Kayıtlar";
            this.lblList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblList.UseMnemonic = false;
            this.lblList.Location = new System.Drawing.Point(1, 8);
            this.lblList.Name = "lblList";
            this.lblList.Size = new System.Drawing.Size(103, 36);
            this.lblList.TabIndex = 0;
            //
            // btnUp
            //
            this.btnUp.BackColor = System.Drawing.Color.White;
            this.btnUp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUp.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.btnUp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnUp.FlatAppearance.BorderSize = 1;
            this.btnUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUp.Text = "▲  Yukarı";
            this.btnUp.UseVisualStyleBackColor = false;
            this.btnUp.Location = new System.Drawing.Point(119, 9);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(104, 34);
            this.btnUp.TabIndex = 1;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            //
            // btnDown
            //
            this.btnDown.BackColor = System.Drawing.Color.White;
            this.btnDown.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDown.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.btnDown.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnDown.FlatAppearance.BorderSize = 1;
            this.btnDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDown.Text = "▼  Aşağı";
            this.btnDown.UseVisualStyleBackColor = false;
            this.btnDown.Location = new System.Drawing.Point(231, 9);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(104, 34);
            this.btnDown.TabIndex = 2;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            //
            // lblFilter
            //
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFilter.AutoEllipsis = true;
            this.lblFilter.Text = "Filtre";
            this.lblFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFilter.UseMnemonic = false;
            this.lblFilter.Location = new System.Drawing.Point(357, 12);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(64, 27);
            this.lblFilter.TabIndex = 3;
            //
            // cmbFilter
            //
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Location = new System.Drawing.Point(426, 13);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(314, 27);
            this.cmbFilter.TabIndex = 4;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            //
            // btnSendSelected
            //
            this.btnSendSelected.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnSendSelected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSendSelected.ForeColor = System.Drawing.Color.White;
            this.btnSendSelected.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.btnSendSelected.FlatAppearance.BorderSize = 0;
            this.btnSendSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendSelected.Text = "Seçiliyi yayına gönder";
            this.btnSendSelected.UseVisualStyleBackColor = false;
            this.btnSendSelected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendSelected.Location = new System.Drawing.Point(976, 8);
            this.btnSendSelected.Name = "btnSendSelected";
            this.btnSendSelected.Size = new System.Drawing.Size(220, 36);
            this.btnSendSelected.TabIndex = 5;
            this.btnSendSelected.Click += new System.EventHandler(this.btnSendSelected_Click);
            //
            // pnlGrid
            //
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(217, 226, 236);
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGrid.Controls.Add(this.dgvItems);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(12, 247);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(1196, 301);
            this.pnlGrid.TabIndex = 4;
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
                this.colCategory,
                this.colText1,
                this.colText2,
                this.colBumper,
                this.colSort,
                this.colActive,
                this.colFrom,
                this.colTo});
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
            this.dgvItems.Size = new System.Drawing.Size(1194, 299);
            this.dgvItems.TabIndex = 0;
            this.dgvItems.SelectionChanged += new System.EventHandler(this.dgvItems_SelectionChanged);
            //
            // colId
            //
            this.colId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colId.Width = 64;
            this.colId.HeaderText = "ID";
            this.colId.MinimumWidth = 48;
            this.colId.ReadOnly = true;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colId.Name = "colId";
            //
            // colCategory
            //
            this.colCategory.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colCategory.Width = 138;
            this.colCategory.HeaderText = "Kategori";
            this.colCategory.MinimumWidth = 48;
            this.colCategory.ReadOnly = true;
            this.colCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCategory.Name = "colCategory";
            //
            // colText1
            //
            this.colText1.FillWeight = 109F;
            this.colText1.HeaderText = "Metin";
            this.colText1.MinimumWidth = 136;
            this.colText1.ReadOnly = true;
            this.colText1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colText1.Name = "colText1";
            //
            // colText2
            //
            this.colText2.FillWeight = 100F;
            this.colText2.HeaderText = "Alt satır";
            this.colText2.MinimumWidth = 136;
            this.colText2.ReadOnly = true;
            this.colText2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colText2.Name = "colText2";
            //
            // colBumper
            //
            this.colBumper.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colBumper.Width = 96;
            this.colBumper.HeaderText = "Bumper";
            this.colBumper.MinimumWidth = 48;
            this.colBumper.ReadOnly = true;
            this.colBumper.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBumper.Name = "colBumper";
            //
            // colSort
            //
            this.colSort.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colSort.Width = 69;
            this.colSort.HeaderText = "Sıra";
            this.colSort.MinimumWidth = 48;
            this.colSort.ReadOnly = true;
            this.colSort.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSort.Name = "colSort";
            //
            // colActive
            //
            this.colActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colActive.Width = 68;
            this.colActive.HeaderText = "Aktif";
            this.colActive.MinimumWidth = 48;
            this.colActive.ReadOnly = true;
            this.colActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActive.Name = "colActive";
            //
            // colFrom
            //
            this.colFrom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colFrom.Width = 149;
            this.colFrom.HeaderText = "Başlangıç";
            this.colFrom.MinimumWidth = 48;
            this.colFrom.ReadOnly = true;
            this.colFrom.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFrom.Name = "colFrom";
            //
            // colTo
            //
            this.colTo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colTo.Width = 149;
            this.colTo.HeaderText = "Bitiş";
            this.colTo.MinimumWidth = 48;
            this.colTo.ReadOnly = true;
            this.colTo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTo.Name = "colTo";
            //
            // MessageCrudControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.pnlKj);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MessageCrudControl";
            this.Size = new System.Drawing.Size(1220, 560);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            this.pnlList.ResumeLayout(false);
            this.pnlKj.ResumeLayout(false);
            this.pnlKj.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSort)).EndInit();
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
        private System.Windows.Forms.Label lblText1;
        private System.Windows.Forms.TextBox txtText1;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.NumericUpDown numSort;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Panel pnlKj;
        private System.Windows.Forms.Label lblText2;
        private System.Windows.Forms.TextBox txtText2;
        private System.Windows.Forms.Label lblBumper;
        private System.Windows.Forms.ComboBox cmbBumper;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.Button btnSendSelected;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colText1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colText2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBumper;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSort;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
    }
}
