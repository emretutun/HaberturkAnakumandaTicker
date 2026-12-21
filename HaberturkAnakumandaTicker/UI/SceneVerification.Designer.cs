namespace HaberturkAnakumandaTicker.UI
{
    partial class SceneVerification
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.heading = new System.Windows.Forms.Label();
            this.closeReport = new System.Windows.Forms.Button();
            this.summary = new System.Windows.Forms.Label();
            this.details = new System.Windows.Forms.TextBox();
            this.footnote = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // heading
            this.heading.Name = "heading";
            this.heading.Location = new System.Drawing.Point(0, 0);
            this.heading.Size = new System.Drawing.Size(404, 34);
            this.heading.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.heading.Text = "   SAHNE DOĞRULAMA";
            this.heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.heading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.White;
            this.heading.BackColor = System.Drawing.Color.FromArgb(23, 48, 75);
            // closeReport
            this.closeReport.Name = "closeReport";
            this.closeReport.Location = new System.Drawing.Point(404, 0);
            this.closeReport.Size = new System.Drawing.Size(132, 34);
            this.closeReport.TabIndex = 0;
            this.closeReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.closeReport.Text = "Kapat    Esc";
            this.closeReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.closeReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeReport.FlatAppearance.BorderSize = 0;
            this.closeReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeReport.BackColor = System.Drawing.Color.FromArgb(56, 85, 116);
            this.closeReport.ForeColor = System.Drawing.Color.White;
            this.closeReport.UseVisualStyleBackColor = false;
            this.closeReport.Click += new System.EventHandler(this.closeReport_Click);
            // summary
            this.summary.Name = "summary";
            this.summary.Location = new System.Drawing.Point(12, 38);
            this.summary.Size = new System.Drawing.Size(512, 52);
            this.summary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.summary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.summary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.summary.UseMnemonic = false;
            this.summary.AutoEllipsis = true;
            // details
            this.details.Name = "details";
            this.details.AccessibleName = "Sahne doğrulama sonuçları";
            this.details.Location = new System.Drawing.Point(12, 94);
            this.details.Size = new System.Drawing.Size(512, 274);
            this.details.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.details.TabIndex = 1;
            this.details.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.details.ReadOnly = true;
            this.details.Multiline = true;
            this.details.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.details.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.details.BackColor = System.Drawing.Color.FromArgb(239, 244, 249);
            this.details.ForeColor = System.Drawing.Color.FromArgb(23, 48, 75);
            // footnote
            this.footnote.Name = "footnote";
            this.footnote.Location = new System.Drawing.Point(12, 374);
            this.footnote.Size = new System.Drawing.Size(512, 44);
            this.footnote.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.footnote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.footnote.Text = "Yalnızca okuma yapılır. Sahne yüklenmez, yayın değişmez.";
            // SceneVerification
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(23, 48, 75);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "SceneVerification";
            this.Size = new System.Drawing.Size(536, 421);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.closeReport);
            this.Controls.Add(this.summary);
            this.Controls.Add(this.details);
            this.Controls.Add(this.footnote);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Button closeReport;
        private System.Windows.Forms.Label summary;
        private System.Windows.Forms.TextBox details;
        private System.Windows.Forms.Label footnote;
    }
}
