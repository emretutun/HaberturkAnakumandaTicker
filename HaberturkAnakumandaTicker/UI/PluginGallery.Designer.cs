namespace HaberturkAnakumandaTicker.UI
{
    partial class PluginGallery
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.findLabel = new System.Windows.Forms.Label();
            this.filter = new System.Windows.Forms.TextBox();
            this.list = new System.Windows.Forms.ListBox();
            this.use = new System.Windows.Forms.Button();
            this.close = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // findLabel
            this.findLabel.Name = "findLabel";
            this.findLabel.Location = new System.Drawing.Point(9, 9);
            this.findLabel.Size = new System.Drawing.Size(80, 26);
            this.findLabel.Text = "Plugin ara";
            this.findLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // filter
            this.filter.Name = "filter";
            this.filter.Location = new System.Drawing.Point(92, 10);
            this.filter.Size = new System.Drawing.Size(246, 26);
            this.filter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.filter.TabIndex = 0;
            this.filter.TextChanged += new System.EventHandler(this.filter_TextChanged);
            // list
            this.list.Name = "list";
            this.list.Location = new System.Drawing.Point(8, 46);
            this.list.Size = new System.Drawing.Size(520, 312);
            this.list.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.list.TabIndex = 1;
            this.list.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.list.ItemHeight = 48;
            this.list.IntegralHeight = false;
            this.list.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.list.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.list_DrawItem);
            this.list.DoubleClick += new System.EventHandler(this.use_Click);
            // use
            this.use.Name = "use";
            this.use.Location = new System.Drawing.Point(346, 7);
            this.use.Size = new System.Drawing.Size(88, 31);
            this.use.TabIndex = 2;
            this.use.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.use.Text = "Seç";
            this.use.ForeColor = System.Drawing.Color.White;
            this.use.BackColor = System.Drawing.Color.FromArgb(12, 112, 86);
            this.use.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.use.FlatAppearance.BorderSize = 0;
            this.use.Click += new System.EventHandler(this.use_Click);
            // close
            this.close.Name = "close";
            this.close.Location = new System.Drawing.Point(442, 7);
            this.close.Size = new System.Drawing.Size(86, 31);
            this.close.TabIndex = 3;
            this.close.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.close.Text = "Kapat";
            this.close.BackColor = System.Drawing.Color.FromArgb(225, 235, 245);
            this.close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.close.FlatAppearance.BorderSize = 0;
            this.close.Click += new System.EventHandler(this.close_Click);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Name = "PluginGallery";
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.BackColor = System.Drawing.Color.White;
            this.Size = new System.Drawing.Size(536, 366);
            this.Controls.Add(this.findLabel);
            this.Controls.Add(this.filter);
            this.Controls.Add(this.list);
            this.Controls.Add(this.use);
            this.Controls.Add(this.close);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label findLabel;
        private System.Windows.Forms.TextBox filter;
        private System.Windows.Forms.ListBox list;
        private System.Windows.Forms.Button use;
        private System.Windows.Forms.Button close;
    }
}
