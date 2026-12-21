namespace HaberturkAnakumandaTicker.UI
{
    partial class DesignedWidget
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.titleBar = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.statusBadge = new System.Windows.Forms.Label();
            this.viewport = new System.Windows.Forms.Panel();
            this.surface = new System.Windows.Forms.TableLayoutPanel();
            this.help = new System.Windows.Forms.ToolTip(this.components);
            this.titleBar.SuspendLayout();
            this.viewport.SuspendLayout();
            this.SuspendLayout();
            // titleBar
            this.titleBar.Controls.Add(this.heading);
            this.titleBar.Controls.Add(this.statusBadge);
            this.titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleBar.Name = "titleBar";
            this.titleBar.Size = new System.Drawing.Size(480, 28);
            this.titleBar.TabIndex = 0;
            // heading
            this.heading.AutoEllipsis = true;
            this.heading.BackColor = System.Drawing.Color.FromArgb(17, 106, 88);
            this.heading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.heading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.White;
            this.heading.Location = new System.Drawing.Point(0, 0);
            this.heading.Name = "heading";
            this.heading.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.heading.Size = new System.Drawing.Size(480, 28);
            this.heading.TabIndex = 0;
            this.heading.Text = "ÖZEL PANEL";
            this.heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.heading.UseMnemonic = false;
            // statusBadge
            this.statusBadge.AutoEllipsis = true;
            this.statusBadge.BackColor = System.Drawing.Color.FromArgb(46, 65, 86);
            this.statusBadge.Dock = System.Windows.Forms.DockStyle.Right;
            this.statusBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.statusBadge.ForeColor = System.Drawing.Color.White;
            this.statusBadge.Location = new System.Drawing.Point(376, 0);
            this.statusBadge.Name = "statusBadge";
            this.statusBadge.Size = new System.Drawing.Size(104, 28);
            this.statusBadge.TabIndex = 1;
            this.statusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.statusBadge.UseMnemonic = false;
            this.statusBadge.Visible = false;
            // viewport
            this.viewport.AutoScroll = true;
            this.viewport.Controls.Add(this.surface);
            this.viewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewport.Location = new System.Drawing.Point(0, 28);
            this.viewport.Name = "viewport";
            this.viewport.Size = new System.Drawing.Size(480, 232);
            this.viewport.TabIndex = 1;
            // surface
            this.surface.ColumnCount = 12;
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.surface.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.surface.Location = new System.Drawing.Point(0, 0);
            this.surface.Name = "surface";
            this.surface.RowCount = 12;
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.surface.Size = new System.Drawing.Size(480, 232);
            this.surface.TabIndex = 0;
            // DesignedWidget
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.viewport);
            this.Controls.Add(this.titleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(23, 47, 74);
            this.Name = "DesignedWidget";
            this.Size = new System.Drawing.Size(480, 260);
            this.titleBar.ResumeLayout(false);
            this.viewport.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label statusBadge;
        private System.Windows.Forms.Panel viewport;
        private System.Windows.Forms.TableLayoutPanel surface;
        private System.Windows.Forms.ToolTip help;
    }
}
