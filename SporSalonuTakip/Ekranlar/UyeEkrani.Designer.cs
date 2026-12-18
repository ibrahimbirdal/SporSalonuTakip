namespace SporSalonuTakip.Ekranlar
{
    partial class UyeEkrani
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            karsilamaYazisi = new Label();
            kalanSureYazisi = new Label();
            kalanGunCubugu = new ProgressBar();
            gorevlerListesi = new ListBox();
            gorevTamamlaButonu = new Button();
            cikisYapButonu = new Button();
            SuspendLayout();
            // 
            // karsilamaYazisi
            // 
            karsilamaYazisi.AutoSize = true;
            karsilamaYazisi.Location = new Point(28, 9);
            karsilamaYazisi.Name = "karsilamaYazisi";
            karsilamaYazisi.Size = new Size(92, 20);
            karsilamaYazisi.TabIndex = 0;
            karsilamaYazisi.Text = "Hoş geldiniz";
            // 
            // kalanSureYazisi
            // 
            kalanSureYazisi.AutoSize = true;
            kalanSureYazisi.Location = new Point(28, 39);
            kalanSureYazisi.Name = "kalanSureYazisi";
            kalanSureYazisi.Size = new Size(124, 20);
            kalanSureYazisi.TabIndex = 1;
            kalanSureYazisi.Text = "Kalan Süre: 0 Gün";
            kalanSureYazisi.Click += kalanSureYazisi_Click;
            // 
            // kalanGunCubugu
            // 
            kalanGunCubugu.Location = new Point(28, 62);
            kalanGunCubugu.Name = "kalanGunCubugu";
            kalanGunCubugu.Size = new Size(429, 36);
            kalanGunCubugu.TabIndex = 2;
            // 
            // gorevlerListesi
            // 
            gorevlerListesi.FormattingEnabled = true;
            gorevlerListesi.Location = new Point(38, 143);
            gorevlerListesi.Name = "gorevlerListesi";
            gorevlerListesi.Size = new Size(627, 244);
            gorevlerListesi.TabIndex = 3;
            gorevlerListesi.SelectedIndexChanged += gorevlerListesi_SelectedIndexChanged;
            // 
            // gorevTamamlaButonu
            // 
            gorevTamamlaButonu.Location = new Point(38, 393);
            gorevTamamlaButonu.Name = "gorevTamamlaButonu";
            gorevTamamlaButonu.Size = new Size(189, 33);
            gorevTamamlaButonu.TabIndex = 4;
            gorevTamamlaButonu.Text = "Seçili Görevi Tamamla";
            gorevTamamlaButonu.UseVisualStyleBackColor = true;
            gorevTamamlaButonu.Click += gorevTamamlaButonu_Click;
            // 
            // cikisYapButonu
            // 
            cikisYapButonu.Location = new Point(612, 409);
            cikisYapButonu.Name = "cikisYapButonu";
            cikisYapButonu.Size = new Size(94, 29);
            cikisYapButonu.TabIndex = 5;
            cikisYapButonu.Text = "Çıkış Yap";
            cikisYapButonu.UseVisualStyleBackColor = true;
            cikisYapButonu.Click += cikisYapButonu_Click;
            // 
            // UyeEkrani
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cikisYapButonu);
            Controls.Add(gorevTamamlaButonu);
            Controls.Add(gorevlerListesi);
            Controls.Add(kalanGunCubugu);
            Controls.Add(kalanSureYazisi);
            Controls.Add(karsilamaYazisi);
            Name = "UyeEkrani";
            Text = "UyeEkrani";
            Load += UyeEkrani_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label karsilamaYazisi;
        private Label kalanSureYazisi;
        private ProgressBar kalanGunCubugu;
        private ListBox gorevlerListesi;
        private Button gorevTamamlaButonu;
        private Button cikisYapButonu;
    }
}