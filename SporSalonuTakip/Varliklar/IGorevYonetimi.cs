namespace SporSalonuTakip.Varliklar 
{
    
    public interface IGorevYonetimi
    {
       
        void GorevEkle(Gorev yeniGorev);

        
        void GorevTamamla(int gorevSiraNo);
    }
}