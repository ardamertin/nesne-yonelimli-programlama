using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class IsEmriDeposu
    {
        private readonly CihazDeposu cihazDeposu = new CihazDeposu();

        // Cihaz yeniyse önce cihaz, sonra iş emri eklenir.
        // Transaction sayesinde biri hata verirse diğeri de kaydedilmez.
        public void Ekle(IsEmri isEmri)
        {
            string sql = @"INSERT INTO IsEmirleri
                               (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem)
                           VALUES
                               (@cihazId, @personelId, @ariza, @durum, @tarih, @ucret, @yapilanIslem);
                           SELECT last_insert_rowid();";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteTransaction islem = baglanti.BeginTransaction())
            {
                if (isEmri.Cihaz.Id == 0)
                    cihazDeposu.Ekle(isEmri.Cihaz, isEmri.Musteri.Id, baglanti, islem);

                using (SqliteCommand komut = new SqliteCommand(sql, baglanti, islem))
                {
                    komut.Parameters.AddWithValue("@cihazId", isEmri.Cihaz.Id);
                    komut.Parameters.AddWithValue("@personelId", isEmri.Personel.Id);
                    komut.Parameters.AddWithValue("@ariza", isEmri.ArizaAciklamasi);
                    komut.Parameters.AddWithValue("@durum", isEmri.Durum.ToString());
                    komut.Parameters.AddWithValue("@tarih", isEmri.TeslimTarihi.ToString("yyyy-MM-dd"));
                    komut.Parameters.AddWithValue("@ucret", isEmri.Ucret);
                    komut.Parameters.AddWithValue("@yapilanIslem", isEmri.YapilanIslem);
                    isEmri.Id = Convert.ToInt32(komut.ExecuteScalar());
                }
                islem.Commit();
            }
        }

        public void DurumKaydet(IsEmri isEmri)
        {
            string sql = "UPDATE IsEmirleri SET Durum = @durum, YapilanIslem = @yapilanIslem WHERE Id = @id";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@durum", isEmri.Durum.ToString());
                komut.Parameters.AddWithValue("@yapilanIslem", isEmri.YapilanIslem);
                komut.Parameters.AddWithValue("@id", isEmri.Id);
                komut.ExecuteNonQuery();
            }
        }

        public List<IsEmri> Listele()
        {
            List<IsEmri> isEmirleri = new List<IsEmri>();
            string sql = @"SELECT i.Id, i.ArizaAciklamasi, i.Durum, i.TeslimTarihi, i.TahminiUcret, i.YapilanIslem,
                                  m.Id, m.AdSoyad, m.Telefon, m.Eposta, m.Adres,
                                  c.Id, c.CihazTuru, c.Marka, c.Model, c.SeriNo, c.EkBilgi,
                                  p.Id, p.AdSoyad, p.Telefon, p.PersonelNo, p.Uzmanlik
                           FROM IsEmirleri i
                           INNER JOIN Cihazlar c ON c.Id = i.CihazId
                           INNER JOIN Musteriler m ON m.Id = c.MusteriId
                           INNER JOIN Personeller p ON p.Id = i.PersonelId
                           ORDER BY i.Id DESC";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            using (SqliteDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                    isEmirleri.Add(SatirdanOlustur(okuyucu));
            }
            return isEmirleri;
        }

        private IsEmri SatirdanOlustur(SqliteDataReader okuyucu)
        {
            Musteri musteri = new Musteri(okuyucu.GetInt32(6), okuyucu.GetString(7),
                okuyucu.GetString(8), okuyucu.GetValue(9).ToString(), okuyucu.GetValue(10).ToString());

            Cihaz cihaz = CihazDeposu.CihazOlustur(okuyucu.GetInt32(11), okuyucu.GetString(12),
                okuyucu.GetString(13), okuyucu.GetString(14), okuyucu.GetString(15), okuyucu.GetString(16));

            Personel personel = new Personel(okuyucu.GetInt32(17), okuyucu.GetString(18),
                okuyucu.GetString(19), okuyucu.GetString(20), okuyucu.GetValue(21).ToString());

            IsEmri isEmri = new IsEmri(musteri, cihaz, personel,
                okuyucu.GetString(1), okuyucu.GetDateTime(3), okuyucu.GetDecimal(4));
            isEmri.Id = okuyucu.GetInt32(0);

            IsEmriDurumu durum = Enum.Parse<IsEmriDurumu>(okuyucu.GetString(2));
            isEmri.DurumGuncelle(durum, okuyucu.GetValue(5).ToString());
            return isEmri;
        }
    }
}
