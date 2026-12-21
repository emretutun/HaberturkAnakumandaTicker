namespace HaberturkAnakumandaTicker.UI
{
    partial class GuideForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblStep1 = new System.Windows.Forms.Label();
            this.lblStep1Title = new System.Windows.Forms.Label();
            this.lblStep1Text = new System.Windows.Forms.Label();
            this.lblStep2 = new System.Windows.Forms.Label();
            this.lblStep2Title = new System.Windows.Forms.Label();
            this.lblStep2Text = new System.Windows.Forms.Label();
            this.lblStep3 = new System.Windows.Forms.Label();
            this.lblStep3Title = new System.Windows.Forms.Label();
            this.lblStep3Text = new System.Windows.Forms.Label();
            this.lblStep4 = new System.Windows.Forms.Label();
            this.lblStep4Title = new System.Windows.Forms.Label();
            this.lblStep4Text = new System.Windows.Forms.Label();
            this.lblStep5 = new System.Windows.Forms.Label();
            this.lblStep5Title = new System.Windows.Forms.Label();
            this.lblStep5Text = new System.Windows.Forms.Label();
            this.lblShortcuts = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Location = new System.Drawing.Point(0, 0);
            this.lblHeading.Size = new System.Drawing.Size(682, 58);
            this.lblHeading.Text = "Hızlı kullanım";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeading.UseMnemonic = false;
            this.lblHeading.BackColor = System.Drawing.Color.FromArgb(19, 39, 63);
            this.lblHeading.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblHeading.Name = "lblHeading";
            //
            // lblStep1
            //
            this.lblStep1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep1.ForeColor = System.Drawing.Color.White;
            this.lblStep1.Location = new System.Drawing.Point(22, 78);
            this.lblStep1.Size = new System.Drawing.Size(33, 33);
            this.lblStep1.Text = "1";
            this.lblStep1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStep1.UseMnemonic = false;
            this.lblStep1.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.lblStep1.Name = "lblStep1";
            //
            // lblStep1Title
            //
            this.lblStep1Title.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep1Title.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblStep1Title.Location = new System.Drawing.Point(70, 74);
            this.lblStep1Title.Size = new System.Drawing.Size(594, 25);
            this.lblStep1Title.Text = "Bağlantıları kontrol edin";
            this.lblStep1Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStep1Title.UseMnemonic = false;
            this.lblStep1Title.Name = "lblStep1Title";
            //
            // lblStep1Text
            //
            this.lblStep1Text.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep1Text.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblStep1Text.Location = new System.Drawing.Point(70, 100);
            this.lblStep1Text.Size = new System.Drawing.Size(586, 48);
            this.lblStep1Text.Text = "Açılışta MySQL ve Viz bağlantıları otomatik denenir. Üstte Viz hedefini ve altta MySQL durumunu kontrol edin. Komutlar gerçek test çıkışını etkiler.";
            this.lblStep1Text.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStep1Text.UseMnemonic = false;
            this.lblStep1Text.Name = "lblStep1Text";
            //
            // lblStep2
            //
            this.lblStep2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep2.ForeColor = System.Drawing.Color.White;
            this.lblStep2.Location = new System.Drawing.Point(22, 160);
            this.lblStep2.Size = new System.Drawing.Size(33, 33);
            this.lblStep2.Text = "2";
            this.lblStep2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStep2.UseMnemonic = false;
            this.lblStep2.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.lblStep2.Name = "lblStep2";
            //
            // lblStep2Title
            //
            this.lblStep2Title.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep2Title.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblStep2Title.Location = new System.Drawing.Point(70, 156);
            this.lblStep2Title.Size = new System.Drawing.Size(594, 25);
            this.lblStep2Title.Text = "Ana bandı yönetin";
            this.lblStep2Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStep2Title.UseMnemonic = false;
            this.lblStep2Title.Name = "lblStep2Title";
            //
            // lblStep2Text
            //
            this.lblStep2Text.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep2Text.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblStep2Text.Location = new System.Drawing.Point(70, 182);
            this.lblStep2Text.Size = new System.Drawing.Size(586, 48);
            this.lblStep2Text.Text = "ANA BANDI VER haberleri başlatır. Newscast dinle TCP 5000 bildirimlerini alır. Prova sitesi 127.0.0.1:5080 üzerinde çalışır. F12 dinlemeyi durdurur.";
            this.lblStep2Text.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStep2Text.UseMnemonic = false;
            this.lblStep2Text.Name = "lblStep2Text";
            //
            // lblStep3
            //
            this.lblStep3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep3.ForeColor = System.Drawing.Color.White;
            this.lblStep3.Location = new System.Drawing.Point(22, 242);
            this.lblStep3.Size = new System.Drawing.Size(33, 33);
            this.lblStep3.Text = "3";
            this.lblStep3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStep3.UseMnemonic = false;
            this.lblStep3.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.lblStep3.Name = "lblStep3";
            //
            // lblStep3Title
            //
            this.lblStep3Title.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep3Title.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblStep3Title.Location = new System.Drawing.Point(70, 238);
            this.lblStep3Title.Size = new System.Drawing.Size(594, 25);
            this.lblStep3Title.Text = "Son Dakika veya Birazdan mesajı yayınlayın";
            this.lblStep3Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStep3Title.UseMnemonic = false;
            this.lblStep3Title.Name = "lblStep3Title";
            //
            // lblStep3Text
            //
            this.lblStep3Text.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep3Text.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblStep3Text.Location = new System.Drawing.Point(70, 264);
            this.lblStep3Text.Size = new System.Drawing.Size(586, 48);
            this.lblStep3Text.Text = "“Listeye ekle” mesajı kaydeder. Yayın için mesajı seçip “SEÇİLENİ YAYINA VER”e basın. “Ekle ve yayına ver” iki işlemi birlikte yapar.";
            this.lblStep3Text.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStep3Text.UseMnemonic = false;
            this.lblStep3Text.Name = "lblStep3Text";
            //
            // lblStep4
            //
            this.lblStep4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep4.ForeColor = System.Drawing.Color.White;
            this.lblStep4.Location = new System.Drawing.Point(22, 324);
            this.lblStep4.Size = new System.Drawing.Size(33, 33);
            this.lblStep4.Text = "4";
            this.lblStep4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStep4.UseMnemonic = false;
            this.lblStep4.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.lblStep4.Name = "lblStep4";
            //
            // lblStep4Title
            //
            this.lblStep4Title.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep4Title.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.lblStep4Title.Location = new System.Drawing.Point(70, 320);
            this.lblStep4Title.Size = new System.Drawing.Size(594, 25);
            this.lblStep4Title.Text = "Yayını takip edin";
            this.lblStep4Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStep4Title.UseMnemonic = false;
            this.lblStep4Title.Name = "lblStep4Title";
            //
            // lblStep4Text
            //
            this.lblStep4Text.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep4Text.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblStep4Text.Location = new System.Drawing.Point(70, 346);
            this.lblStep4Text.Size = new System.Drawing.Size(586, 48);
            this.lblStep4Text.Text = "Üst çubuktaki katmanları ve test çıkışını kontrol edin. İlgili AL düğmesiyle yayını bitirin. Ana bant, SD Tek ve Birazdan aynı katmanı kullanır.";
            this.lblStep4Text.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStep4Text.UseMnemonic = false;
            this.lblStep4Text.Name = "lblStep4Text";
            //
            // lblStep5
            //
            this.lblStep5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep5.ForeColor = System.Drawing.Color.White;
            this.lblStep5.Location = new System.Drawing.Point(22, 406);
            this.lblStep5.Size = new System.Drawing.Size(33, 33);
            this.lblStep5.Text = "5";
            this.lblStep5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStep5.UseMnemonic = false;
            this.lblStep5.BackColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.lblStep5.Name = "lblStep5";
            //
            // lblStep5Title
            //
            this.lblStep5Title.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep5Title.ForeColor = System.Drawing.Color.FromArgb(184, 46, 64);
            this.lblStep5Title.Location = new System.Drawing.Point(70, 402);
            this.lblStep5Title.Size = new System.Drawing.Size(594, 25);
            this.lblStep5Title.Text = "F12   •   Tümünü al";
            this.lblStep5Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStep5Title.UseMnemonic = false;
            this.lblStep5Title.Name = "lblStep5Title";
            //
            // lblStep5Text
            //
            this.lblStep5Text.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStep5Text.ForeColor = System.Drawing.Color.FromArgb(82, 102, 125);
            this.lblStep5Text.Location = new System.Drawing.Point(70, 428);
            this.lblStep5Text.Size = new System.Drawing.Size(586, 48);
            this.lblStep5Text.Text = "Standart grafikleri alır ve bu oturumda VER yapılan özel butonların tanımlı AL adımlarını çalıştırır. Köşe logosu, yas modu ve reklam geçişi ayrı yönetilir.";
            this.lblStep5Text.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStep5Text.UseMnemonic = false;
            this.lblStep5Text.Name = "lblStep5Text";
            //
            // lblShortcuts
            //
            this.lblShortcuts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblShortcuts.ForeColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.lblShortcuts.Location = new System.Drawing.Point(22, 490);
            this.lblShortcuts.Size = new System.Drawing.Size(520, 36);
            this.lblShortcuts.Text = "Alt + 1 … 7    Bölüme git     /     Alt + 8    Yönetim     /     Esc    Kapat";
            this.lblShortcuts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShortcuts.UseMnemonic = false;
            this.lblShortcuts.Name = "lblShortcuts";
            //
            // btnClose
            //
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(33, 95, 175);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(551, 490);
            this.btnClose.Size = new System.Drawing.Size(107, 36);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Name = "btnClose";
            //
            // GuideForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(682, 546);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.FromArgb(23, 43, 67);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ana Kumanda   |   Hızlı kullanım";
            this.CancelButton = this.btnClose;
            this.AcceptButton = this.btnClose;
            this.Name = "GuideForm";
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblStep1);
            this.Controls.Add(this.lblStep1Title);
            this.Controls.Add(this.lblStep1Text);
            this.Controls.Add(this.lblStep2);
            this.Controls.Add(this.lblStep2Title);
            this.Controls.Add(this.lblStep2Text);
            this.Controls.Add(this.lblStep3);
            this.Controls.Add(this.lblStep3Title);
            this.Controls.Add(this.lblStep3Text);
            this.Controls.Add(this.lblStep4);
            this.Controls.Add(this.lblStep4Title);
            this.Controls.Add(this.lblStep4Text);
            this.Controls.Add(this.lblStep5);
            this.Controls.Add(this.lblStep5Title);
            this.Controls.Add(this.lblStep5Text);
            this.Controls.Add(this.lblShortcuts);
            this.Controls.Add(this.btnClose);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblStep1;
        private System.Windows.Forms.Label lblStep1Title;
        private System.Windows.Forms.Label lblStep1Text;
        private System.Windows.Forms.Label lblStep2;
        private System.Windows.Forms.Label lblStep2Title;
        private System.Windows.Forms.Label lblStep2Text;
        private System.Windows.Forms.Label lblStep3;
        private System.Windows.Forms.Label lblStep3Title;
        private System.Windows.Forms.Label lblStep3Text;
        private System.Windows.Forms.Label lblStep4;
        private System.Windows.Forms.Label lblStep4Title;
        private System.Windows.Forms.Label lblStep4Text;
        private System.Windows.Forms.Label lblStep5;
        private System.Windows.Forms.Label lblStep5Title;
        private System.Windows.Forms.Label lblStep5Text;
        private System.Windows.Forms.Label lblShortcuts;
        private System.Windows.Forms.Button btnClose;
    }
}
