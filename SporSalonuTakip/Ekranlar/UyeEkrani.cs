using System;
using System.Drawing; 
using System.Linq;   
using System.Windows.Forms;
using SporSalonuTakip.Veri;      
using SporSalonuTakip.Varliklar; 

namespace SporSalonuTakip.Ekranlar
{
    public partial class UyeEkrani : Form
    {
     
        private Uye _aktifUye;

        public UyeEkrani()
        {
            InitializeComponent();

            
            gorevlerListesi.DrawMode = DrawMode.OwnerDrawFixed;
            gorevlerListesi.ItemHeight = 26;
            gorevlerListesi.DrawItem += gorevlerListesi_DrawItem;
        }

        
        private void UyeEkrani_Load(object sender, EventArgs e)
        {
            _aktifUye = SistemVeritabani.AktifKullanici as Uye;

            if (_aktifUye != null)
            {
                this.Text = "Üye Paneli: " + _aktifUye.TamAdGetir();

                
                karsilamaYazisi.Location = new Point(28, 16);
                karsilamaYazisi.Text =
                    "• Ad Soyad: " + _aktifUye.TamAdGetir() + "\n" +
                    "• Boy: " + _aktifUye.BoyCm + " cm   |   Kilo: " + _aktifUye.KiloKg + " kg\n" +
                    "• VKİ Durumu: " + _aktifUye.VkiDurumuGetir();

                
                int kalanGun = _aktifUye.KalanGunHesapla();
                kalanSureYazisi.Location = new Point(28, karsilamaYazisi.Bottom + 10);
                kalanSureYazisi.Text = "• Kalan Üyelik Süreniz: " + kalanGun + " Gün";

                
                kalanGunCubugu.Location = new Point(28, kalanSureYazisi.Bottom + 6);
                kalanGunCubugu.Maximum = kalanGun > 30 ? kalanGun : 30;
                kalanGunCubugu.Value = kalanGun > 0 ? kalanGun : 0;

                
                GorevListesiniYenile();
            }
        }

        
        private void GorevListesiniYenile()
        {
            gorevlerListesi.Items.Clear();

            var siraliGorevler = _aktifUye.Gorevler
                .OrderByDescending(g => g.TamamlandiMi || DateTime.Now > g.SonTarih) 
                .ThenBy(g => g.SonTarih) 
                .ToList();

            int ilkAktifGorevIndex = -1;

            for (int i = 0; i < siraliGorevler.Count; i++)
            {
                Gorev tekGorev = siraliGorevler[i];
                gorevlerListesi.Items.Add(tekGorev);

                
                if (ilkAktifGorevIndex == -1 && !tekGorev.TamamlandiMi && DateTime.Now <= tekGorev.SonTarih)
                {
                    ilkAktifGorevIndex = i;
                }
            }

            
            if (ilkAktifGorevIndex > 0)
            {
                gorevlerListesi.TopIndex = ilkAktifGorevIndex;
            }
        }

        
        private void gorevlerListesi_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            if (gorevlerListesi.Items[e.Index] is Gorev gorev)
            {
                bool eskiVeyaTamamlandi = gorev.TamamlandiMi || DateTime.Now > gorev.SonTarih;

                Font satirFontu = eskiVeyaTamamlandi
                    ? new Font(e.Font, FontStyle.Bold | FontStyle.Strikeout)
                    : new Font(e.Font, FontStyle.Regular);

                Brush yaziRengi = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                    ? Brushes.White
                    : (eskiVeyaTamamlandi ? Brushes.DimGray : Brushes.Black);

                e.Graphics.DrawString(gorev.ToString(), satirFontu, yaziRengi, e.Bounds.X + 4, e.Bounds.Y + 4);
            }

            e.DrawFocusRectangle();
        }

        
        private void gorevTamamlaButonu_Click(object sender, EventArgs e)
        {
            if (gorevlerListesi.SelectedItem is not Gorev secilenGorev)
            {
                MessageBox.Show("Lütfen listeden tamamladığınız görevi seçin!");
                return;
            }

            if (secilenGorev.TamamlandiMi)
            {
                MessageBox.Show("Bu görev zaten tamamlanmış!");
                return;
            }

            
            int gercekSiraNo = _aktifUye.Gorevler.IndexOf(secilenGorev);
            if (gercekSiraNo != -1)
            {
                _aktifUye.GorevTamamla(gercekSiraNo);
                SistemVeritabani.VerileriKaydet(); 
                GorevListesiniYenile();

                MessageBox.Show("Tebrikler! Görev tamamlandı olarak işaretlendi ve üst kısma alındı.");
            }
        }

        // 'Çıkış Yap' butonuna tıklandığında 
        private void cikisYapButonu_Click(object sender, EventArgs e)
        {
            SistemVeritabani.AktifKullanici = null;
            Form1 girisPenceresi = new Form1();
            girisPenceresi.Show();
            this.Close();
        }

        private void kalanSureYazisi_Click(object sender, EventArgs e)
        {
        }

        private void gorevlerListesi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}