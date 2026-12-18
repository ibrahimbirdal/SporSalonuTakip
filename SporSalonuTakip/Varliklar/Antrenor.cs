namespace SporSalonuTakip.Varliklar
{
   
    public class Antrenor : Kullanici
    {
        
        public string UzmanlikAlani { get; set; } 

        
        public Antrenor()
        {
            Rol = "Antrenör";
        }

     
        public override string PanelBilgisiGetir()
        {
            return "Yönetici Paneli | Uzmanlık: " + UzmanlikAlani;
        }
    }
}