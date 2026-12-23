namespace TeknikServisTakip.Forms
{
    // Formlarda aynı MessageBox satırlarını tekrar yazmamak için
    public static class Mesaj
    {
        public static void Bilgi(string metin)
        {
            MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(string metin)
        {
            MessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Hata(string metin, Exception hata)
        {
            MessageBox.Show(metin + "\n\nAyrıntı: " + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
