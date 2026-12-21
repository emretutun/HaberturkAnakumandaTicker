namespace HaberturkAnakumandaTicker.UI
{
    partial class WidgetHost
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.remove = new System.Windows.Forms.Button();
            this.remove.Name = "remove";
            this.remove.Dock = System.Windows.Forms.DockStyle.Right;
            this.remove.Width = 54;
            this.remove.Text = "AL";
            this.remove.BackColor = System.Drawing.Color.Firebrick;
            this.remove.ForeColor = System.Drawing.Color.White;
            this.remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.remove.FlatAppearance.BorderSize = 0;
            this.remove.Visible = false;
            this.remove.Click += new System.EventHandler(this.remove_Click);
            this.state = new System.Windows.Forms.Label();
            this.state.Name = "state";
            this.state.Height = 18;
            this.state.Dock = System.Windows.Forms.DockStyle.Top;
            this.state.Visible = false;
            this.state.ForeColor = System.Drawing.Color.White;
            this.state.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.state.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.action = new System.Windows.Forms.Button();
            this.viewport = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // action
            this.action.Name = "action";
            this.action.Location = new System.Drawing.Point(0, 0);
            this.action.Size = new System.Drawing.Size(360, 160);
            this.action.TabIndex = 0;
            this.action.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.action.UseVisualStyleBackColor = false;
            this.action.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.action.FlatAppearance.BorderSize = 0;
            this.action.Cursor = System.Windows.Forms.Cursors.Hand;
            this.action.UseMnemonic = false;
            this.action.Click += new System.EventHandler(this.action_Click);
            this.action.BackColor = System.Drawing.Color.FromArgb(31, 89, 166);
            this.action.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.action.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.action.Dock = System.Windows.Forms.DockStyle.Fill;
            this.action.Visible = false;
            // viewport
            this.viewport.Name = "viewport";
            this.viewport.Location = new System.Drawing.Point(0, 0);
            this.viewport.Size = new System.Drawing.Size(360, 160);
            this.viewport.TabIndex = 1;
            this.viewport.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.viewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewport.AutoScroll = true;
            this.viewport.Visible = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(239, 244, 249);
            this.ForeColor = System.Drawing.Color.FromArgb(23, 47, 74);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "WidgetHost";
            this.Size = new System.Drawing.Size(360, 160);
            this.Controls.Add(this.action);
            this.Controls.Add(this.remove);
            this.Controls.Add(this.state);
            this.Controls.Add(this.viewport);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.Label state;
        private System.Windows.Forms.Button action;
        private System.Windows.Forms.Button remove;
        private System.Windows.Forms.Panel viewport;
    }
}
