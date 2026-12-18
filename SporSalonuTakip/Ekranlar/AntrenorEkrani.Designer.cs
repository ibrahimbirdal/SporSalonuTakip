namespace SporSalonuTakip.Ekranlar
{
    partial class AntrenorEkrani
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
            cikisYapButonu = new Button();
            tabPage3 = new TabPage();
            groupBox2 = new GroupBox();
            groupBox4 = new GroupBox();
            yillikPaketSecenegi = new RadioButton();
            ucAylikPaketSecenegi = new RadioButton();
            aylikPaketSecenegi = new RadioButton();
            label10 = new Label();
            label9 = new Label();
            kiloKutusu = new TextBox();
            boyKutusu = new TextBox();
            label1 = new Label();
            adKutusu = new TextBox();
            soyadKutusu = new TextBox();
            label4 = new Label();
            yeniKullaniciAdiKutusu = new TextBox();
            label3 = new Label();
            yeniSifreKutusu = new TextBox();
            label2 = new Label();
            yeniUyeEkleButonu = new Button();
            tabPage1 = new TabPage();
            groupBox1 = new GroupBox();
            label6 = new Label();
            label8 = new Label();
            eklenecekGunKutusu = new TextBox();
            label7 = new Label();
            gorevAciklamaKutusu = new TextBox();
            sureUzatButonu = new Button();
            gorevAtaButonu = new Button();
            gorevSuresiGunKutusu = new TextBox();
            groupBox3 = new GroupBox();
            uyeSilButonu = new Button();
            uyelerTablosu = new DataGridView();
            uyeDetayGorButonu = new Button();
            tabControl1 = new TabControl();
            tabPage3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)uyelerTablosu).BeginInit();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // cikisYapButonu
            // 
            cikisYapButonu.Location = new Point(1099, 432);
            cikisYapButonu.Name = "cikisYapButonu";
            cikisYapButonu.Size = new Size(144, 58);
            cikisYapButonu.TabIndex = 11;
            cikisYapButonu.Text = "Çıkış Yap";
            cikisYapButonu.UseVisualStyleBackColor = true;
            cikisYapButonu.Click += cikisYapButonu_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBox2);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1082, 470);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Yeni Üye Kaydı";
            tabPage3.UseVisualStyleBackColor = true;
            tabPage3.Click += tabPage3_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(groupBox4);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(kiloKutusu);
            groupBox2.Controls.Add(boyKutusu);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(adKutusu);
            groupBox2.Controls.Add(soyadKutusu);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(yeniKullaniciAdiKutusu);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(yeniSifreKutusu);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(yeniUyeEkleButonu);
            groupBox2.Location = new Point(28, 24);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(485, 440);
            groupBox2.TabIndex = 23;
            groupBox2.TabStop = false;
            groupBox2.Text = "Yeni Üye Kaydet";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(yillikPaketSecenegi);
            groupBox4.Controls.Add(ucAylikPaketSecenegi);
            groupBox4.Controls.Add(aylikPaketSecenegi);
            groupBox4.Location = new Point(39, 315);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(322, 125);
            groupBox4.TabIndex = 24;
            groupBox4.TabStop = false;
            groupBox4.Text = "Üyelik Paketi Seçimi";
            // 
            // yillikPaketSecenegi
            // 
            yillikPaketSecenegi.AutoSize = true;
            yillikPaketSecenegi.Location = new Point(8, 95);
            yillikPaketSecenegi.Name = "yillikPaketSecenegi";
            yillikPaketSecenegi.Size = new Size(307, 24);
            yillikPaketSecenegi.TabIndex = 2;
            yillikPaketSecenegi.Text = "Yıllık Premium Paket (365 Gün - 60.000 TL)";
            yillikPaketSecenegi.UseVisualStyleBackColor = true;
            // 
            // ucAylikPaketSecenegi
            // 
            ucAylikPaketSecenegi.AutoSize = true;
            ucAylikPaketSecenegi.Location = new Point(5, 59);
            ucAylikPaketSecenegi.Name = "ucAylikPaketSecenegi";
            ucAylikPaketSecenegi.Size = new Size(249, 24);
            ucAylikPaketSecenegi.TabIndex = 1;
            ucAylikPaketSecenegi.Text = "3 Aylık Paket (90 Gün - 15.000 TL)";
            ucAylikPaketSecenegi.UseVisualStyleBackColor = true;
            // 
            // aylikPaketSecenegi
            // 
            aylikPaketSecenegi.AutoSize = true;
            aylikPaketSecenegi.Checked = true;
            aylikPaketSecenegi.Location = new Point(8, 29);
            aylikPaketSecenegi.Name = "aylikPaketSecenegi";
            aylikPaketSecenegi.Size = new Size(229, 24);
            aylikPaketSecenegi.TabIndex = 0;
            aylikPaketSecenegi.TabStop = true;
            aylikPaketSecenegi.Text = "Aylık Paket (30 Gün - 6.000 TL)";
            aylikPaketSecenegi.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(44, 280);
            label10.Name = "label10";
            label10.Size = new Size(65, 20);
            label10.TabIndex = 23;
            label10.Text = "Kilo (kg)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(44, 233);
            label9.Name = "label9";
            label9.Size = new Size(68, 20);
            label9.TabIndex = 22;
            label9.Text = "Boy (cm)";
            // 
            // kiloKutusu
            // 
            kiloKutusu.Location = new Point(142, 282);
            kiloKutusu.Name = "kiloKutusu";
            kiloKutusu.Size = new Size(125, 27);
            kiloKutusu.TabIndex = 20;
            // 
            // boyKutusu
            // 
            boyKutusu.Location = new Point(142, 233);
            boyKutusu.Name = "boyKutusu";
            boyKutusu.Size = new Size(125, 27);
            boyKutusu.TabIndex = 19;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 23);
            label1.Name = "label1";
            label1.Size = new Size(26, 20);
            label1.TabIndex = 14;
            label1.Text = "ad";
            // 
            // adKutusu
            // 
            adKutusu.Location = new Point(142, 20);
            adKutusu.Name = "adKutusu";
            adKutusu.Size = new Size(125, 27);
            adKutusu.TabIndex = 1;
            // 
            // soyadKutusu
            // 
            soyadKutusu.Location = new Point(142, 67);
            soyadKutusu.Name = "soyadKutusu";
            soyadKutusu.Size = new Size(125, 27);
            soyadKutusu.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 191);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 17;
            label4.Text = "şifre";
            // 
            // yeniKullaniciAdiKutusu
            // 
            yeniKullaniciAdiKutusu.Location = new Point(142, 126);
            yeniKullaniciAdiKutusu.Name = "yeniKullaniciAdiKutusu";
            yeniKullaniciAdiKutusu.Size = new Size(125, 27);
            yeniKullaniciAdiKutusu.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 133);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 16;
            label3.Text = "kullanıcı adı";
            // 
            // yeniSifreKutusu
            // 
            yeniSifreKutusu.Location = new Point(142, 184);
            yeniSifreKutusu.Name = "yeniSifreKutusu";
            yeniSifreKutusu.Size = new Size(125, 27);
            yeniSifreKutusu.TabIndex = 4;
            yeniSifreKutusu.TextChanged += yeniSifreKutusu_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 74);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 15;
            label2.Text = "soyad";
            // 
            // yeniUyeEkleButonu
            // 
            yeniUyeEkleButonu.Location = new Point(289, 280);
            yeniUyeEkleButonu.Name = "yeniUyeEkleButonu";
            yeniUyeEkleButonu.Size = new Size(115, 29);
            yeniUyeEkleButonu.TabIndex = 8;
            yeniUyeEkleButonu.Text = "Yeni Üye Ekle";
            yeniUyeEkleButonu.UseVisualStyleBackColor = true;
            yeniUyeEkleButonu.Click += yeniUyeEkleButonu_Click;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(groupBox3);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1082, 470);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Üye Listesi ve Detay";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(eklenecekGunKutusu);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(gorevAciklamaKutusu);
            groupBox1.Controls.Add(sureUzatButonu);
            groupBox1.Controls.Add(gorevAtaButonu);
            groupBox1.Controls.Add(gorevSuresiGunKutusu);
            groupBox1.Location = new Point(679, 54);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(376, 195);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seçili Üye İşlemleri";
            groupBox1.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 23);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 19;
            label6.Text = "eklenecek gün";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 111);
            label8.Name = "label8";
            label8.Size = new Size(75, 20);
            label8.TabIndex = 21;
            label8.Text = "süre (gün)";
            // 
            // eklenecekGunKutusu
            // 
            eklenecekGunKutusu.Location = new Point(115, 23);
            eklenecekGunKutusu.Name = "eklenecekGunKutusu";
            eklenecekGunKutusu.Size = new Size(125, 27);
            eklenecekGunKutusu.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 65);
            label7.Name = "label7";
            label7.Size = new Size(51, 20);
            label7.TabIndex = 20;
            label7.Text = "görev ";
            // 
            // gorevAciklamaKutusu
            // 
            gorevAciklamaKutusu.Location = new Point(106, 65);
            gorevAciklamaKutusu.Name = "gorevAciklamaKutusu";
            gorevAciklamaKutusu.Size = new Size(125, 27);
            gorevAciklamaKutusu.TabIndex = 7;
            // 
            // sureUzatButonu
            // 
            sureUzatButonu.Location = new Point(246, 19);
            sureUzatButonu.Name = "sureUzatButonu";
            sureUzatButonu.Size = new Size(94, 29);
            sureUzatButonu.TabIndex = 9;
            sureUzatButonu.Text = "Süre Uzat";
            sureUzatButonu.UseVisualStyleBackColor = true;
            sureUzatButonu.Click += sureUzatButonu_Click;
            // 
            // gorevAtaButonu
            // 
            gorevAtaButonu.Location = new Point(246, 104);
            gorevAtaButonu.Name = "gorevAtaButonu";
            gorevAtaButonu.Size = new Size(94, 29);
            gorevAtaButonu.TabIndex = 10;
            gorevAtaButonu.Text = "Görev Ata";
            gorevAtaButonu.UseVisualStyleBackColor = true;
            gorevAtaButonu.Click += gorevAtaButonu_Click;
            // 
            // gorevSuresiGunKutusu
            // 
            gorevSuresiGunKutusu.Location = new Point(115, 104);
            gorevSuresiGunKutusu.Name = "gorevSuresiGunKutusu";
            gorevSuresiGunKutusu.Size = new Size(125, 27);
            gorevSuresiGunKutusu.TabIndex = 12;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(uyeSilButonu);
            groupBox3.Controls.Add(uyelerTablosu);
            groupBox3.Controls.Add(uyeDetayGorButonu);
            groupBox3.Location = new Point(13, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(660, 460);
            groupBox3.TabIndex = 24;
            groupBox3.TabStop = false;
            groupBox3.Text = "Üye Listesi";
            // 
            // uyeSilButonu
            // 
            uyeSilButonu.Location = new Point(404, 402);
            uyeSilButonu.Name = "uyeSilButonu";
            uyeSilButonu.Size = new Size(120, 52);
            uyeSilButonu.TabIndex = 14;
            uyeSilButonu.Text = "Seçili Üyeyi Sil";
            uyeSilButonu.UseVisualStyleBackColor = true;
            uyeSilButonu.Click += uyeSilButonu_Click;
            // 
            // uyelerTablosu
            // 
            uyelerTablosu.AllowUserToAddRows = false;
            uyelerTablosu.AllowUserToDeleteRows = false;
            uyelerTablosu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            uyelerTablosu.Location = new Point(5, 26);
            uyelerTablosu.Name = "uyelerTablosu";
            uyelerTablosu.ReadOnly = true;
            uyelerTablosu.RowHeadersWidth = 51;
            uyelerTablosu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            uyelerTablosu.Size = new Size(645, 370);
            uyelerTablosu.TabIndex = 0;
            uyelerTablosu.CellClick += uyelerTablosu_CellClick;
            // 
            // uyeDetayGorButonu
            // 
            uyeDetayGorButonu.Location = new Point(530, 402);
            uyeDetayGorButonu.Name = "uyeDetayGorButonu";
            uyeDetayGorButonu.Size = new Size(120, 52);
            uyeDetayGorButonu.TabIndex = 13;
            uyeDetayGorButonu.Text = "Seçili Üye Detayını Gör";
            uyeDetayGorButonu.UseVisualStyleBackColor = true;
            uyeDetayGorButonu.Click += uyeDetayGorButonu_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(3, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1090, 503);
            tabControl1.TabIndex = 25;
            // 
            // AntrenorEkrani
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1283, 518);
            Controls.Add(cikisYapButonu);
            Controls.Add(tabControl1);
            Name = "AntrenorEkrani";
            Text = "AntrenorEkrani";
            Load += AntrenorEkrani_Load;
            tabPage3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            tabPage1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)uyelerTablosu).EndInit();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button cikisYapButonu;
        private TabPage tabPage3;
        private GroupBox groupBox2;
        private GroupBox groupBox4;
        private RadioButton yillikPaketSecenegi;
        private RadioButton ucAylikPaketSecenegi;
        private RadioButton aylikPaketSecenegi;
        private Label label10;
        private Label label9;
        private TextBox kiloKutusu;
        private TextBox boyKutusu;
        private Label label1;
        private TextBox adKutusu;
        private TextBox soyadKutusu;
        private Label label4;
        private TextBox yeniKullaniciAdiKutusu;
        private Label label3;
        private TextBox yeniSifreKutusu;
        private Label label2;
        private Button yeniUyeEkleButonu;
        private TabPage tabPage1;
        private GroupBox groupBox1;
        private Label label6;
        private Label label8;
        private TextBox eklenecekGunKutusu;
        private Label label7;
        private TextBox gorevAciklamaKutusu;
        private Button sureUzatButonu;
        private Button gorevAtaButonu;
        private TextBox gorevSuresiGunKutusu;
        private GroupBox groupBox3;
        private Button uyeSilButonu;
        private DataGridView uyelerTablosu;
        private Button uyeDetayGorButonu;
        private TabControl tabControl1;
    }
}