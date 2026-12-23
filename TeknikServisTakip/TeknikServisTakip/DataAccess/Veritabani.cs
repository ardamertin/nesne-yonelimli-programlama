using Microsoft.Data.Sqlite;

namespace TeknikServisTakip.DataAccess
{
    // Bağlantı bilgisi ve tablo oluşturma tek yerde durur
    public static class Veritabani
    {
        private static readonly string klasor = AppContext.BaseDirectory;
        private static readonly string baglantiCumlesi =
            "Data Source=" + Path.Combine(klasor, "teknikservis.db") + ";Foreign Keys=True";

        // Çağıran taraf bağlantıyı using ile kapatır
        public static SqliteConnection BaglantiAc()
        {
            SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        public static void TablolariOlustur()
        {
            string sql = File.ReadAllText(Path.Combine(klasor, "DataAccess", "veritabani.sql"));

            using (SqliteConnection baglanti = BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            {
                komut.ExecuteNonQuery();
            }
        }
    }
}
