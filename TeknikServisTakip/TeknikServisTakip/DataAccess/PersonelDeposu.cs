using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class PersonelDeposu
    {
        public void Ekle(Personel personel)
        {
            string sql = @"INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik)
                           VALUES (@adSoyad, @telefon, @personelNo, @uzmanlik);
                           SELECT last_insert_rowid();";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@adSoyad", personel.AdSoyad);
                komut.Parameters.AddWithValue("@telefon", personel.Telefon);
                komut.Parameters.AddWithValue("@personelNo", personel.PersonelNo);
                komut.Parameters.AddWithValue("@uzmanlik", personel.Uzmanlik);
                personel.Id = Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public List<Personel> Listele()
        {
            List<Personel> personeller = new List<Personel>();
            string sql = "SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller ORDER BY Id";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            using (SqliteDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    personeller.Add(new Personel(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1),
                        okuyucu.GetString(2),
                        okuyucu.GetString(3),
                        okuyucu["Uzmanlik"].ToString()));
                }
            }
            return personeller;
        }
    }
}
