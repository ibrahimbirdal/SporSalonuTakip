using System;
using System.Windows.Forms;
using SporSalonuTakip.Veri;      
using SporSalonuTakip.Varliklar; 

namespace SporSalonuTakip.Ekranlar
{
    public partial class AntrenorEkrani : Form
    {
        public AntrenorEkrani()
        {
            InitializeComponent();
        }

        // Pencere açıldığında çalışan başlangıç
        private void AntrenorEkrani_Load(object sender, EventArgs e)
        {
            if (SistemVeritabani.AktifKullanici != null)
            {
                this.Text = "Antrenör: " + SistemVeritabani.AktifKullanici.TamAdGetir();
            }

            TabloyuYenile();
        }

       
        private void TabloyuYenile()
        {
            uyelerTablosu.DataSource = null;
            uyelerTablosu.DataSource = SistemVeritabani.UyeleriGetir();

            // Tabloda gereksiz teknik sütunları gizleme
            if (uyelerTablosu.Columns["Sifre"] != null) uyelerTablosu.Columns["Sifre"].Visible = false;
            if (uyelerTablosu.Columns["Rol"] != null) uyelerTablosu.Columns["Rol"].Visible = false;
            if (uyelerTablosu.Columns["UyelikBaslangic"] != null) uyelerTablosu.Columns["UyelikBaslangic"].Visible = false;
            if (uyelerTablosu.Columns["UyelikBitis"] != null) uyelerTablosu.Columns["UyelikBitis"].Visible = false;
            if (uyelerTablosu.Columns["KullaniciAdi"] != null) uyelerTablosu.Columns["KullaniciAdi"].Visible = false;

            // SÜTUN SIRALAMASI VE TÜRKÇE BAŞLIKLAR:
            SutunAyarla("Ad", "Ad", 0);
            SutunAyarla("Soyad", "Soyad", 1);
            SutunAyarla("Numara", "Üye No", 2);
            SutunAyarla("YapilmayanGorevSayisi", "Yapılmayan Görev", 3);
            SutunAyarla("TamamlananGorevSayisi", "Tamamlanan Görev", 4);
            SutunAyarla("VucutKitleIndeksi", "VKİ", 5);
            SutunAyarla("KalanGun", "Kalan Gün", 6);
            SutunAyarla("SecilenPaket", "Paket", 7);
            SutunAyarla("OdenenUcret", "Ücret (TL)", 8);
            SutunAyarla("BoyCm", "Boy (cm)", 9);
            SutunAyarla("KiloKg", "Kilo (kg)", 10);

            //  Başlangıçta seçimi temizle ve sağdaki işlem kutusunu gizleme 
            uyelerTablosu.ClearSelection();
            uyelerTablosu.CurrentCell = null;
            groupBox1.Visible = false;
        }

        // Sütun sırasını ve başlığını ayarlayan yardımcı metot
        private void SutunAyarla(string sutunAdi, string gorunenBaslik, int siraNo)
        {
            if (uyelerTablosu.Columns[sutunAdi] != null)
            {
                uyelerTablosu.Columns[sutunAdi].HeaderText = gorunenBaslik;
                uyelerTablosu.Columns[sutunAdi].DisplayIndex = siraNo;
            }
        }

        // Tablodan o an seçili olan üyeyi nesne olarak yakalayan yardımcı metot
        private Uye SeciliUyeyiGetir()
        {
            if (uyelerTablosu.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce 'Üye Listesi ve Detay' sekmesinden bir üye seçin!");
                return null;
            }

            return uyelerTablosu.CurrentRow.DataBoundItem as Uye;
        }

        //  YENİ ÜYE EKLEME BUTONU
        private void yeniUyeEkleButonu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(adKutusu.Text) ||
                string.IsNullOrWhiteSpace(soyadKutusu.Text) ||
                string.IsNullOrWhiteSpace(yeniKullaniciAdiKutusu.Text) ||
                string.IsNullOrWhiteSpace(yeniSifreKutusu.Text))
            {
                MessageBox.Show("Lütfen ad, soyad, kullanıcı adı ve şifre alanlarını doldurun!");
                return;
            }

            int paketGunu = 30;
            decimal paketUcreti = 6000;
            string paketAdi = "Aylık Paket";

            if (ucAylikPaketSecenegi.Checked)
            {
                paketGunu = 90;
                paketUcreti = 15000;
                paketAdi = "3 Aylık Paket";
            }
            else if (yillikPaketSecenegi.Checked)
            {
                paketGunu = 365;
                paketUcreti = 60000;
                paketAdi = "Yıllık Premium Paket";
            }

            double.TryParse(boyKutusu.Text, out double boy);
            double.TryParse(kiloKutusu.Text, out double kilo);

