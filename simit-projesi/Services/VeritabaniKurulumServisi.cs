using System.ComponentModel;
using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using SimitProjesi.Data;

namespace SimitProjesi.Services
{
    /// <summary>Hazırlanan veritabanı ve (SQLite'a düşüldüyse) nedeni.</summary>
    public sealed record VeritabaniHazirlikSonucu(VeriTabani Db, string Aciklama, string? DusmeNedeni);

    /// <summary>
    /// Açılışta veritabanını hazırlar:
    /// 1) SQL Server / LocalDB erişilebilirse SimitDB yoksa <c>Database/SimitDB.sql</c> ile kurar.
    /// 2) Erişilemezse hiçbir hata göstermeden uygulama yanındaki <c>simit_local.db</c> (SQLite)
    ///    dosyasını <c>Database/SimitDB.sqlite.sql</c> ile oluşturup 5 istasyon + 20 araçla doldurur.
    /// Ortam değişkenleri: <c>SIMIT_VERITABANI=sqlite|sqlserver</c> (zorla), <c>SIMIT_BAGLANTI</c> (SQL Server dizesi).
    /// </summary>
    public sealed class VeritabaniKurulumServisi
    {
        public const string SqliteDosyaAdi = "simit_local.db";

        private static readonly Regex GoAyirici = new(@"^\s*GO\s*;?\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

        private readonly string _baglantiDizesi;

        public VeritabaniKurulumServisi(string baglantiDizesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiDizesi))
                throw new ArgumentException("Bağlantı dizesi boş olamaz.", nameof(baglantiDizesi));
            _baglantiDizesi = baglantiDizesi;
        }

        public static string VarsayilanBetikYolu =>
            Path.Combine(AppContext.BaseDirectory, "Database", "SimitDB.sql");

        public static string SqliteBetikYolu =>
            Path.Combine(AppContext.BaseDirectory, "Database", "SimitDB.sqlite.sql");

        /// <summary>
        /// .exe'nin bulunduğu klasör (tek dosya yayında da gerçek .exe klasörü). Yazılamıyorsa
        /// (ör. Program Files) %LOCALAPPDATA%\SimitProjesi kullanılır.
        /// </summary>
        public static string UygulamaKlasoru
        {
            get
            {
                string klasor = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;
                if (YazilabilirMi(klasor)) return klasor;
                string yedek = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SimitProjesi");
                Directory.CreateDirectory(yedek);
                return yedek;
            }
        }

        private static bool YazilabilirMi(string klasor)
        {
            try
            {
                string deneme = Path.Combine(klasor, $".simit_yazma_testi_{Environment.ProcessId}");
                File.WriteAllText(deneme, "");
                File.Delete(deneme);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }

        // ===================== OTOMATİK SEÇİM =====================

        public static VeritabaniHazirlikSonucu Hazirla()
        {
            string? zorla = Environment.GetEnvironmentVariable("SIMIT_VERITABANI")?.Trim().ToLowerInvariant();
            string sqlServerDizesi = Environment.GetEnvironmentVariable("SIMIT_BAGLANTI") ?? VeriTabani.VarsayilanBaglanti;
            string? neden = null;

            if (zorla != "sqlite")
            {
                try
                {
                    new VeritabaniKurulumServisi(sqlServerDizesi).GerekirseOlustur(VarsayilanBetikYolu);
                    var db = new VeriTabani(VeritabaniSaglayici.SqlServer, sqlServerDizesi);
                    GuncellemeleriUygula(db);
                    string sunucu = new SqlConnectionStringBuilder(sqlServerDizesi).DataSource;
                    return new VeritabaniHazirlikSonucu(db, $"SQL Server • {sunucu}", null);
                }
                catch (Exception ex) when (ex is DbException or Win32Exception or InvalidOperationException or IOException)
                {
                    if (zorla == "sqlserver") throw;
                    neden = ex.Message;
                }
            }
            else
            {
                neden = "SIMIT_VERITABANI=sqlite";
            }

            string dosya = Path.Combine(UygulamaKlasoru, SqliteDosyaAdi);
            string dize = SqliteBaglantiDizesi(dosya);
            SqliteHazirla(dize, SqliteBetikYolu);
            var yerel = new VeriTabani(VeritabaniSaglayici.Sqlite, dize);
            GuncellemeleriUygula(yerel);
            return new VeritabaniHazirlikSonucu(yerel, $"SQLite • {dosya}", neden);
        }

        public static string SqliteBaglantiDizesi(string dosya) => new SqliteConnectionStringBuilder
        {
            DataSource = dosya,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
            Cache = SqliteCacheMode.Shared
        }.ToString();

        /// <summary>SQLite dosyasında tablolar yoksa şemayı ve örnek veriyi oluşturur.</summary>
        /// <returns>Yeni oluşturulduysa true.</returns>
        public static bool SqliteHazirla(string baglantiDizesi, string betikYolu)
        {
            using var baglanti = new SqliteConnection(baglantiDizesi);
            baglanti.Open();

            using (var kontrol = baglanti.CreateCommand())
            {
                kontrol.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @Ad;";
                kontrol.Parameters.AddWithValue("@Ad", "Tasitlar");
                if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0) return false;
            }

            if (!File.Exists(betikYolu))
                throw new FileNotFoundException("SQLite veritabanı betiği bulunamadı.", betikYolu);

            using var islem = baglanti.BeginTransaction();
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = File.ReadAllText(betikYolu);
                komut.ExecuteNonQuery();
            }
            islem.Commit();
            return true;
        }

        // ===================== SQL SERVER =====================

        /// <returns>Veritabanı yeni oluşturulduysa true.</returns>
        public bool GerekirseOlustur(string betikYolu)
        {
            var csb = new SqlConnectionStringBuilder(_baglantiDizesi);
            string dbAdi = string.IsNullOrWhiteSpace(csb.InitialCatalog) ? "SimitDB" : csb.InitialCatalog;
            csb.InitialCatalog = "master";

            using var baglanti = new SqlConnection(csb.ConnectionString);
            baglanti.Open();

            using (var kontrol = new SqlCommand(
                @"SELECT CASE WHEN DB_ID(@Ad) IS NULL THEN 0
                              WHEN OBJECT_ID(QUOTENAME(@Ad) + N'.dbo.Tasitlar', N'U') IS NULL THEN 0
                              ELSE 1 END;", baglanti))
            {
                kontrol.Parameters.Add("@Ad", System.Data.SqlDbType.NVarChar, 128).Value = dbAdi;
                if (Convert.ToInt32(kontrol.ExecuteScalar()) == 1)
                    return false;
            }

            if (!File.Exists(betikYolu))
                throw new FileNotFoundException("Veritabanı betiği bulunamadı.", betikYolu);

            string betik = File.ReadAllText(betikYolu);
            foreach (string parti in GoAyirici.Split(betik))
            {
                if (string.IsNullOrWhiteSpace(parti)) continue;
                using var komut = new SqlCommand(parti, baglanti) { CommandTimeout = 120 };
                komut.ExecuteNonQuery();
            }
            return true;
        }

        /// <summary>Eski şemayla kurulmuş veritabanlarına sonradan eklenen örnek verileri tamamlar.</summary>
        public static void GuncellemeleriUygula(VeriTabani db)
        {
            ArgumentNullException.ThrowIfNull(db);
            db.IstasyonYoksaEkle(
                new Models.Istasyon(0, "Maltepe Sahil", "Cevizli Mah., Maltepe/İstanbul", 40.919500m, 29.131000m, 12),
                new[] { "SMT-B006", "SMT-S002", "SMT-S006", "SMT-E003" });
        }
    }
}
