using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class MusteriDeposu
    {
        public void Ekle(Musteri musteri)
        {
            string sql = @"INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres)
                           VALUES (@adSoyad, @telefon, @eposta, @adres);
                           SELECT last_insert_rowid();";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                komut.Parameters.AddWithValue("@telefon", musteri.Telefon);
                komut.Parameters.AddWithValue("@eposta", musteri.Eposta);
                komut.Parameters.AddWithValue("@adres", musteri.Adres);
                musteri.Id = Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public List<Musteri> Listele()
        {
            List<Musteri> musteriler = new List<Musteri>();
            string sql = "SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY Id";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            using (SqliteDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    musteriler.Add(new Musteri(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1),
                        okuyucu.GetString(2),
                        okuyucu["Eposta"].ToString(),
                        okuyucu["Adres"].ToString()));
                }
            }
            return musteriler;
        }
    }
}
