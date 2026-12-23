using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class CihazDeposu
    {
        // İş emriyle aynı transaction içinde çalıştığı için bağlantıyı dışarıdan alır
        public void Ekle(Cihaz cihaz, int musteriId, SqliteConnection baglanti, SqliteTransaction islem)
        {
            if (SeriNoVarMi(cihaz.SeriNo, baglanti, islem))
                throw new InvalidOperationException(
                    cihaz.SeriNo + " seri numaralı cihaz zaten kayıtlı. Aynı seri no ile ikinci cihaz eklenemez.");

            string sql = @"INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi)
                           VALUES (@musteriId, @tur, @marka, @model, @seriNo, @ekBilgi);
                           SELECT last_insert_rowid();";

            using (SqliteCommand komut = new SqliteCommand(sql, baglanti, islem))
            {
                komut.Parameters.AddWithValue("@musteriId", musteriId);
                komut.Parameters.AddWithValue("@tur", cihaz.Tur.ToString());
                komut.Parameters.AddWithValue("@marka", cihaz.Marka);
                komut.Parameters.AddWithValue("@model", cihaz.Model);
                komut.Parameters.AddWithValue("@seriNo", cihaz.SeriNo);
                komut.Parameters.AddWithValue("@ekBilgi", cihaz.EkBilgi);
                cihaz.Id = Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        private bool SeriNoVarMi(string seriNo, SqliteConnection baglanti, SqliteTransaction islem)
        {
            string sql = "SELECT COUNT(*) FROM Cihazlar WHERE SeriNo = @seriNo";

            using (SqliteCommand komut = new SqliteCommand(sql, baglanti, islem))
            {
                komut.Parameters.AddWithValue("@seriNo", seriNo);
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Listede Bilgisayar ve Telefon nesneleri bir arada bulunur
        public List<Cihaz> MusterininCihazlari(int musteriId)
        {
            List<Cihaz> cihazlar = new List<Cihaz>();
            string sql = @"SELECT Id, CihazTuru, Marka, Model, SeriNo, EkBilgi
                           FROM Cihazlar WHERE MusteriId = @musteriId ORDER BY Id";

            using (SqliteConnection baglanti = Veritabani.BaglantiAc())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@musteriId", musteriId);
                using (SqliteDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        cihazlar.Add(CihazOlustur(
                            okuyucu.GetInt32(0),
                            okuyucu.GetString(1),
                            okuyucu.GetString(2),
                            okuyucu.GetString(3),
                            okuyucu.GetString(4),
                            okuyucu.GetString(5)));
                    }
                }
            }
            return cihazlar;
        }

        // Tablodaki CihazTuru değerine göre doğru sınıftan nesne üretir
        public static Cihaz CihazOlustur(int id, string tur, string marka, string model,
            string seriNo, string ekBilgi)
        {
            if (tur == CihazTuru.Telefon.ToString())
                return new Telefon(id, marka, model, seriNo, ekBilgi);

            // Bilgisayarın ek bilgisi "RAM;İşlemci" biçiminde saklanır
            string[] parcalar = ekBilgi.Split(';', 2);
            return new Bilgisayar(id, marka, model, seriNo, int.Parse(parcalar[0]), parcalar[1]);
        }
    }
}
