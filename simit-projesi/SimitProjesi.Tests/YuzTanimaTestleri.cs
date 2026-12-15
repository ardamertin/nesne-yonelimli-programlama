using OpenCvSharp;
using SimitProjesi.Services;
using Xunit;

namespace SimitProjesi.Tests
{
    /// <summary>Face ID eşik ve karar mantığı — kamera gerektirmez.</summary>
    public class YuzDogrulayiciTestleri
    {
        private const int Uye = 7;

        [Theory]
        [InlineData(0.0, true)]
        [InlineData(45.5, true)]
        [InlineData(YuzDogrulayici.GuvenEsigi, true)]          // eşik dahil
        [InlineData(YuzDogrulayici.GuvenEsigi + 0.01, false)]
        [InlineData(150.0, false)]
        [InlineData(-1.0, false)]
        [InlineData(double.NaN, false)]
        [InlineData(double.PositiveInfinity, false)]
        [InlineData(double.MaxValue, false)]                    // LBPH "tanınmadı" değeri
        public void Esik_mesafeye_gore_karar_verir(double mesafe, bool beklenen)
        {
            Assert.Equal(beklenen, YuzDogrulayici.Eslesir(Uye, Uye, mesafe));
        }

        [Fact]
        public void Yanlis_etiket_dusuk_mesafede_bile_eslesmez()
        {
            Assert.False(YuzDogrulayici.Eslesir(Uye, 8, 10));
            Assert.False(YuzDogrulayici.Eslesir(Uye, -1, 10));
        }

        [Fact]
        public void Kural_sabitleri_15_karede_8_esik_80()
        {
            Assert.Equal(80.0, YuzDogrulayici.GuvenEsigi);
            Assert.Equal(15, YuzDogrulayici.PencereBoyutu);
            Assert.Equal(8, YuzDogrulayici.GerekliEslesme);
        }

        [Fact]
        public void Art_arda_8_eslesmede_onaylanir()
        {
            var d = new YuzDogrulayici(Uye);
            for (int i = 1; i < YuzDogrulayici.GerekliEslesme; i++)
                Assert.Equal(YuzKarari.Bekleniyor, d.KareIsle(Uye, 40));
            Assert.Equal(YuzKarari.Onaylandi, d.KareIsle(Uye, 40));
        }

        [Fact]
        public void Aralikli_eslesmeler_de_onaylanir_art_arda_sart_yok()
        {
            // eşleşen / eşleşmeyen sırayla: 15 karede 8 eşleşme → 15. karede onay
            var d = new YuzDogrulayici(Uye);
            YuzKarari karar = YuzKarari.Bekleniyor;
            for (int i = 0; i < YuzDogrulayici.PencereBoyutu; i++)
                karar = d.KareIsle(Uye, i % 2 == 0 ? 40 : 120);
            Assert.Equal(8, d.PenceredekiEslesme);
            Assert.Equal(YuzKarari.Onaylandi, karar);
        }

        [Fact]
        public void Pencerede_7_eslesme_onay_icin_yetmez()
        {
            var d = new YuzDogrulayici(Uye);
            for (int i = 0; i < 7; i++) d.KareIsle(Uye, 40);
            for (int i = 0; i < 8; i++) d.KareIsle(Uye, 120);
            Assert.Equal(7, d.PenceredekiEslesme);
            Assert.Equal(YuzKarari.Bekleniyor, d.Karar);
        }

        [Fact]
        public void Pencereden_cikan_eski_eslesmeler_sayilmaz()
        {
            var d = new YuzDogrulayici(Uye);
            for (int i = 0; i < 7; i++) d.KareIsle(Uye, 40);     // 7 eşleşme
            for (int i = 0; i < 15; i++) d.KareIsle(Uye, 120);   // pencereyi tamamen doldurur
            Assert.Equal(0, d.PenceredekiEslesme);
            Assert.Equal(YuzKarari.Bekleniyor, d.Karar);
            Assert.Equal(22, d.IslenenKare);
        }

        [Fact]
        public void Baska_kisi_red_sinirinda_reddedilir_ve_karar_kalicidir()
        {
            var d = new YuzDogrulayici(Uye);
            for (int i = 1; i < YuzDogrulayici.RedKareSayisi; i++)
                Assert.Equal(YuzKarari.Bekleniyor, d.KareIsle(Uye, 110));
            Assert.Equal(YuzKarari.Reddedildi, d.KareIsle(Uye, 110));

            // Reddedildikten sonra eşleşen kareler kararı değiştirmez; yalnızca Sifirla değiştirir.
            for (int i = 0; i < YuzDogrulayici.GerekliEslesme; i++)
                Assert.Equal(YuzKarari.Reddedildi, d.KareIsle(Uye, 10));
            d.Sifirla();
            Assert.Equal(YuzKarari.Bekleniyor, d.Karar);
            Assert.Equal(0, d.IslenenKare);
        }

