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
        public void Yeterli_ardisik_eslesmede_onaylanir()
        {
            var d = new YuzDogrulayici(Uye);
            for (int i = 1; i < YuzDogrulayici.GerekliArdisikEslesme; i++)
                Assert.Equal(YuzKarari.Bekleniyor, d.KareIsle(Uye, 40));
            Assert.Equal(YuzKarari.Onaylandi, d.KareIsle(Uye, 40));
        }

        [Fact]
        public void Eslesmeyen_kare_ardisik_sayaci_sifirlar()
        {
            var d = new YuzDogrulayici(Uye);
            for (int i = 1; i < YuzDogrulayici.GerekliArdisikEslesme; i++) d.KareIsle(Uye, 40);
            d.KareIsle(Uye, 120);
            Assert.Equal(0, d.ArdisikEslesme);
            Assert.Equal(YuzKarari.Bekleniyor, d.Karar);
        }

        [Fact]
        public void Baska_kisi_red_sinirinda_reddedilir_ve_karar_kalicidir()
        {
            var d = new YuzDogrulayici(Uye);
            for (int i = 1; i < YuzDogrulayici.RedSiniri; i++)
                Assert.Equal(YuzKarari.Bekleniyor, d.KareIsle(Uye, 110));
            Assert.Equal(YuzKarari.Reddedildi, d.KareIsle(Uye, 110));

            // Reddedildikten sonra eşleşen kareler kararı değiştirmez; yalnızca Sifirla değiştirir.
            for (int i = 0; i < YuzDogrulayici.GerekliArdisikEslesme; i++)
                Assert.Equal(YuzKarari.Reddedildi, d.KareIsle(Uye, 10));
            d.Sifirla();
            Assert.Equal(YuzKarari.Bekleniyor, d.Karar);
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
