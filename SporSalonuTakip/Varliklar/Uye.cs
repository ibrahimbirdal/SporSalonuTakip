using System;
using System.Collections.Generic;
using System.Linq;

namespace SporSalonuTakip.Varliklar
{
    public class Uye : Kullanici, IGorevYonetimi
    {
        public DateTime UyelikBaslangic { get; set; }
        public DateTime UyelikBitis { get; set; }
        public List<Gorev> Gorevler { get; set; }

        public double BoyCm { get; set; }
        public double KiloKg { get; set; }
        public decimal OdenenUcret { get; set; }
        public string SecilenPaket { get; set; }

        public int KalanGun
        {
            get { return KalanGunHesapla(); }
        }

        public int TamamlananGorevSayisi
        {
            get { return Gorevler.Count(gorev => gorev.TamamlandiMi); }
        }

        public int YapilmayanGorevSayisi
        {
            get { return Gorevler.Count(gorev => !gorev.TamamlandiMi); }
        }

        public double VucutKitleIndeksi
        {
            get
            {
                if (BoyCm <= 0 || KiloKg <= 0) return 0;
                double boyMetre = BoyCm / 100.0;
                return Math.Round(KiloKg / (boyMetre * boyMetre), 1);
            }
        }

        public Uye()
        {
            Gorevler = new List<Gorev>();
            Rol = "Üye";
        }

        public string VkiDurumuGetir()
        {
            double vki = VucutKitleIndeksi;
            if (vki == 0) return "Belirtilmedi";
            if (vki < 18.5) return "Zayıf (" + vki + ")";
            if (vki < 25) return "Normal (" + vki + ")";
            if (vki < 30) return "Fazla Kilolu (" + vki + ")";
            return "Obez (" + vki + ")";
        }

        public int KalanGunHesapla()
        {
            TimeSpan fark = UyelikBitis - DateTime.Now;

            return fark.TotalDays > 0 ? (int)Math.Ceiling(fark.TotalDays) : 0;
        }

        public void SureUzat(int eklenecekGun)
        {
            if (UyelikBitis < DateTime.Now)
            {
                UyelikBitis = DateTime.Now.AddDays(eklenecekGun);
            }
            else
            {
                UyelikBitis = UyelikBitis.AddDays(eklenecekGun);
            }
        }

        public override string PanelBilgisiGetir()
        {
            return "Üye Paneli | Kalan Süreniz: " + KalanGunHesapla() + " Gün";
        }

        public void GorevEkle(Gorev yeniGorev)
        {
            Gorevler.Add(yeniGorev);
        }

        public void GorevTamamla(int gorevSiraNo)
        {
            if (gorevSiraNo >= 0 && gorevSiraNo < Gorevler.Count)
            {
                Gorevler[gorevSiraNo].TamamlandiMi = true;
            }
        }
    }
}