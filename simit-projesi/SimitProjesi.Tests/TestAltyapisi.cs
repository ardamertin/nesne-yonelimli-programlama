using Microsoft.Data.Sqlite;
using SimitProjesi.Data;
using SimitProjesi.Models;
using SimitProjesi.Services;

// Tarife.Mod statik (uygulama geneli) durumdur; testler birbirinin tarifesini bozmasın diye sıralı çalışır.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace SimitProjesi.Tests
{
    /// <summary>Her testten önce ve sonra tarifeyi Normal'e döndürür.</summary>
    public abstract class TarifeSifirlayan : IDisposable
    {
        protected TarifeSifirlayan() => Tarife.Mod = TarifeModu.Normal;

        public void Dispose()
        {
            Temizle();
            Tarife.Mod = TarifeModu.Normal;
            GC.SuppressFinalize(this);
        }

        protected virtual void Temizle() { }
    }

    /// <summary>
    /// Geçici bir SQLite dosyası üzerinde, uygulamanın kendi betiği (Database/SimitDB.sqlite.sql)
    /// ile kurulmuş örnek veritabanı. LocalDB / SQL Server'a hiç dokunmaz; test bitince dosya silinir.
    /// </summary>
    public sealed class GeciciSqliteVeritabani : IDisposable
    {
        private readonly string _dosya;

        public GeciciSqliteVeritabani()
        {
            _dosya = Path.Combine(Path.GetTempPath(), $"simit_test_{Guid.NewGuid():N}.db");
            string dize = VeritabaniKurulumServisi.SqliteBaglantiDizesi(_dosya);
            VeritabaniKurulumServisi.SqliteHazirla(dize, VeritabaniKurulumServisi.SqliteBetikYolu);
            Db = new VeriTabani(VeritabaniSaglayici.Sqlite, dize);
            VeritabaniKurulumServisi.GuncellemeleriUygula(Db);
        }

        public VeriTabani Db { get; }

        public Tasit Tasit(string kod) => Db.TasitlariGetir().Single(t => t.Kod == kod);

        public Istasyon Istasyon(string ad) => Db.IstasyonlariGetir().Single(i => i.Ad == ad);

        public Kullanici IlkKullanici() => Db.KullanicilariGetir().OrderBy(k => k.Id).First();

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            try { File.Delete(_dosya); } catch (IOException) { /* geçici klasör; silinemezse sorun değil */ }
        }
    }
}
