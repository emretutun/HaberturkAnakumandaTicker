namespace HaberturkAnakumandaTicker.UI
{
    partial class QuickBroadcastControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(232)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(57)))), ((int)(((byte)(103)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOnAir = new System.Windows.Forms.Label();
            this.rbTek = new System.Windows.Forms.RadioButton();
            this.rbKj = new System.Windows.Forms.RadioButton();
            this.lblModeHint = new System.Windows.Forms.Label();
            this.lblText1 = new System.Windows.Forms.Label();
            this.txtText1 = new System.Windows.Forms.TextBox();
            this.lblCount1 = new System.Windows.Forms.Label();
            this.lblText2 = new System.Windows.Forms.Label();
            this.txtText2 = new System.Windows.Forms.TextBox();
            this.lblCount2 = new System.Windows.Forms.Label();
            this.lblBumper = new System.Windows.Forms.Label();
            this.cmbBumper = new System.Windows.Forms.ComboBox();
            this.lblRepeat = new System.Windows.Forms.Label();
            this.cmbRepeat = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSaveAir = new System.Windows.Forms.Button();
            this.lblListHint = new System.Windows.Forms.Label();
            this.lblMessagesTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvList = new System.Windows.Forms.DataGridView();
            this.lblSelected = new System.Windows.Forms.Label();
            this.btnAir = new System.Windows.Forms.Button();
            this.btnOff = new System.Windows.Forms.Button();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colText1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colText2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBumper = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvList)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Text = "Son Dakika";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Size = new System.Drawing.Size(132, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(18, 113, 86);
            this.lblTitle.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            //
            // lblOnAir
            //
            this.lblOnAir.AutoEllipsis = true;
            this.lblOnAir.ForeColor = System.Drawing.Color.FromArgb(52, 71, 86);
            this.lblOnAir.Text = "Durum bilinmiyor";
            this.lblOnAir.UseMnemonic = false;
            this.lblOnAir.Name = "lblOnAir";
            this.lblOnAir.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblOnAir.Location = new System.Drawing.Point(132, 0);
            this.lblOnAir.Size = new System.Drawing.Size(278, 28);
            this.lblOnAir.TabIndex = 1;
            this.lblOnAir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOnAir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblOnAir.BackColor = System.Drawing.Color.FromArgb(236, 242, 247);
            //
            // rbTek
            //
            this.rbTek.Checked = true;
            this.rbTek.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbTek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            this.rbTek.TabStop = true;
            this.rbTek.Text = "Tek satır";
            this.rbTek.UseVisualStyleBackColor = true;
            this.rbTek.Name = "rbTek";
            this.rbTek.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.rbTek.Location = new System.Drawing.Point(8, 30);
            this.rbTek.Size = new System.Drawing.Size(78, 21);
            this.rbTek.TabIndex = 2;
            this.rbTek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // rbKj
            //
            this.rbKj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbKj.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            this.rbKj.TabStop = false;
            this.rbKj.Text = "İki satır · KJ";
            this.rbKj.UseVisualStyleBackColor = true;
            this.rbKj.Name = "rbKj";
            this.rbKj.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.rbKj.Location = new System.Drawing.Point(92, 30);
            this.rbKj.Size = new System.Drawing.Size(102, 21);
            this.rbKj.TabIndex = 3;
            this.rbKj.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblModeHint
            //
            this.lblModeHint.AutoEllipsis = true;
            this.lblModeHint.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblModeHint.Text = "Yeni mesaj";
            this.lblModeHint.UseMnemonic = false;
            this.lblModeHint.Name = "lblModeHint";
            this.lblModeHint.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblModeHint.Location = new System.Drawing.Point(320, 30);
            this.lblModeHint.Size = new System.Drawing.Size(82, 21);
            this.lblModeHint.TabIndex = 5;
            this.lblModeHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblModeHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblText1
            //
            this.lblText1.AutoEllipsis = true;
            this.lblText1.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblText1.Text = "Metin";
            this.lblText1.UseMnemonic = false;
            this.lblText1.Name = "lblText1";
            this.lblText1.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblText1.Location = new System.Drawing.Point(8, 54);
            this.lblText1.Size = new System.Drawing.Size(55, 23);
            this.lblText1.TabIndex = 6;
            this.lblText1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblText1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtText1
            //
            this.txtText1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            this.txtText1.Name = "txtText1";
            this.txtText1.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtText1.Location = new System.Drawing.Point(66, 54);
            this.txtText1.Size = new System.Drawing.Size(275, 23);
            this.txtText1.TabIndex = 7;
            this.txtText1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblCount1
            //
            this.lblCount1.AutoEllipsis = true;
            this.lblCount1.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblCount1.Text = "0 / 500";
            this.lblCount1.UseMnemonic = false;
            this.lblCount1.Name = "lblCount1";
            this.lblCount1.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblCount1.Location = new System.Drawing.Point(343, 54);
            this.lblCount1.Size = new System.Drawing.Size(60, 22);
            this.lblCount1.TabIndex = 8;
            this.lblCount1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblCount1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblText2
            //
            this.lblText2.AutoEllipsis = true;
            this.lblText2.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblText2.Text = "Alt satır";
            this.lblText2.UseMnemonic = false;
            this.lblText2.Name = "lblText2";
            this.lblText2.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblText2.Location = new System.Drawing.Point(8, 80);
            this.lblText2.Size = new System.Drawing.Size(55, 23);
            this.lblText2.TabIndex = 9;
            this.lblText2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblText2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtText2
            //
            this.txtText2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            this.txtText2.Name = "txtText2";
            this.txtText2.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtText2.Location = new System.Drawing.Point(66, 80);
            this.txtText2.Size = new System.Drawing.Size(275, 23);
            this.txtText2.TabIndex = 10;
            this.txtText2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            //
            // lblCount2
            //
            this.lblCount2.AutoEllipsis = true;
            this.lblCount2.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblCount2.Text = "0 / 64";
            this.lblCount2.UseMnemonic = false;
            this.lblCount2.Name = "lblCount2";
            this.lblCount2.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblCount2.Location = new System.Drawing.Point(343, 80);
            this.lblCount2.Size = new System.Drawing.Size(60, 22);
            this.lblCount2.TabIndex = 11;
            this.lblCount2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblCount2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblBumper
            //
            this.lblBumper.AutoEllipsis = true;
            this.lblBumper.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblBumper.Text = "Bumper";
            this.lblBumper.UseMnemonic = false;
            this.lblBumper.Name = "lblBumper";
            this.lblBumper.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblBumper.Location = new System.Drawing.Point(8, 108);
            this.lblBumper.Size = new System.Drawing.Size(54, 22);
            this.lblBumper.TabIndex = 12;
            this.lblBumper.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblBumper.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cmbBumper
            //
            this.cmbBumper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBumper.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            this.cmbBumper.FormattingEnabled = true;
            this.cmbBumper.Name = "cmbBumper";
            this.cmbBumper.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.cmbBumper.Location = new System.Drawing.Point(65, 108);
            this.cmbBumper.Size = new System.Drawing.Size(80, 23);
            this.cmbBumper.TabIndex = 13;
            this.cmbBumper.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.cmbBumper.Items.AddRange(new object[] { "Yok", "Sessiz", "Sesli" });
            //
            // lblRepeat
            //
            this.lblRepeat.AutoEllipsis = true;
            this.lblRepeat.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblRepeat.Text = "Tekrar";
            this.lblRepeat.UseMnemonic = false;
            this.lblRepeat.Name = "lblRepeat";
            this.lblRepeat.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblRepeat.Location = new System.Drawing.Point(8, 108);
            this.lblRepeat.Size = new System.Drawing.Size(54, 22);
            this.lblRepeat.TabIndex = 14;
            this.lblRepeat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblRepeat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cmbRepeat
            //
            this.cmbRepeat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRepeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(67)))));
            this.cmbRepeat.FormattingEnabled = true;
            this.cmbRepeat.Name = "cmbRepeat";
            this.cmbRepeat.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.cmbRepeat.Location = new System.Drawing.Point(65, 108);
            this.cmbRepeat.Size = new System.Drawing.Size(80, 23);
            this.cmbRepeat.TabIndex = 15;
            this.cmbRepeat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.cmbRepeat.Items.AddRange(new object[] { "Sürekli", "1 kez", "3 kez", "5 kez" });
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(95)))), ((int)(((byte)(175)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Text = "Listeye ekle";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Enabled = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnSave.Location = new System.Drawing.Point(166, 106);
            this.btnSave.Size = new System.Drawing.Size(96, 26);
            this.btnSave.TabIndex = 14;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnSaveAir
            //
            this.btnSaveAir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            this.btnSaveAir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveAir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(117)))), ((int)(((byte)(83)))));
            this.btnSaveAir.FlatAppearance.BorderSize = 0;
            this.btnSaveAir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveAir.ForeColor = System.Drawing.Color.White;
            this.btnSaveAir.Text = "Ekle ve yayına ver";
            this.btnSaveAir.UseVisualStyleBackColor = false;
            this.btnSaveAir.Enabled = false;
            this.btnSaveAir.Name = "btnSaveAir";
            this.btnSaveAir.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnSaveAir.Location = new System.Drawing.Point(267, 106);
            this.btnSaveAir.Size = new System.Drawing.Size(135, 26);
            this.btnSaveAir.TabIndex = 15;
            this.btnSaveAir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // lblListHint
            //
            this.lblListHint.AutoEllipsis = true;
            this.lblListHint.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblListHint.Text = "Listeye mesaj eklemek için yukarıdaki alanı doldurun.";
            this.lblListHint.UseMnemonic = false;
            this.lblListHint.Name = "lblListHint";
            this.lblListHint.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblListHint.Location = new System.Drawing.Point(9, 81);
            this.lblListHint.Size = new System.Drawing.Size(392, 22);
            this.lblListHint.TabIndex = 16;
            this.lblListHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblListHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblListHint.Visible = false;
            //
            // lblMessagesTitle
            //
            this.lblMessagesTitle.AutoEllipsis = true;
            this.lblMessagesTitle.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.lblMessagesTitle.Text = "Kayıtlı mesajlar";
            this.lblMessagesTitle.UseMnemonic = false;
            this.lblMessagesTitle.Name = "lblMessagesTitle";
            this.lblMessagesTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.lblMessagesTitle.Location = new System.Drawing.Point(8, 135);
            this.lblMessagesTitle.Size = new System.Drawing.Size(154, 23);
            this.lblMessagesTitle.TabIndex = 17;
            this.lblMessagesTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMessagesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnRefresh
            //
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(236)))));
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(95)))), ((int)(((byte)(175)))));
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnRefresh.Location = new System.Drawing.Point(235, 135);
            this.btnRefresh.Size = new System.Drawing.Size(73, 23);
            this.btnRefresh.TabIndex = 18;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(236)))));
            this.btnDelete.FlatAppearance.BorderSize = 1;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.btnDelete.Text = "Seçileni sil";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Enabled = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnDelete.Location = new System.Drawing.Point(312, 135);
            this.btnDelete.Size = new System.Drawing.Size(90, 23);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // dgvList
            //
            this.dgvList.AllowUserToAddRows = false;
            this.dgvList.AllowUserToDeleteRows = false;
            this.dgvList.AllowUserToResizeRows = false;
            this.dgvList.BackgroundColor = System.Drawing.Color.White;
            this.dgvList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvList.ColumnHeadersHeight = 23;
            this.dgvList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvList.EnableHeadersVisualStyles = false;
            this.dgvList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(236)))));
            this.dgvList.MultiSelect = false;
            this.dgvList.RowHeadersVisible = false;
            this.dgvList.RowTemplate.Height = 23;
            this.dgvList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvList.ReadOnly = true;
            this.dgvList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvList.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvList.Name = "dgvList";
            this.dgvList.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.dgvList.Location = new System.Drawing.Point(8, 161);
            this.dgvList.Size = new System.Drawing.Size(394, 56);
            this.dgvList.TabIndex = 20;
            this.dgvList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.dgvList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colText1,
            this.colText2,
            this.colBumper});
            //
            // lblSelected
            //
            this.lblSelected.AutoEllipsis = true;
            this.lblSelected.ForeColor = System.Drawing.Color.FromArgb(73, 95, 112);
            this.lblSelected.Text = "Yayın için listeden bir mesaj seçin.";
            this.lblSelected.UseMnemonic = false;
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblSelected.Location = new System.Drawing.Point(8, 217);
            this.lblSelected.Size = new System.Drawing.Size(394, 20);
            this.lblSelected.TabIndex = 21;
            this.lblSelected.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblSelected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnAir
            //
            this.btnAir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            this.btnAir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(117)))), ((int)(((byte)(83)))));
            this.btnAir.FlatAppearance.BorderSize = 0;
            this.btnAir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAir.ForeColor = System.Drawing.Color.White;
            this.btnAir.Text = "SEÇİLENİ YAYINA VER";
            this.btnAir.UseVisualStyleBackColor = false;
            this.btnAir.Enabled = false;
            this.btnAir.Name = "btnAir";
            this.btnAir.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.btnAir.Location = new System.Drawing.Point(8, 238);
            this.btnAir.Size = new System.Drawing.Size(253, 30);
            this.btnAir.TabIndex = 22;
            this.btnAir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // btnOff
            //
            this.btnOff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.btnOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOff.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(46)))), ((int)(((byte)(64)))));
            this.btnOff.FlatAppearance.BorderSize = 0;
            this.btnOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOff.ForeColor = System.Drawing.Color.White;
            this.btnOff.Text = "YAYINDAN AL";
            this.btnOff.UseVisualStyleBackColor = false;
            this.btnOff.Name = "btnOff";
            this.btnOff.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnOff.Location = new System.Drawing.Point(266, 238);
            this.btnOff.Size = new System.Drawing.Size(136, 30);
            this.btnOff.TabIndex = 23;
            this.btnOff.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            //
            // colTime
            //
            this.colTime.HeaderText = "Giriş zamanı";
            this.colTime.ReadOnly = true;
            this.colTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTime.Width = 85;
            this.colTime.Name = "colTime";
            //
            // colText1
            //
            this.colText1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colText1.FillWeight = 50F;
            this.colText1.HeaderText = "Metin";
            this.colText1.ReadOnly = true;
            this.colText1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colText1.MinimumWidth = 85;
            this.colText1.Name = "colText1";
            //
            // colText2
            //
            this.colText2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colText2.FillWeight = 50F;
            this.colText2.HeaderText = "Alt satır";
            this.colText2.ReadOnly = true;
            this.colText2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colText2.MinimumWidth = 85;
            this.colText2.Name = "colText2";
            //
            // colBumper
            //
            this.colBumper.HeaderText = "Bumper";
            this.colBumper.ReadOnly = true;
            this.colBumper.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBumper.Width = 64;
            this.colBumper.Name = "colBumper";
            this.Controls.Add(this.btnOff);
            this.Controls.Add(this.btnAir);
            this.Controls.Add(this.lblSelected);
            this.Controls.Add(this.dgvList);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblMessagesTitle);
            this.Controls.Add(this.lblListHint);
            this.Controls.Add(this.btnSaveAir);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbRepeat);
            this.Controls.Add(this.lblRepeat);
            this.Controls.Add(this.cmbBumper);
            this.Controls.Add(this.lblBumper);
            this.Controls.Add(this.lblCount2);
            this.Controls.Add(this.txtText2);
            this.Controls.Add(this.lblText2);
            this.Controls.Add(this.lblCount1);
            this.Controls.Add(this.txtText1);
            this.Controls.Add(this.lblText1);
            this.Controls.Add(this.lblModeHint);
            this.Controls.Add(this.rbKj);
            this.Controls.Add(this.rbTek);
            this.Controls.Add(this.lblOnAir);
            this.Controls.Add(this.lblTitle);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(24, 45, 62);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.Name = "QuickBroadcastControl";
            this.Size = new System.Drawing.Size(410, 274);
            this.rbTek.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            this.rbKj.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            this.txtText1.TextChanged += new System.EventHandler(this.draft_TextChanged);
            this.txtText2.TextChanged += new System.EventHandler(this.draft_TextChanged);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.EnabledChanged += new System.EventHandler(this.action_EnabledChanged);
            this.btnSaveAir.Click += new System.EventHandler(this.btnSaveAir_Click);
            this.btnSaveAir.EnabledChanged += new System.EventHandler(this.action_EnabledChanged);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.dgvList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvList_CellDoubleClick);
            this.dgvList.SelectionChanged += new System.EventHandler(this.dgvList_SelectionChanged);
            this.btnAir.Click += new System.EventHandler(this.btnAir_Click);
            this.btnAir.EnabledChanged += new System.EventHandler(this.action_EnabledChanged);
            this.btnOff.Click += new System.EventHandler(this.btnOff_Click);
            ((System.ComponentModel.ISupportInitialize)(this.dgvList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOnAir;
        private System.Windows.Forms.RadioButton rbTek;
        private System.Windows.Forms.RadioButton rbKj;
        private System.Windows.Forms.Label lblModeHint;
        private System.Windows.Forms.Label lblText1;
        private System.Windows.Forms.TextBox txtText1;
        private System.Windows.Forms.Label lblCount1;
        private System.Windows.Forms.Label lblText2;
        private System.Windows.Forms.TextBox txtText2;
        private System.Windows.Forms.Label lblCount2;
        private System.Windows.Forms.Label lblBumper;
        private System.Windows.Forms.ComboBox cmbBumper;
        private System.Windows.Forms.Label lblRepeat;
        private System.Windows.Forms.ComboBox cmbRepeat;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSaveAir;
        private System.Windows.Forms.Label lblListHint;
        private System.Windows.Forms.Label lblMessagesTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvList;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.Button btnAir;
        private System.Windows.Forms.Button btnOff;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colText1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colText2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBumper;
    }
}