            Uye yeniUye = new Uye
            {
                Ad = adKutusu.Text.Trim(),
                Soyad = soyadKutusu.Text.Trim(),
                KullaniciAdi = yeniKullaniciAdiKutusu.Text.Trim(),
                Sifre = yeniSifreKutusu.Text,
                UyelikBaslangic = DateTime.Now,
                UyelikBitis = DateTime.Now.AddDays(paketGunu),
                BoyCm = boy,
                KiloKg = kilo,
                OdenenUcret = paketUcreti,
                SecilenPaket = paketAdi
            };

            SistemVeritabani.UyeEkle(yeniUye);
            TabloyuYenile();

            adKutusu.Clear();
            soyadKutusu.Clear();
            yeniKullaniciAdiKutusu.Clear();
            yeniSifreKutusu.Clear();
            boyKutusu.Clear();
            kiloKutusu.Clear();
            aylikPaketSecenegi.Checked = true;

            MessageBox.Show(
                yeniUye.TamAdGetir() + " adlı üye '" + paketAdi + "' (" + paketUcreti.ToString("N0") + " TL) ile kaydedildi!",
                "Kayıt Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //  ÜYELİK SÜRESİ UZATMA BUTONU
        private void sureUzatButonu_Click(object sender, EventArgs e)
        {
            Uye seciliUye = SeciliUyeyiGetir();
            if (seciliUye == null) return;

            if (!int.TryParse(eklenecekGunKutusu.Text, out int eklenecekGun) || eklenecekGun <= 0)
            {
                MessageBox.Show("Lütfen eklenecek gün sayısını doğru girin!");
                return;
            }

            seciliUye.SureUzat(eklenecekGun);
            SistemVeritabani.VerileriKaydet();
            TabloyuYenile();
            eklenecekGunKutusu.Clear();

            MessageBox.Show(seciliUye.TamAdGetir() + " adlı üyenin süresi " + eklenecekGun + " gün uzatıldı!");
        }

        //  ÜYEYE TARİHLİ GÖREV ATAMA BUTONU
        private void gorevAtaButonu_Click(object sender, EventArgs e)
        {
            Uye seciliUye = SeciliUyeyiGetir();
            if (seciliUye == null) return;

            if (string.IsNullOrWhiteSpace(gorevAciklamaKutusu.Text))
            {
                MessageBox.Show("Lütfen atanacak görevi yazın!");
                return;
            }

            int gecerlilikGunu = 7;
            if (!string.IsNullOrWhiteSpace(gorevSuresiGunKutusu.Text))
            {
                if (!int.TryParse(gorevSuresiGunKutusu.Text, out gecerlilikGunu) || gecerlilikGunu <= 0)
                {
                    MessageBox.Show("Lütfen görev süresi için geçerli bir gün sayısı girin (Örn: 5)!");
                    return;
                }
            }

            Gorev yeniGorev = new Gorev(gorevAciklamaKutusu.Text.Trim(), gecerlilikGunu);
            seciliUye.GorevEkle(yeniGorev);
            SistemVeritabani.VerileriKaydet();
            TabloyuYenile();

            gorevAciklamaKutusu.Clear();
            gorevSuresiGunKutusu.Clear();
            MessageBox.Show(seciliUye.TamAdGetir() + " adlı üyeye " + gecerlilikGunu + " günlük görev atandı!");
        }

        //  SEÇİLİ ÜYENİN DETAY KARNESİNİ AÇMA BUTONU
        private void uyeDetayGorButonu_Click(object sender, EventArgs e)
        {
            Uye seciliUye = SeciliUyeyiGetir();
            if (seciliUye == null) return;

            UyeDetayEkrani detayPenceresi = new UyeDetayEkrani(seciliUye);
            detayPenceresi.ShowDialog();
        }

        //  SEÇİLİ ÜYEYİ SİLME BUTONU
        private void uyeSilButonu_Click(object sender, EventArgs e)
        {
            Uye seciliUye = SeciliUyeyiGetir();
            if (seciliUye == null) return;

            DialogResult onay = MessageBox.Show(
                seciliUye.TamAdGetir() + " adlı üyeyi kalıcı olarak silmek istediğinize emin misiniz?",
                "Üye Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                SistemVeritabani.UyeSil(seciliUye);
                TabloyuYenile();
                MessageBox.Show("Üye silindi.");
            }
        }

        // ÇIKIŞ YAPMA BUTONU
        private void cikisYapButonu_Click(object sender, EventArgs e)
        {
            SistemVeritabani.AktifKullanici = null;
            Form1 girisPenceresi = new Form1();
            girisPenceresi.Show();
            this.Close();
        }

        
        private void uyelerTablosu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && uyelerTablosu.Rows[e.RowIndex].DataBoundItem is Uye seciliUye)
            {
                groupBox1.Visible = true;
                groupBox1.Text = "Seçili Üye İşlemleri (" + seciliUye.TamAdGetir() + ")";
            }
        }

       
        private void uyelerTablosu_SelectionChanged(object sender, EventArgs e) { }
        private void yeniSifreKutusu_TextChanged(object sender, EventArgs e) { }
        private void tabPage3_Click(object sender, EventArgs e) { }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}