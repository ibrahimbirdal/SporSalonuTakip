using System;
using System.Drawing; 
using System.Linq;
using System.Windows.Forms;
using SporSalonuTakip.Varliklar; 

namespace SporSalonuTakip.Ekranlar
{
    public partial class UyeDetayEkrani : Form
    {
        private Uye _incelenenUye;

        public UyeDetayEkrani(Uye secilenUye)
        {
            InitializeComponent();
            _incelenenUye = secilenUye;
        }

        private void UyeDetayEkrani_Load(object sender, EventArgs e)
        {
            if (_incelenenUye == null) return;

            this.Text = "Üye Karnesi: " + _incelenenUye.TamAdGetir();

            // 1. Kişisel ve Fiziksel Bilgiler
            uyeKimlikBilgisiYazisi.Location = new Point(35, 20);
            uyeKimlikBilgisiYazisi.Text =
                "• Üye No: " + _incelenenUye.Numara + "\n" +
                "• Ad Soyad: " + _incelenenUye.TamAdGetir() + "\n" +
                "• Paket: " + (_incelenenUye.SecilenPaket ?? "Standart") + " (" + _incelenenUye.OdenenUcret.ToString("N0") + " TL)\n" +
                "• Fiziksel Ölçüler: " + _incelenenUye.BoyCm + " cm / " + _incelenenUye.KiloKg + " kg\n" +
                "• VKİ Durumu: " + _incelenenUye.VkiDurumuGetir() + "\n" +
                "• Kalan Üyelik Süresi: " + _incelenenUye.KalanGunHesapla() + " Gün";

            
            int tamamlananSayisi = _incelenenUye.TamamlananGorevSayisi;
            int suresiGecenSayisi = _incelenenUye.Gorevler.Count(gorev => !gorev.TamamlandiMi && DateTime.Now > gorev.SonTarih);
            int devamEdenSayisi = _incelenenUye.Gorevler.Count(gorev => !gorev.TamamlandiMi && DateTime.Now <= gorev.SonTarih);

            gorevOzetSayiYazisi.Location = new Point(35, uyeKimlikBilgisiYazisi.Bottom + 18);
            gorevOzetSayiYazisi.Text =
                "GÖREV ÖZETİ  |  Toplam: " + _incelenenUye.Gorevler.Count +
                "  •  Tamamlanan: " + tamamlananSayisi +
                "  •  Devam Eden: " + devamEdenSayisi +
                "  •  Süresi Geçen: " + suresiGecenSayisi;

           
            int listeUstKonum = gorevOzetSayiYazisi.Bottom + 15;
            tamamlananGorevlerListesi.Location = new Point(35, listeUstKonum);
            bekleyenGorevlerListesi.Location = new Point(420, listeUstKonum);

            tamamlananGorevlerListesi.Items.Clear();
            bekleyenGorevlerListesi.Items.Clear();

            foreach (Gorev tekGorev in _incelenenUye.Gorevler)
            {
                if (tekGorev.TamamlandiMi)
                    tamamlananGorevlerListesi.Items.Add(tekGorev);
                else
                    bekleyenGorevlerListesi.Items.Add(tekGorev);
            }
        }

        private void kapatButonu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}