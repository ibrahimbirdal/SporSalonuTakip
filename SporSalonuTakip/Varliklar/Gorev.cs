using System; 

namespace SporSalonuTakip.Varliklar 
{
   
    public class Gorev
    {
        public string Aciklama { get; set; } 
        public bool TamamlandiMi { get; set; } 
        public DateTime SonTarih { get; set; } 

        
        public Gorev(string aciklama) : this(aciklama, 7)
        {
        }

       
        public Gorev(string aciklama, int gecerlilikGunu)
        {
            Aciklama = aciklama;
            TamamlandiMi = false;
            SonTarih = DateTime.Now.AddDays(gecerlilikGunu);
        }

       
        public Gorev()
        {
        }

        
        public string DurumGetir()
        {
            if (TamamlandiMi) return "Tamamlandı";
            if (DateTime.Now > SonTarih) return "Süresi Geçti";
            return "Devam Ediyor";
        }

        
        public override string ToString()
        {
            if (TamamlandiMi)
            {
                return "✓ [TAMAMLANDI] " + Aciklama + " (Bitiş: " + SonTarih.ToShortDateString() + ")";
            }

            double kalanGun = (SonTarih - DateTime.Now).TotalDays;

            if (kalanGun < 0)
            {
                int gecenGun = (int)Math.Ceiling(Math.Abs(kalanGun));
                return "[SÜRESİ GEÇTİ - " + gecenGun + " Gün Önce] " + Aciklama + " (Son: " + SonTarih.ToShortDateString() + ")";
            }
            else if (kalanGun <= 2)
            {
                return "[ACİL - " + Math.Ceiling(kalanGun) + " Gün Kaldı] " + Aciklama + " (Son: " + SonTarih.ToShortDateString() + ")";
            }
            else
            {
                return "[DEVAM EDİYOR - " + Math.Ceiling(kalanGun) + " Gün Kaldı] " + Aciklama + " (Son: " + SonTarih.ToShortDateString() + ")";
            }
        }
    }
}