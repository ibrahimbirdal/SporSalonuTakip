namespace SporSalonuTakip.Ekranlar
{
    partial class UyeDetayEkrani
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            uyeKimlikBilgisiYazisi = new Label();
            gorevOzetSayiYazisi = new Label();
            tamamlananGorevlerListesi = new ListBox();
            bekleyenGorevlerListesi = new ListBox();
            kapatButonu = new Button();
            SuspendLayout();
            // 
            // uyeKimlikBilgisiYazisi
            // 
            uyeKimlikBilgisiYazisi.AutoSize = true;
            uyeKimlikBilgisiYazisi.Location = new Point(76, 30);
            uyeKimlikBilgisiYazisi.Name = "uyeKimlikBilgisiYazisi";
            uyeKimlikBilgisiYazisi.Size = new Size(89, 20);
            uyeKimlikBilgisiYazisi.TabIndex = 0;
            uyeKimlikBilgisiYazisi.Text = "Üye Bilgileri";
            // 
            // gorevOzetSayiYazisi
            // 
            gorevOzetSayiYazisi.AutoSize = true;
            gorevOzetSayiYazisi.Location = new Point(76, 81);
            gorevOzetSayiYazisi.Name = "gorevOzetSayiYazisi";
            gorevOzetSayiYazisi.Size = new Size(87, 20);
            gorevOzetSayiYazisi.TabIndex = 1;
            gorevOzetSayiYazisi.Text = "Görev Özeti";
            // 
            // tamamlananGorevlerListesi
            // 
            tamamlananGorevlerListesi.FormattingEnabled = true;
            tamamlananGorevlerListesi.Location = new Point(24, 208);
            tamamlananGorevlerListesi.Name = "tamamlananGorevlerListesi";
            tamamlananGorevlerListesi.Size = new Size(321, 204);
            tamamlananGorevlerListesi.TabIndex = 2;
            // 
            // bekleyenGorevlerListesi
            // 
            bekleyenGorevlerListesi.FormattingEnabled = true;
            bekleyenGorevlerListesi.Location = new Point(428, 208);
            bekleyenGorevlerListesi.Name = "bekleyenGorevlerListesi";
            bekleyenGorevlerListesi.Size = new Size(345, 204);
            bekleyenGorevlerListesi.TabIndex = 3;
            // 
            // kapatButonu
            // 
            kapatButonu.Location = new Point(694, 26);
            kapatButonu.Name = "kapatButonu";
            kapatButonu.Size = new Size(94, 29);
            kapatButonu.TabIndex = 4;
            kapatButonu.Text = "Kapat";
            kapatButonu.UseVisualStyleBackColor = true;
            kapatButonu.Click += kapatButonu_Click;
            // 
            // UyeDetayEkrani
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(kapatButonu);
            Controls.Add(bekleyenGorevlerListesi);
            Controls.Add(tamamlananGorevlerListesi);
            Controls.Add(gorevOzetSayiYazisi);
            Controls.Add(uyeKimlikBilgisiYazisi);
            Name = "UyeDetayEkrani";
            Text = "UyeDetayEkrani";
            Load += UyeDetayEkrani_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label uyeKimlikBilgisiYazisi;
        private Label gorevOzetSayiYazisi;
        private ListBox tamamlananGorevlerListesi;
        private ListBox bekleyenGorevlerListesi;
        private Button kapatButonu;
    }
}