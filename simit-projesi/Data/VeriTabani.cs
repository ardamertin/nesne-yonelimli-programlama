using System.Data;
using System.Data.Common;
using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using SimitProjesi.Models;

namespace SimitProjesi.Data
{
    public enum VeritabaniSaglayici
    {
        SqlServer,
        Sqlite
    }

    /// <summary>
    /// SimitDB erişim katmanı. Aynı kod hem SQL Server / LocalDB hem de taşınabilir SQLite
    /// (<c>simit_local.db</c>) ile çalışır. Tüm sorgular parametrelidir; sağlayıcıya özgü
    /// sözdizimi (TOP/LIMIT, OUTPUT/RETURNING, string birleştirme) yardımcı metotlarla seçilir.
    /// </summary>
    public class VeriTabani
    {
        public const string VarsayilanBaglanti =
            @"Server=(localdb)\MSSQLLocalDB;Database=SimitDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _baglantiDizesi;

        public VeriTabani() : this(VeritabaniSaglayici.SqlServer, VarsayilanBaglanti)
        {
        }

        public VeriTabani(string baglantiDizesi) : this(VeritabaniSaglayici.SqlServer, baglantiDizesi)
        {
        }

        public VeriTabani(VeritabaniSaglayici saglayici, string baglantiDizesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiDizesi))
                throw new ArgumentException("Bağlantı dizesi boş olamaz.", nameof(baglantiDizesi));
            Saglayici = saglayici;
            _baglantiDizesi = baglantiDizesi;
        }

        public VeritabaniSaglayici Saglayici { get; }

        public string SaglayiciAdi => Saglayici == VeritabaniSaglayici.Sqlite ? "SQLite (taşınabilir)" : "SQL Server";

        private bool Sqlite => Saglayici == VeritabaniSaglayici.Sqlite;

        // ===================== ALTYAPI =====================

        private DbConnection BaglantiAc()
        {
            DbConnection baglanti = Sqlite ? new SqliteConnection(_baglantiDizesi) : new SqlConnection(_baglantiDizesi);
            baglanti.Open();
            return baglanti;
        }

        private static DbCommand Komut(DbConnection baglanti, string sql, DbTransaction? islem = null)
        {
            DbCommand komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            komut.Transaction = islem;
            return komut;
        }

        /// <summary>Parametre ekler. Para/decimal/enum/DateTime değerleri sağlayıcıya uygun tipe çevrilir.</summary>
        private DbCommand P(DbCommand komut, string ad, object? deger)
        {
            DbParameter p = komut.CreateParameter();
            p.ParameterName = ad;
            switch (deger)
            {
                case null:
                    p.Value = DBNull.Value;
                    break;
                case Para para:
                    p.Value = Sqlite ? (object)(double)para.Tutar : para.Tutar;
                    break;
                case decimal d:
                    p.Value = Sqlite ? (object)(double)d : d;
                    break;
                case Enum e:
                    p.Value = e.ToString();
                    break;
                case DateTime dt:
                    if (Sqlite)
                        p.Value = dt.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                    else
                    {
                        p.DbType = DbType.DateTime2;
                        p.Value = dt;
                    }
                    break;
                default:
                    p.Value = deger;
                    break;
            }
            komut.Parameters.Add(p);
            return komut;
        }

        /// <summary>SELECT'in başına (SQL Server) veya sonuna (SQLite) satır sınırı ekler.</summary>
        private string Sinirla(string selectSonrasi, string sorguSonu, string limitParametresi) =>
            Sqlite
                ? $"SELECT {selectSonrasi} {sorguSonu} LIMIT {limitParametresi};"
                : $"SELECT TOP ({limitParametresi}) {selectSonrasi} {sorguSonu};";

        /// <summary>Kimlik (IDENTITY / AUTOINCREMENT) değerini döndüren INSERT.</summary>
        private string EkleDondur(string tablo, string kolonlar, string degerler, string idKolonu) =>
            Sqlite
                ? $"INSERT INTO {tablo} ({kolonlar}) VALUES ({degerler}) RETURNING {idKolonu};"
                : $"INSERT INTO {tablo} ({kolonlar}) OUTPUT INSERTED.{idKolonu} VALUES ({degerler});";

        private string Birlestir(params string[] parcalar) => string.Join(Sqlite ? " || " : " + ", parcalar);

        private static int Tamsayi(object? deger) => deger is null or DBNull ? 0 : Convert.ToInt32(deger, CultureInfo.InvariantCulture);

        private static decimal Ondalik(DbDataReader r, int sira) =>
            Convert.ToDecimal(r.GetValue(sira), CultureInfo.InvariantCulture);

        private static DateTime Tarih(DbDataReader r, int sira) =>
            r.GetValue(sira) is DateTime dt ? dt : DateTime.Parse(Convert.ToString(r.GetValue(sira), CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);

        /// <summary>
        /// Okuyucuyu DataTable'a aktarır. SQLite dinamik tipli olduğundan tarih / para / sayı
        /// sütunları <paramref name="tipler"/> ile belirtilir ve dönüştürülür.
        /// </summary>
        private DataTable TabloYukle(DbCommand komut, IReadOnlyDictionary<string, Type> tipler)
        {
            using DbDataReader r = komut.ExecuteReader();
            var tablo = new DataTable();
            for (int i = 0; i < r.FieldCount; i++)
            {
                string ad = r.GetName(i);
                Type tip = tipler.TryGetValue(ad, out var t) ? t : Sqlite ? typeof(string) : r.GetFieldType(i);
                tablo.Columns.Add(ad, tip);
            }

            while (r.Read())
            {
                var satir = tablo.NewRow();
                for (int i = 0; i < r.FieldCount; i++)
                {
                    object v = r.GetValue(i);
                    Type hedef = tablo.Columns[i].DataType;
                    satir[i] = v is DBNull ? DBNull.Value
                        : hedef == typeof(DateTime) ? Tarih(r, i)
                        : hedef == typeof(string) ? Convert.ToString(v, CultureInfo.InvariantCulture)!
                        : Convert.ChangeType(v, hedef, CultureInfo.InvariantCulture);
                }
                tablo.Rows.Add(satir);
            }
            return tablo;
        }

        private T Islem<T>(Func<DbConnection, DbTransaction, T> govde)
        {
            using var baglanti = BaglantiAc();
            using var islem = baglanti.BeginTransaction();
            try
            {
                T sonuc = govde(baglanti, islem);
                islem.Commit();
                return sonuc;
            }
            catch
            {
                islem.Rollback();
                throw;
            }
        }

        public bool BaglantiTest()
        {
            try
            {
                using var baglanti = BaglantiAc();
                return baglanti.State == ConnectionState.Open;
            }
            catch (DbException)
            {
                return false;
            }
        }

        // ===================== KULLANICILAR =====================

        private const string KullaniciKolonlari = "KullaniciID, Ad, Soyad, Email, Telefon, Bakiye, KayitTarihi";

        public List<Kullanici> KullanicilariGetir()
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, $"SELECT {KullaniciKolonlari} FROM Kullanicilar ORDER BY Ad, Soyad;");
            using var r = komut.ExecuteReader();
            var liste = new List<Kullanici>();
            while (r.Read()) liste.Add(KullaniciOku(r));
            return liste;
        }

        public Kullanici? KullaniciGetir(int kullaniciId)
        {
            using var baglanti = BaglantiAc();
            using var komut = P(Komut(baglanti, $"SELECT {KullaniciKolonlari} FROM Kullanicilar WHERE KullaniciID = @Id;"), "@Id", kullaniciId);
            using var r = komut.ExecuteReader();
            return r.Read() ? KullaniciOku(r) : null;
        }

        public Kullanici? KullaniciGetirEmail(string email)
        {
            using var baglanti = BaglantiAc();
            using var komut = P(Komut(baglanti, $"SELECT {KullaniciKolonlari} FROM Kullanicilar WHERE Email = @Email;"),
                "@Email", email.Trim().ToLowerInvariant());
            using var r = komut.ExecuteReader();
            return r.Read() ? KullaniciOku(r) : null;
        }

        public int KullaniciEkle(Kullanici kullanici)
        {
            ArgumentNullException.ThrowIfNull(kullanici);
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, EkleDondur("Kullanicilar", "Ad, Soyad, Email, Telefon, Bakiye, KayitTarihi",
                "@Ad, @Soyad, @Email, @Telefon, @Bakiye, @Kayit", "KullaniciID"));
            P(komut, "@Ad", kullanici.Ad);
            P(komut, "@Soyad", kullanici.Soyad);
            P(komut, "@Email", kullanici.Email);
            P(komut, "@Telefon", kullanici.Telefon);
            P(komut, "@Bakiye", kullanici.Bakiye);
            P(komut, "@Kayit", kullanici.KayitTarihi);
            int yeniId = Tamsayi(komut.ExecuteScalar());
            kullanici.Id = yeniId;
            return yeniId;
        }

        public bool BakiyeGuncelle(int kullaniciId, Para yeniBakiye)
        {
            ArgumentNullException.ThrowIfNull(yeniBakiye);
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, "UPDATE Kullanicilar SET Bakiye = @Bakiye WHERE KullaniciID = @Id;");
            P(komut, "@Bakiye", yeniBakiye);
            P(komut, "@Id", kullaniciId);
            return komut.ExecuteNonQuery() == 1;
        }

        public bool BakiyeArtir(int kullaniciId, Para miktar)
        {
            ArgumentNullException.ThrowIfNull(miktar);
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, "UPDATE Kullanicilar SET Bakiye = Bakiye + @Tutar WHERE KullaniciID = @Id;");
            P(komut, "@Tutar", miktar);
            P(komut, "@Id", kullaniciId);
            return komut.ExecuteNonQuery() == 1;
        }

        // ===================== İSTASYONLAR =====================

        private const string IstasyonKolonlari = "IstasyonID, Ad, Adres, Enlem, Boylam, Kapasite";

        public List<Istasyon> IstasyonlariGetir()
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, $"SELECT {IstasyonKolonlari} FROM Istasyonlar ORDER BY Ad;");
            using var r = komut.ExecuteReader();
            var liste = new List<Istasyon>();
            while (r.Read()) liste.Add(IstasyonOku(r));
            return liste;
        }

        public Istasyon? IstasyonGetir(int istasyonId)
        {
            using var baglanti = BaglantiAc();
            using var komut = P(Komut(baglanti, $"SELECT {IstasyonKolonlari} FROM Istasyonlar WHERE IstasyonID = @Id;"), "@Id", istasyonId);
            using var r = komut.ExecuteReader();
            return r.Read() ? IstasyonOku(r) : null;
        }

        /// <summary>Eski kurulumlara sonradan eklenen istasyonu (ör. Maltepe Sahil) ekler ve verilen araçları oraya taşır.</summary>
        /// <returns>İstasyon yeni eklendiyse true.</returns>
        public bool IstasyonYoksaEkle(Istasyon istasyon, IReadOnlyList<string> tasinacakKodlar)
        {
            ArgumentNullException.ThrowIfNull(istasyon);
            ArgumentNullException.ThrowIfNull(tasinacakKodlar);

            return Islem((baglanti, islem) =>
            {
                using (var kontrol = P(Komut(baglanti, "SELECT COUNT(*) FROM Istasyonlar WHERE Ad = @Ad;", islem), "@Ad", istasyon.Ad))
                    if (Tamsayi(kontrol.ExecuteScalar()) > 0) return false;

                int istasyonId;
                using (var komut = Komut(baglanti, EkleDondur("Istasyonlar", "Ad, Adres, Enlem, Boylam, Kapasite",
                           "@Ad, @Adres, @Enlem, @Boylam, @Kapasite", "IstasyonID"), islem))
                {
                    P(komut, "@Ad", istasyon.Ad);
                    P(komut, "@Adres", istasyon.Adres);
                    P(komut, "@Enlem", istasyon.Enlem);
                    P(komut, "@Boylam", istasyon.Boylam);
                    P(komut, "@Kapasite", istasyon.Kapasite);
                    istasyonId = Tamsayi(komut.ExecuteScalar());
                }

                foreach (string kod in tasinacakKodlar)
                {
                    using var komut = Komut(baglanti, "UPDATE Tasitlar SET IstasyonID = @IstasyonID WHERE Kod = @Kod AND Durum = @Durum;", islem);
                    P(komut, "@IstasyonID", istasyonId);
                    P(komut, "@Kod", kod);
                    P(komut, "@Durum", TasitDurumu.Musait);
                    komut.ExecuteNonQuery();
                }

                istasyon.Id = istasyonId;
                return true;
            });
        }

        // ===================== TAŞITLAR =====================

        private const string TasitSecimi = "SELECT TasitID, Kod, Tip, BataryaYuzdesi, Durum, IstasyonID FROM Tasitlar";

        public List<Tasit> TasitlariGetir()
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, TasitSecimi + " ORDER BY Kod;");
            using var r = komut.ExecuteReader();
            var liste = new List<Tasit>();
            while (r.Read()) liste.Add(TasitOku(r));
            return liste;
        }

        public List<Tasit> IstasyondakiTasitlariGetir(int istasyonId, bool sadeceMusait = false)
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, TasitSecimi + " WHERE IstasyonID = @IstasyonID" +
                                              (sadeceMusait ? " AND Durum = @Durum" : string.Empty) + " ORDER BY Kod;");
            P(komut, "@IstasyonID", istasyonId);
            if (sadeceMusait) P(komut, "@Durum", TasitDurumu.Musait);
            using var r = komut.ExecuteReader();
            var liste = new List<Tasit>();
            while (r.Read()) liste.Add(TasitOku(r));
            return liste;
        }

        public Tasit? TasitGetir(int tasitId)
        {
            using var baglanti = BaglantiAc();
            using var komut = P(Komut(baglanti, TasitSecimi + " WHERE TasitID = @Id;"), "@Id", tasitId);
            using var r = komut.ExecuteReader();
            return r.Read() ? TasitOku(r) : null;
        }

        public bool TasitDurumGuncelle(int tasitId, TasitDurumu durum)
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, "UPDATE Tasitlar SET Durum = @Durum WHERE TasitID = @Id;");
            P(komut, "@Durum", durum);
            P(komut, "@Id", tasitId);
            return komut.ExecuteNonQuery() == 1;
        }

        public (int Toplam, int Musait, int Kullanimda) TasitOzeti()
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, @"SELECT COUNT(*),
                                                       COALESCE(SUM(CASE WHEN Durum = @Musait THEN 1 ELSE 0 END), 0),
                                                       COALESCE(SUM(CASE WHEN Durum = @Kullanimda THEN 1 ELSE 0 END), 0)
                                                FROM Tasitlar;");
            P(komut, "@Musait", TasitDurumu.Musait);
            P(komut, "@Kullanimda", TasitDurumu.Kullanimda);
            using var r = komut.ExecuteReader();
            r.Read();
            return (Tamsayi(r.GetValue(0)), Tamsayi(r.GetValue(1)), Tamsayi(r.GetValue(2)));
        }

        /// <summary>Kullanımda olmayan bir aracın bakım durumunu / bataryasını günceller.</summary>
        public bool TasitBakimGuncelle(int tasitId, TasitDurumu durum, double? bataryaYuzdesi)
        {
            if (durum == TasitDurumu.Kullanimda)
                throw new ArgumentException("Bakım işlemi aracı 'Kullanımda' yapamaz.", nameof(durum));
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, @"UPDATE Tasitlar
                                                SET Durum = @Durum,
                                                    BataryaYuzdesi = CASE WHEN BataryaYuzdesi IS NULL THEN NULL
                                                                          ELSE COALESCE(@Batarya, BataryaYuzdesi) END
                                                WHERE TasitID = @Id AND Durum <> @Kullanimda;");
            P(komut, "@Durum", durum);
            P(komut, "@Batarya", bataryaYuzdesi.HasValue ? (decimal)bataryaYuzdesi.Value : null);
            P(komut, "@Id", tasitId);
            P(komut, "@Kullanimda", TasitDurumu.Kullanimda);
            return komut.ExecuteNonQuery() == 1;
        }

        /// <summary>
        /// Saha şarj ekibi: bataryası <paramref name="esikYuzde"/> altındaki, kullanımda olmayan
        /// tüm elektrikli araçları %100'e şarj edip müsait yapar.
        /// </summary>
        /// <returns>Şarj edilen araç kodları.</returns>
        public List<string> SahaSarjUygula(double esikYuzde)
        {
            return Islem((baglanti, islem) =>
            {
                var kodlar = new List<string>();
                using (var secim = Komut(baglanti, @"SELECT Kod FROM Tasitlar
                                                     WHERE BataryaYuzdesi IS NOT NULL AND BataryaYuzdesi < @Esik
                                                       AND Durum <> @Kullanimda ORDER BY Kod;", islem))
                {
                    P(secim, "@Esik", (decimal)esikYuzde);
                    P(secim, "@Kullanimda", TasitDurumu.Kullanimda);
                    using var r = secim.ExecuteReader();
                    while (r.Read()) kodlar.Add(r.GetString(0));
                }

                using (var guncelle = Komut(baglanti, @"UPDATE Tasitlar SET BataryaYuzdesi = 100, Durum = @Musait
                                                        WHERE BataryaYuzdesi IS NOT NULL AND BataryaYuzdesi < @Esik
                                                          AND Durum <> @Kullanimda;", islem))
                {
                    P(guncelle, "@Musait", TasitDurumu.Musait);
                    P(guncelle, "@Esik", (decimal)esikYuzde);
                    P(guncelle, "@Kullanimda", TasitDurumu.Kullanimda);
                    guncelle.ExecuteNonQuery();
                }
                return kodlar;
            });
        }

        // ===================== YOLCULUKLAR =====================

        /// <summary>
        /// Aracı atomik olarak 'Kullanimda' yapar ve yolculuk kaydı açar.
        /// Araç bu arada başkası tarafından alındıysa AracMusaitDegilException fırlatır.
        /// </summary>
        public int YolculukBaslat(Yolculuk yolculuk)
        {
            ArgumentNullException.ThrowIfNull(yolculuk);
            int yeniId = Islem((baglanti, islem) =>
            {
                using (var komut = Komut(baglanti, @"UPDATE Tasitlar SET Durum = @YeniDurum, IstasyonID = NULL
                                                     WHERE TasitID = @TasitID AND Durum = @EskiDurum;", islem))
                {
                    P(komut, "@YeniDurum", TasitDurumu.Kullanimda);
                    P(komut, "@EskiDurum", TasitDurumu.Musait);
                    P(komut, "@TasitID", yolculuk.Tasit.Id);
                    if (komut.ExecuteNonQuery() != 1)
                        throw new AracMusaitDegilException($"{yolculuk.Tasit.Kod} kodlu araç başka bir kullanıcı tarafından alınmış.");
                }

                using var ekle = Komut(baglanti, EkleDondur("Yolculuklar", "KullaniciID, TasitID, BaslangicIstasyonID, BaslangicZamani",
                    "@KullaniciID, @TasitID, @IstasyonID, @Baslangic", "YolculukID"), islem);
                P(ekle, "@KullaniciID", yolculuk.Kullanici.Id);
                P(ekle, "@TasitID", yolculuk.Tasit.Id);
                P(ekle, "@IstasyonID", yolculuk.BaslangicIstasyonu.Id);
                P(ekle, "@Baslangic", yolculuk.BaslangicZamani);
                return Tamsayi(ekle.ExecuteScalar());
            });
            yolculuk.Id = yeniId;
            return yeniId;
        }

        /// <summary>
        /// Bitmiş yolculuğu kaydeder: yolculuk güncellenir, araç istasyona bırakılır,
        /// ödeme eklenir ve kullanıcı bakiyesi düşülür (tek transaction).
        /// </summary>
        public int YolculukBitir(Yolculuk yolculuk, string odemeYontemi = "Bakiye")
        {
            ArgumentNullException.ThrowIfNull(yolculuk);
            if (yolculuk.DevamEdiyorMu || yolculuk.BitisIstasyonu is null || yolculuk.Sure is null || yolculuk.Ucret is null)
                throw new InvalidOperationException("Önce Yolculuk.Bitir() çağrılmalıdır.");
            if (odemeYontemi != "Bakiye" && odemeYontemi != "KrediKarti")
                throw new ArgumentException("Ödeme yöntemi 'Bakiye' veya 'KrediKarti' olmalıdır.", nameof(odemeYontemi));

            return Islem((baglanti, islem) =>
            {
                using (var komut = Komut(baglanti, @"UPDATE Yolculuklar
                                                     SET BitisIstasyonID = @BitisID, BitisZamani = @Bitis, SureDakika = @Sure, Ucret = @Ucret
                                                     WHERE YolculukID = @YolculukID AND BitisZamani IS NULL;", islem))
                {
                    P(komut, "@BitisID", yolculuk.BitisIstasyonu.Id);
                    P(komut, "@Bitis", yolculuk.BitisZamani!.Value);
                    P(komut, "@Sure", yolculuk.Sure.Dakika);
                    P(komut, "@Ucret", yolculuk.Ucret);
                    P(komut, "@YolculukID", yolculuk.Id);
                    if (komut.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Açık yolculuk kaydı bulunamadı.");
                }

                using (var komut = Komut(baglanti, @"UPDATE Tasitlar SET Durum = @Durum, IstasyonID = @IstasyonID, BataryaYuzdesi = @Batarya
                                                     WHERE TasitID = @TasitID;", islem))
                {
                    P(komut, "@Durum", TasitDurumu.Musait);
                    P(komut, "@IstasyonID", yolculuk.BitisIstasyonu.Id);
                    P(komut, "@Batarya", yolculuk.Tasit.BataryaVarMi ? (decimal)Math.Round(yolculuk.Tasit.BataryaYuzdesi, 2) : null);
                    P(komut, "@TasitID", yolculuk.Tasit.Id);
                    komut.ExecuteNonQuery();
                }

                if (odemeYontemi == "Bakiye")
                {
                    using var komut = Komut(baglanti, @"UPDATE Kullanicilar SET Bakiye = Bakiye - @Tutar
                                                        WHERE KullaniciID = @KullaniciID AND Bakiye >= @Tutar;", islem);
                    P(komut, "@Tutar", yolculuk.Ucret);
                    P(komut, "@KullaniciID", yolculuk.Kullanici.Id);
                    if (komut.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Yetersiz bakiye.");
                }

                using var odeme = Komut(baglanti, EkleDondur("Odemeler", "YolculukID, KullaniciID, Tutar, OdemeTarihi, OdemeYontemi",
                    "@YolculukID, @KullaniciID, @Tutar, @Tarih, @Yontem", "OdemeID"), islem);
                P(odeme, "@YolculukID", yolculuk.Id);
                P(odeme, "@KullaniciID", yolculuk.Kullanici.Id);
                P(odeme, "@Tutar", yolculuk.Ucret);
                P(odeme, "@Tarih", DateTime.Now);
                P(odeme, "@Yontem", odemeYontemi);
                return Tamsayi(odeme.ExecuteScalar());
            });
        }

        public AktifYolculukKaydi? AktifYolculukGetir(int kullaniciId)
        {
            using var baglanti = BaglantiAc();
            using var komut = P(Komut(baglanti, Sinirla("YolculukID, TasitID, BaslangicIstasyonID, BaslangicZamani",
                "FROM Yolculuklar WHERE KullaniciID = @KullaniciID AND BitisZamani IS NULL ORDER BY BaslangicZamani DESC", "1")),
                "@KullaniciID", kullaniciId);
            using var r = komut.ExecuteReader();
            if (!r.Read()) return null;
            return new AktifYolculukKaydi(Tamsayi(r.GetValue(0)), Tamsayi(r.GetValue(1)), Tamsayi(r.GetValue(2)), Tarih(r, 3));
        }

        public int BugunkuToplamDakika(int kullaniciId)
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, @"SELECT COALESCE(SUM(SureDakika), 0) FROM Yolculuklar
                                                WHERE KullaniciID = @KullaniciID AND BitisZamani >= @Bugun;");
            P(komut, "@KullaniciID", kullaniciId);
            P(komut, "@Bugun", DateTime.Today);
            return Tamsayi(komut.ExecuteScalar());
        }

        private static readonly Dictionary<string, Type> GecmisTipleri = new()
        {
            ["No"] = typeof(int),
            ["YolculukID"] = typeof(int),
            ["BaslangicZamani"] = typeof(DateTime),
            ["BitisZamani"] = typeof(DateTime),
            ["Başlangıç Zamanı"] = typeof(DateTime),
            ["Bitiş Zamanı"] = typeof(DateTime),
            ["SureDakika"] = typeof(int),
            ["Süre (dk)"] = typeof(int),
            ["Ucret"] = typeof(decimal),
            ["Ücret (TL)"] = typeof(decimal)
        };

        public DataTable YolculukGecmisiGetir(int kullaniciId)
        {
            using var baglanti = BaglantiAc();
            using var komut = P(Komut(baglanti, @"SELECT y.YolculukID, t.Kod AS Arac, t.Tip, bi.Ad AS Baslangic, si.Ad AS Bitis,
                                                         y.BaslangicZamani, y.BitisZamani, y.SureDakika, y.Ucret
                                                  FROM Yolculuklar y
                                                  INNER JOIN Tasitlar t     ON t.TasitID = y.TasitID
                                                  INNER JOIN Istasyonlar bi ON bi.IstasyonID = y.BaslangicIstasyonID
                                                  LEFT  JOIN Istasyonlar si ON si.IstasyonID = y.BitisIstasyonID
                                                  WHERE y.KullaniciID = @KullaniciID
                                                  ORDER BY y.BaslangicZamani DESC;"), "@KullaniciID", kullaniciId);
            return TabloYukle(komut, GecmisTipleri);
        }

        public DataTable TumYolculuklariGetir(int enFazla = 500)
        {
            using var baglanti = BaglantiAc();
            string sql = Sinirla(
                $@"y.YolculukID AS [No], {Birlestir("k.Ad", "' '", "k.Soyad")} AS [Üye], t.Kod AS [Araç], t.Tip AS [Tür],
                   bi.Ad AS [Başlangıç], si.Ad AS [Bitiş],
                   y.BaslangicZamani AS [Başlangıç Zamanı], y.BitisZamani AS [Bitiş Zamanı],
                   y.SureDakika AS [Süre (dk)], y.Ucret AS [Ücret (TL)]",
                @"FROM Yolculuklar y
                  INNER JOIN Kullanicilar k ON k.KullaniciID = y.KullaniciID
                  INNER JOIN Tasitlar t     ON t.TasitID = y.TasitID
                  INNER JOIN Istasyonlar bi ON bi.IstasyonID = y.BaslangicIstasyonID
                  LEFT  JOIN Istasyonlar si ON si.IstasyonID = y.BitisIstasyonID
                  ORDER BY y.BaslangicZamani DESC", "@Limit");
            using var komut = P(Komut(baglanti, sql), "@Limit", enFazla);
            return TabloYukle(komut, GecmisTipleri);
        }

        // ===================== ÖDEMELER & RAPORLAR =====================

        public DataTable OdemeleriGetir(int kullaniciId)
        {
            using var baglanti = BaglantiAc();
            using var komut = P(Komut(baglanti, @"SELECT OdemeID, YolculukID, Tutar, OdemeTarihi, OdemeYontemi
                                                  FROM Odemeler WHERE KullaniciID = @KullaniciID
                                                  ORDER BY OdemeTarihi DESC;"), "@KullaniciID", kullaniciId);
            return TabloYukle(komut, new Dictionary<string, Type>
            {
                ["OdemeID"] = typeof(int),
                ["YolculukID"] = typeof(int),
                ["Tutar"] = typeof(decimal),
                ["OdemeTarihi"] = typeof(DateTime)
            });
        }

        public DataTable IstasyonDolulukRaporu()
        {
            using var baglanti = BaglantiAc();
            string oran = Sqlite
                ? "ROUND(COUNT(t.TasitID) * 100.0 / i.Kapasite, 1)"
                : "CAST(COUNT(t.TasitID) * 100.0 / i.Kapasite AS DECIMAL(5,1))";
            using var komut = Komut(baglanti, $@"SELECT i.Ad AS [İstasyon], i.Kapasite AS [Kapasite],
                                                        COUNT(t.TasitID) AS [Araç Sayısı],
                                                        COALESCE(SUM(CASE WHEN t.Durum = @Musait THEN 1 ELSE 0 END), 0) AS [Müsait],
                                                        COALESCE(SUM(CASE WHEN t.Durum = @Bakimda THEN 1 ELSE 0 END), 0) AS [Bakımda],
                                                        {oran} AS [Doluluk %]
                                                 FROM Istasyonlar i
                                                 LEFT JOIN Tasitlar t ON t.IstasyonID = i.IstasyonID
                                                 GROUP BY i.IstasyonID, i.Ad, i.Kapasite
                                                 ORDER BY [Doluluk %] DESC;");
            P(komut, "@Musait", TasitDurumu.Musait);
            P(komut, "@Bakimda", TasitDurumu.Bakimda);
            return TabloYukle(komut, new Dictionary<string, Type>
            {
                ["Kapasite"] = typeof(int),
                ["Araç Sayısı"] = typeof(int),
                ["Müsait"] = typeof(int),
                ["Bakımda"] = typeof(int),
                ["Doluluk %"] = typeof(decimal)
            });
        }

        /// <summary>İstasyon bazlı gelir (biten yolculukların başlangıç istasyonuna göre) ve kullanım yoğunluğu.</summary>
        public List<IstasyonGelirOzeti> IstasyonGelirRaporu()
        {
            using var baglanti = BaglantiAc();
            using var komut = Komut(baglanti, @"SELECT i.IstasyonID, i.Ad, i.Kapasite,
                                                       COALESCE(y.Adet, 0), COALESCE(y.Gelir, 0), COALESCE(y.Dakika, 0),
                                                       COALESCE(a.Arac, 0), COALESCE(a.Musait, 0)
                                                FROM Istasyonlar i
                                                LEFT JOIN (SELECT BaslangicIstasyonID AS IstasyonID, COUNT(*) AS Adet,
                                                                  SUM(Ucret) AS Gelir, SUM(SureDakika) AS Dakika
                                                           FROM Yolculuklar WHERE BitisZamani IS NOT NULL
                                                           GROUP BY BaslangicIstasyonID) y ON y.IstasyonID = i.IstasyonID
                                                LEFT JOIN (SELECT IstasyonID, COUNT(*) AS Arac,
                                                                  SUM(CASE WHEN Durum = @Musait THEN 1 ELSE 0 END) AS Musait
                                                           FROM Tasitlar WHERE IstasyonID IS NOT NULL
                                                           GROUP BY IstasyonID) a ON a.IstasyonID = i.IstasyonID
                                                ORDER BY i.Ad;");
            P(komut, "@Musait", TasitDurumu.Musait);
            using var r = komut.ExecuteReader();
            var liste = new List<IstasyonGelirOzeti>();
            while (r.Read())
            {
                liste.Add(new IstasyonGelirOzeti(
                    Tamsayi(r.GetValue(0)), r.GetString(1), Tamsayi(r.GetValue(2)),
                    Tamsayi(r.GetValue(3)), new Para(Ondalik(r, 4)), Tamsayi(r.GetValue(5)),
                    Tamsayi(r.GetValue(6)), Tamsayi(r.GetValue(7))));
            }
            return liste;
        }

        // ===================== OKUYUCULAR =====================

        private static Kullanici KullaniciOku(DbDataReader r) => new(
            Tamsayi(r.GetValue(r.GetOrdinal("KullaniciID"))),
            r.GetString(r.GetOrdinal("Ad")),
            r.GetString(r.GetOrdinal("Soyad")),
            r.GetString(r.GetOrdinal("Email")),
            r.IsDBNull(r.GetOrdinal("Telefon")) ? null : r.GetString(r.GetOrdinal("Telefon")),
            Ondalik(r, r.GetOrdinal("Bakiye")),
            Tarih(r, r.GetOrdinal("KayitTarihi")));

        private static Istasyon IstasyonOku(DbDataReader r) => new(
            Tamsayi(r.GetValue(r.GetOrdinal("IstasyonID"))),
            r.GetString(r.GetOrdinal("Ad")),
            r.IsDBNull(r.GetOrdinal("Adres")) ? null : r.GetString(r.GetOrdinal("Adres")),
            Ondalik(r, r.GetOrdinal("Enlem")),
            Ondalik(r, r.GetOrdinal("Boylam")),
            Tamsayi(r.GetValue(r.GetOrdinal("Kapasite"))));

        private static Tasit TasitOku(DbDataReader r)
        {
            int id = Tamsayi(r.GetValue(r.GetOrdinal("TasitID")));
            string kod = r.GetString(r.GetOrdinal("Kod"));
            string tip = r.GetString(r.GetOrdinal("Tip"));
            int bataryaSira = r.GetOrdinal("BataryaYuzdesi");
            double batarya = r.IsDBNull(bataryaSira) ? 0 : (double)Ondalik(r, bataryaSira);
            var durum = Enum.Parse<TasitDurumu>(r.GetString(r.GetOrdinal("Durum")));
            int istasyonSira = r.GetOrdinal("IstasyonID");
            int? istasyonId = r.IsDBNull(istasyonSira) ? null : Tamsayi(r.GetValue(istasyonSira));

            Tasit tasit = tip switch
            {
                "Bisiklet" => new Bisiklet(kod, durum, istasyonId),
                "Scooter" => new Scooter(kod, batarya, durum, istasyonId),
                "ElektrikliBisiklet" => new ElektrikliBisiklet(kod, batarya, durum, istasyonId),
                _ => throw new InvalidOperationException($"Bilinmeyen taşıt tipi: {tip}")
            };
            tasit.Id = id;
            return tasit;
        }
    }

    /// <summary>Filo Yönetimi istasyon özet kartı verisi.</summary>
    public sealed record IstasyonGelirOzeti(
        int IstasyonId, string Ad, int Kapasite, int YolculukSayisi, Para Gelir, int ToplamDakika, int AracSayisi, int MusaitArac)
    {
        public double DolulukYuzdesi => Kapasite == 0 ? 0 : AracSayisi * 100.0 / Kapasite;
    }
}