        [Fact]
        public void Mesafe_logu_satiri_ve_dosyasi()
        {
            string satir = YuzMesafeLogu.Satir(new DateTime(2026, 12, 15, 9, 5, 7, 123), 7, 54.321, true);
            Assert.Equal("2026-12-15 09:05:07.123;kullanici=7;mesafe=54.32;esik=80;eslesti", satir);
            Assert.EndsWith(";eslesmedi", YuzMesafeLogu.Satir(DateTime.Now, 7, 99, false));

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Assert.Equal(Path.Combine(localAppData, "SimitProjesi", "Logs", "yuz_mesafe.txt"), YuzMesafeLogu.VarsayilanYol);

            string gecici = Path.Combine(Path.GetTempPath(), "simit_mesafe_" + Guid.NewGuid().ToString("N"), "yuz_mesafe.txt");
            try
            {
                var log = new YuzMesafeLogu(gecici);
                Assert.True(log.Yaz(DateTime.Now, 7, 42, true));
                Assert.True(log.Yaz(DateTime.Now, 7, 88, false));
                string[] satirlar = File.ReadAllLines(gecici);
                Assert.Equal(2, satirlar.Length);
                Assert.Contains("mesafe=42.00", satirlar[0]);
            }
            finally
            {
                Directory.Delete(Path.GetDirectoryName(gecici)!, recursive: true);
            }
        }

