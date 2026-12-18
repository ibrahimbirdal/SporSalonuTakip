namespace SporSalonuTakip.Varliklar 
{
   
    public abstract class Kullanici
    {
        
        private string _sifre;

       
        public int Numara { get; set; } 
        public string Ad { get; set; }
        public string Soyad { get; set; } 
        public string KullaniciAdi { get; set; } 
        public string Rol { get; set; } 

        
        public string Sifre
        {
            get { return _sifre; } 
            set
            {
                
                _sifre = value?.Trim();
            }
        }

        public virtual string TamAdGetir()
        {
            return Ad + " " + Soyad;  
        }

        
        public abstract string PanelBilgisiGetir();
    }
}