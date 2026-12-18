using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SporSalonuTakip.Varliklar;

namespace SporSalonuTakip.Veri
{
    public static class SistemVeritabani
    {
        private static readonly string DosyaYolu = "spor_salonu_verileri.json";

        public static List<Kullanici> Kullanicilar = new List<Kullanici>();

        public static Kullanici AktifKullanici;

        private static int _sonNumara = 2;

        public static void BaslangicVerileriniYukle()
        {
            if (Kullanicilar.Count > 0) return;

            Antrenor varsayilanAntrenor = new Antrenor
            {
                Numara = 1,
                Ad = "Burak",
                Soyad = "Kaya",
                KullaniciAdi = "admin",
                Sifre = "123",
                UzmanlikAlani = "Vücut Geliştirme & Kondisyon"
            };
            Kullanicilar.Add(varsayilanAntrenor);

            if (File.Exists(DosyaYolu))
            {
                string jsonMetni = File.ReadAllText(DosyaYolu);
                List<Uye> kayitliUyeler = JsonSerializer.Deserialize<List<Uye>>(jsonMetni);

                if (kayitliUyeler != null && kayitliUyeler.Count > 0)
                {
                    Kullanicilar.AddRange(kayitliUyeler);
                    _sonNumara = Kullanicilar.Max(kisi => kisi.Numara);
                }
            }
            else
            {
                Uye ornekUye = new Uye
                {
                    Numara = 2,
                    Ad = "Ahmet",
                    Soyad = "Yılmaz",
                    KullaniciAdi = "ahmet",
                    Sifre = "123",
                    UyelikBaslangic = DateTime.Now.AddDays(-6),
                    UyelikBitis = DateTime.Now.AddDays(24),
                    BoyCm = 178,
                    KiloKg = 76.5,
                    OdenenUcret = 1500
                };

                ornekUye.GorevEkle(new Gorev("3 Litre su iç", 5));
                ornekUye.GorevEkle(new Gorev("45 dakika kardiyo antrenmanı yap", 7));

                Kullanicilar.Add(ornekUye);
                VerileriKaydet();
            }
        }

        public static void VerileriKaydet()
        {
            List<Uye> sadeceUyeler = UyeleriGetir();
            JsonSerializerOptions ayarlar = new JsonSerializerOptions { WriteIndented = true };
            string jsonMetni = JsonSerializer.Serialize(sadeceUyeler, ayarlar);
            File.WriteAllText(DosyaYolu, jsonMetni);
        }

        public static Kullanici GirisYap(string kullaniciAdi, string sifre, string secilenRol)
        {
            Kullanici bulunanKullanici = Kullanicilar.FirstOrDefault(kisi =>
                kisi.KullaniciAdi == kullaniciAdi &&
                kisi.Sifre == sifre &&
                kisi.Rol == secilenRol);

            AktifKullanici = bulunanKullanici;
            return bulunanKullanici;
        }

        public static List<Uye> UyeleriGetir()
        {
            return Kullanicilar.OfType<Uye>().ToList();
        }

        public static void UyeEkle(Uye yeniUye)
        {
            _sonNumara++;
            yeniUye.Numara = _sonNumara;
            Kullanicilar.Add(yeniUye);
            VerileriKaydet();
        }

        public static void UyeSil(Uye silinecekUye)
        {
            if (silinecekUye != null)
            {
                Kullanicilar.Remove(silinecekUye);
                VerileriKaydet();
            }
        }
    }
}