namespace HaberturkAnakumandaTicker.UI
{
    partial class DesignedPart
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (icon?.Image != null) icon.Image.Dispose();
                if (picker != null) picker.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.editors = new System.Windows.Forms.Panel();
            this.header = new System.Windows.Forms.Panel();
            this.caption = new System.Windows.Forms.Label();
            this.icon = new System.Windows.Forms.PictureBox();
            this.toggleBadge = new System.Windows.Forms.Label();
            this.line = new System.Windows.Forms.Panel();
            this.field = new System.Windows.Forms.TextBox();
            this.number = new System.Windows.Forms.NumericUpDown();
            this.choice = new System.Windows.Forms.ComboBox();
            this.slider = new System.Windows.Forms.TrackBar();
            this.amount = new System.Windows.Forms.Label();
            this.color = new System.Windows.Forms.Button();
            this.toggle = new System.Windows.Forms.CheckBox();
            this.apply = new System.Windows.Forms.Button();
            this.commands = new System.Windows.Forms.Panel();
            this.commandBadge = new System.Windows.Forms.Label();
            this.buttonBar = new System.Windows.Forms.TableLayoutPanel();
            this.give = new System.Windows.Forms.Button();
            this.take = new System.Windows.Forms.Button();
            this.picker = new System.Windows.Forms.ColorDialog();
            this.hint = new System.Windows.Forms.ToolTip(this.components);
            this.editors.SuspendLayout();
            this.header.SuspendLayout();
            this.line.SuspendLayout();
            this.commands.SuspendLayout();
            this.buttonBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.number)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.slider)).BeginInit();
            this.SuspendLayout();
            // editors
            this.editors.Name = "editors";
            this.editors.Size = new System.Drawing.Size(240, 46);
            this.editors.TabIndex = 0;
            this.editors.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.editors.Controls.Add(this.line);
            this.editors.Controls.Add(this.header);
            // header
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(240, 20);
            this.header.TabIndex = 1;
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Controls.Add(this.caption);
            this.header.Controls.Add(this.icon);
            this.header.Controls.Add(this.toggleBadge);
            // toggleBadge
            this.toggleBadge.BackColor = System.Drawing.Color.FromArgb(46, 65, 86);
            this.toggleBadge.Dock = System.Windows.Forms.DockStyle.Right;
            this.toggleBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.toggleBadge.ForeColor = System.Drawing.Color.White;
            this.toggleBadge.Location = new System.Drawing.Point(152, 0);
            this.toggleBadge.Name = "toggleBadge";
            this.toggleBadge.Size = new System.Drawing.Size(88, 20);
            this.toggleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toggleBadge.UseMnemonic = false;
            this.toggleBadge.Visible = false;
            // caption
            this.caption.Name = "caption";
            this.caption.Size = new System.Drawing.Size(220, 20);
            this.caption.TabIndex = 2;
            this.caption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.caption.AutoEllipsis = true;
            this.caption.UseMnemonic = false;
            this.caption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.caption.Location = new System.Drawing.Point(20, 0);
            this.caption.Text = "Alan";
            this.caption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.caption.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            // icon
            this.icon.Name = "icon";
            this.icon.Size = new System.Drawing.Size(20, 20);
            this.icon.TabIndex = 3;
            this.icon.Dock = System.Windows.Forms.DockStyle.Left;
            this.icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.icon.TabStop = false;
            // line
            this.line.Name = "line";
            this.line.Size = new System.Drawing.Size(240, 26);
            this.line.TabIndex = 4;
            this.line.Dock = System.Windows.Forms.DockStyle.Fill;
            this.line.Location = new System.Drawing.Point(0, 20);
            this.line.Controls.Add(this.field);
            this.line.Controls.Add(this.number);
            this.line.Controls.Add(this.choice);
            this.line.Controls.Add(this.slider);
            this.line.Controls.Add(this.color);
            this.line.Controls.Add(this.toggle);
            this.line.Controls.Add(this.amount);
            this.line.Controls.Add(this.apply);
            // field
            this.field.Name = "field";
            this.field.Size = new System.Drawing.Size(184, 26);
            this.field.TabIndex = 5;
            this.field.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.field.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.field.ForeColor = System.Drawing.Color.FromArgb(23, 47, 74);
            this.field.Dock = System.Windows.Forms.DockStyle.Fill;
            this.field.MaxLength = 500;
            // number
            this.number.Name = "number";
            this.number.Size = new System.Drawing.Size(184, 26);
            this.number.TabIndex = 6;
            this.number.Dock = System.Windows.Forms.DockStyle.Fill;
            this.number.Visible = false;
            // choice
            this.choice.Name = "choice";
            this.choice.Size = new System.Drawing.Size(184, 26);
            this.choice.TabIndex = 7;
            this.choice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.choice.Visible = false;
            this.choice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // slider
            this.slider.Name = "slider";
            this.slider.Size = new System.Drawing.Size(132, 26);
            this.slider.TabIndex = 8;
            this.slider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.slider.Visible = false;
            this.slider.AutoSize = false;
            this.slider.TickStyle = System.Windows.Forms.TickStyle.None;
            this.slider.ValueChanged += new System.EventHandler(this.slider_ValueChanged);
            // amount
            this.amount.Name = "amount";
            this.amount.Size = new System.Drawing.Size(52, 26);
            this.amount.TabIndex = 9;
            this.amount.Dock = System.Windows.Forms.DockStyle.Right;
            this.amount.AutoEllipsis = true;
            this.amount.UseMnemonic = false;
            this.amount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.amount.Location = new System.Drawing.Point(132, 0);
            this.amount.Visible = false;
            this.amount.Text = "0";
            // color
            this.color.Name = "color";
            this.color.Size = new System.Drawing.Size(184, 26);
            this.color.TabIndex = 10;
            this.color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.color.BackColor = System.Drawing.Color.FromArgb(26, 84, 141);
            this.color.ForeColor = System.Drawing.Color.White;
            this.color.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.color.FlatAppearance.BorderSize = 0;
            this.color.Cursor = System.Windows.Forms.Cursors.Hand;
            this.color.UseMnemonic = false;
            this.color.UseVisualStyleBackColor = false;
            this.color.AutoEllipsis = true;
            this.color.Click += new System.EventHandler(this.color_Click);
            this.color.Text = "Renk seç";
            this.color.Visible = false;
            // toggle
            this.toggle.Name = "toggle";
            this.toggle.Size = new System.Drawing.Size(240, 26);
            this.toggle.TabIndex = 11;
            this.toggle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toggle.Text = "Etkin";
            this.toggle.Visible = false;
            this.toggle.Click += new System.EventHandler(this.send_Click);
            // apply
            this.apply.Name = "apply";
            this.apply.Size = new System.Drawing.Size(56, 26);
            this.apply.TabIndex = 12;
            this.apply.Dock = System.Windows.Forms.DockStyle.Right;
            this.apply.BackColor = System.Drawing.Color.FromArgb(26, 84, 141);
            this.apply.ForeColor = System.Drawing.Color.White;
            this.apply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.apply.FlatAppearance.BorderSize = 0;
            this.apply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.apply.UseMnemonic = false;
            this.apply.UseVisualStyleBackColor = false;
            this.apply.AutoEllipsis = true;
            this.apply.Click += new System.EventHandler(this.send_Click);
            this.apply.Location = new System.Drawing.Point(184, 0);
            this.apply.Text = "Uygula";
            // commands
            this.commands.Name = "commands";
            this.commands.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.commands.Location = new System.Drawing.Point(0, 3);
            this.commands.Size = new System.Drawing.Size(240, 40);
            this.commands.TabIndex = 13;
            this.commands.Visible = false;
            this.commands.Controls.Add(this.buttonBar);
            this.commands.Controls.Add(this.commandBadge);
            // commandBadge
            this.commandBadge.AutoEllipsis = true;
            this.commandBadge.BackColor = System.Drawing.Color.FromArgb(46, 65, 86);
            this.commandBadge.Dock = System.Windows.Forms.DockStyle.Top;
            this.commandBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.commandBadge.ForeColor = System.Drawing.Color.White;
            this.commandBadge.Name = "commandBadge";
            this.commandBadge.Size = new System.Drawing.Size(240, 19);
            this.commandBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.commandBadge.UseMnemonic = false;
            this.commandBadge.Visible = false;
            // buttonBar
            this.buttonBar.ColumnCount = 2;
            this.buttonBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonBar.Controls.Add(this.give, 0, 0);
            this.buttonBar.Controls.Add(this.take, 1, 0);
            this.buttonBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonBar.Name = "buttonBar";
            this.buttonBar.RowCount = 1;
            this.buttonBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.buttonBar.Size = new System.Drawing.Size(240, 40);
            this.buttonBar.TabIndex = 0;
            // give
            this.give.Name = "give";
            this.give.Size = new System.Drawing.Size(117, 40);
            this.give.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.give.TabIndex = 14;
            this.give.Dock = System.Windows.Forms.DockStyle.Fill;
            this.give.BackColor = System.Drawing.Color.FromArgb(26, 84, 141);
            this.give.ForeColor = System.Drawing.Color.White;
            this.give.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.give.FlatAppearance.BorderSize = 0;
            this.give.Cursor = System.Windows.Forms.Cursors.Hand;
            this.give.UseMnemonic = false;
            this.give.UseVisualStyleBackColor = false;
            this.give.AutoEllipsis = true;
            this.give.Click += new System.EventHandler(this.send_Click);
            this.give.Text = "VER";
            this.give.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            // take
            this.take.Name = "take";
            this.take.Size = new System.Drawing.Size(117, 40);
            this.take.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.take.TabIndex = 15;
            this.take.Dock = System.Windows.Forms.DockStyle.Fill;
            this.take.BackColor = System.Drawing.Color.FromArgb(182, 43, 63);
            this.take.ForeColor = System.Drawing.Color.White;
            this.take.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.take.FlatAppearance.BorderSize = 0;
            this.take.Cursor = System.Windows.Forms.Cursors.Hand;
            this.take.UseMnemonic = false;
            this.take.UseVisualStyleBackColor = false;
            this.take.AutoEllipsis = true;
            this.take.Click += new System.EventHandler(this.send_Click);
            this.take.Location = new System.Drawing.Point(123, 0);
            this.take.Text = "AL";
            this.take.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            // picker
            this.picker.AnyColor = true;
            this.picker.FullOpen = true;
            // hint
            this.hint.AutoPopDelay = 8000;
            // DesignedPart
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(23, 47, 74);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "DesignedPart";
            this.Size = new System.Drawing.Size(240, 46);
            this.Controls.Add(this.editors);
            this.Controls.Add(this.commands);
            this.SizeChanged += new System.EventHandler(this.DesignedPart_SizeChanged);
            this.editors.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.line.ResumeLayout(false);
            this.commands.ResumeLayout(false);
            this.buttonBar.ResumeLayout(false);
            this.line.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.number)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.slider)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel editors;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label caption;
        private System.Windows.Forms.PictureBox icon;
        private System.Windows.Forms.Label toggleBadge;
        private System.Windows.Forms.Panel line;
        private System.Windows.Forms.TextBox field;
        private System.Windows.Forms.NumericUpDown number;
        private System.Windows.Forms.ComboBox choice;
        private System.Windows.Forms.TrackBar slider;
        private System.Windows.Forms.Label amount;
        private System.Windows.Forms.Button color;
        private System.Windows.Forms.CheckBox toggle;
        private System.Windows.Forms.Button apply;
        private System.Windows.Forms.Panel commands;
        private System.Windows.Forms.TableLayoutPanel buttonBar;
        private System.Windows.Forms.Label commandBadge;
        private System.Windows.Forms.Button give;
        private System.Windows.Forms.Button take;
        private System.Windows.Forms.ColorDialog picker;
        private System.Windows.Forms.ToolTip hint;
    }
}
