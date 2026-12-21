namespace HaberturkAnakumandaTicker.UI
{
    partial class WidgetCanvas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // WidgetCanvas
            this.AccessibleName = "Bileşen yerleşimi";
            this.AccessibleDescription = "Ok tuşları taşır, Shift ve oklar boyutlandırır. Enter ile düzenleyin.";
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(23, 48, 75);
            this.Name = "WidgetCanvas";
            this.Size = new System.Drawing.Size(576, 456);
            this.TabStop = true;
            this.ResumeLayout(false);
        }
    }
}
