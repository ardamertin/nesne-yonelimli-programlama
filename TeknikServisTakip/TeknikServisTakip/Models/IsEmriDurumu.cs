namespace TeknikServisTakip.Models
{
    public enum IsEmriDurumu
    {
        Bekliyor,
        Inceleniyor,
        ParcaBekliyor,
        Tamamlandi
    }

    // Enum değerlerinin ekranda görünen Türkçe karşılıkları
    public static class DurumMetni
    {
        public static string Getir(IsEmriDurumu durum)
        {
            switch (durum)
            {
                case IsEmriDurumu.Bekliyor: return "Bekliyor";
                case IsEmriDurumu.Inceleniyor: return "İnceleniyor";
                case IsEmriDurumu.ParcaBekliyor: return "Parça Bekliyor";
                case IsEmriDurumu.Tamamlandi: return "Tamamlandı";
                default: return durum.ToString();
            }
        }
    }
}