        [Fact]
        public void Gecersiz_kullanici_id_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new YuzDogrulayici(0));
        }
    }

    /// <summary>Yüz deposu: kayıt yeri ve LBPH kaydet/yükle (sentetik görüntü, kamera yok).</summary>
    public sealed class YuzDeposuTestleri : IDisposable
    {
        private readonly string _kok = Path.Combine(Path.GetTempPath(), "simit_yuz_test_" + Guid.NewGuid().ToString("N"));

        [Fact]
        public void Varsayilan_konum_LocalAppData_altindadir()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Assert.StartsWith(Path.Combine(localAppData, "SimitProjesi"), YuzDeposu.VarsayilanKok, StringComparison.OrdinalIgnoreCase);
            Assert.StartsWith(YuzDeposu.VarsayilanKok, new YuzDeposu().ModelYolu(3), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Kayit_yokken_KayitVarMi_false_ve_Yukle_null()
        {
            var depo = new YuzDeposu(_kok);
            Assert.False(depo.KayitVarMi(5));
            Assert.Null(depo.Yukle(5));
        }

        [Fact]
        public void Eksik_kare_ile_kayit_ArgumentException()
        {
            var depo = new YuzDeposu(_kok);
            var kareler = Kareler(YuzDeposu.KayitKareSayisi - 1, desen: true);
            try
            {
                Assert.Throws<ArgumentException>(() => depo.Kaydet(5, kareler));
                Assert.False(depo.KayitVarMi(5));
            }
            finally
            {
                foreach (Mat m in kareler) m.Dispose();
            }
        }

        [Fact]
        public void Kaydedilen_model_yuklenir_benzer_kabul_farkli_reddedilir()
        {
            var depo = new YuzDeposu(_kok);
            var kareler = Kareler(YuzDeposu.KayitKareSayisi, desen: true);
            try
            {
                depo.Kaydet(5, kareler);
            }
            finally
            {
                foreach (Mat m in kareler) m.Dispose();
            }

            Assert.True(depo.KayitVarMi(5));
            Assert.Equal(YuzDeposu.KayitKareSayisi,
                Directory.GetFiles(depo.KullaniciKlasoru(5), "yuz_*.png").Length);

            using var tanici = depo.Yukle(5);
            Assert.NotNull(tanici);

            using var ayni = Kare(tohum: 999, desen: true);
            using var farkli = Kare(tohum: 998, desen: false);
            tanici!.Predict(ayni, out int e1, out double m1);
            tanici.Predict(farkli, out _, out double m2);

            Assert.Equal(5, e1);
            Assert.True(m1 < m2, $"benzer {m1} < farklı {m2} olmalı");

            depo.Sil(5);
            Assert.False(depo.KayitVarMi(5));
        }

        [Fact]
        public void Surum_dosyasi_olmayan_eski_model_uyumsuz_sayilir_ve_yuklenmez()
        {
            var depo = new YuzDeposu(_kok);
            Assert.Equal(YuzKayitDurumu.Yok, depo.KayitDurumu(5));

            // Önceki sürümün bıraktığı gibi: model var, ön işlem sürüm dosyası yok.
            Directory.CreateDirectory(depo.KullaniciKlasoru(5));
            File.WriteAllText(depo.ModelYolu(5), "%YAML:1.0\n");
            Assert.Equal(YuzKayitDurumu.Uyumsuz, depo.KayitDurumu(5));
            Assert.False(depo.KayitVarMi(5));
            Assert.Null(depo.Yukle(5));

            // Farklı ön işlem sürümü de uyumsuz.
            File.WriteAllText(Path.Combine(depo.KullaniciKlasoru(5), "on_islem.txt"), "v1;eski");
            Assert.Equal(YuzKayitDurumu.Uyumsuz, depo.KayitDurumu(5));
        }

        [Fact]
        public void Yeniden_kayit_uyumsuz_kaydi_gecerli_yapar()
        {
            var depo = new YuzDeposu(_kok);
            Directory.CreateDirectory(depo.KullaniciKlasoru(5));
            File.WriteAllText(depo.ModelYolu(5), "%YAML:1.0\n");
            var kareler = Kareler(YuzDeposu.KayitKareSayisi, desen: true);
            try
            {
                depo.Kaydet(5, kareler);
            }
            finally
            {
                foreach (Mat m in kareler) m.Dispose();
            }
            Assert.Equal(YuzKayitDurumu.Gecerli, depo.KayitDurumu(5));
            Assert.Equal(30, YuzDeposu.KayitKareSayisi);
        }

        [Fact]
        public void On_islem_gri_100x100_ve_histogram_esitlenmis()
        {
            // Renkli, düşük kontrastlı (90-110 arası) bir kare: çıktı gri, 100x100 ve tam aralığa yayılmış olmalı.
            using var kaynak = new Mat(240, 320, MatType.CV_8UC1);
            var bayt = new byte[240 * 320];
            var rnd = new Random(3);
            for (int i = 0; i < bayt.Length; i++) bayt[i] = (byte)rnd.Next(90, 111);
            kaynak.SetArray(bayt);
            using var renkli = new Mat();
            Cv2.CvtColor(kaynak, renkli, ColorConversionCodes.GRAY2BGR);

            using Mat yuz = YuzDeposu.YuzuHazirla(renkli, new Rect(50, 40, 160, 160));
            Assert.Equal(1, yuz.Channels());
            Assert.Equal(YuzDeposu.YuzKenari, yuz.Width);
            Assert.Equal(YuzDeposu.YuzKenari, yuz.Height);
            Cv2.MinMaxLoc(yuz, out double enAz, out double enCok);
            Assert.True(enAz < 20 && enCok > 235, $"EqualizeHist sonrası aralık {enAz}-{enCok}");

            // Aynı gri girdi → kayıt ve doğrulamada aynı çıktı (aynı fonksiyon).
            using var gri = new Mat();
            Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
            using Mat yuz2 = YuzDeposu.YuzuHazirla(gri, new Rect(50, 40, 160, 160));
            Assert.Equal(0, Cv2.Norm(yuz, yuz2, NormTypes.L1));
        }

        [Fact]
        public void Hazirlanmamis_kare_ile_kayit_reddedilir()
        {
            var depo = new YuzDeposu(_kok);
            var kareler = Enumerable.Range(0, YuzDeposu.KayitKareSayisi)
                .Select(_ => new Mat(120, 120, MatType.CV_8UC1, new Scalar(128))).ToList();
            try
            {
                Assert.Throws<ArgumentException>(() => depo.Kaydet(5, kareler));
            }
            finally
            {
                foreach (Mat m in kareler) m.Dispose();
            }
        }

        private static List<Mat> Kareler(int adet, bool desen) =>
            Enumerable.Range(0, adet).Select(i => Kare(i, desen)).ToList();

        /// <summary>Gürültü + (isteğe bağlı) sabit bir "yüz" deseni içeren gri 100x100 görüntü.</summary>
        private static Mat Kare(int tohum, bool desen)
        {
            var m = new Mat(YuzDeposu.YuzKenari, YuzDeposu.YuzKenari, MatType.CV_8UC1);
            var gurultu = new byte[YuzDeposu.YuzKenari * YuzDeposu.YuzKenari];
            new Random(tohum).NextBytes(gurultu);
            m.SetArray(gurultu);
            if (desen)
            {
                Cv2.Circle(m, new OpenCvSharp.Point(30, 35), 10, new Scalar(255), -1);
                Cv2.Circle(m, new OpenCvSharp.Point(70, 35), 10, new Scalar(255), -1);
                Cv2.Rectangle(m, new Rect(30, 70, 40, 8), new Scalar(0), -1);
            }
            return m;
        }

        public void Dispose()
        {
            if (Directory.Exists(_kok)) Directory.Delete(_kok, recursive: true);
        }
    }
}
