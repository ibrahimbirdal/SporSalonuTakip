using System;
using System.Windows.Forms;
using SporSalonuTakip.Veri;      
using SporSalonuTakip.Varliklar; 
using SporSalonuTakip.Ekranlar;  

namespace SporSalonuTakip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            // Hafızaya test antrenörü (admin / 123) ve test üyesini (ahmet / 123) yükler.
            SistemVeritabani.BaslangicVerileriniYukle();
        }

        // 'Giriş Yap' butonuna tıklandığında 
        private void girisYapButonu_Click(object sender, EventArgs e)
        {
            
            string secilenRol = antrenorSecenegi.Checked ? "Antrenör" : "Üye";

            
            Kullanici girisYapanKisi = SistemVeritabani.GirisYap(kullaniciAdiKutusu.Text, sifreKutusu.Text, secilenRol);

            
            if (girisYapanKisi == null)
            {
                MessageBox.Show("Kullanıcı adı, şifre veya seçilen rol hatalı!", "Giriş Başarısız");
                return;
            }

          
            MessageBox.Show("Hoş geldiniz " + girisYapanKisi.TamAdGetir() + "\n" + girisYapanKisi.PanelBilgisiGetir());

           
            if (girisYapanKisi is Antrenor)
            {
                AntrenorEkrani yoneticiPenceresi = new AntrenorEkrani();
                yoneticiPenceresi.Show();
                this.Hide();
            }
            else if (girisYapanKisi is Uye)
            {
                UyeEkrani uyePenceresi = new UyeEkrani();
                uyePenceresi.Show();
                this.Hide();
            }
        }
    }
}