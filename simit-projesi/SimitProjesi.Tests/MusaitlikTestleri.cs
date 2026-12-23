using SimitProjesi.Models;

namespace SimitProjesi.Tests
{
    public class MusaitlikTestleri
    {
        private static Kullanici Uye() => new(1, "Test", "Üye", "test@example.test", null, 100m, DateTime.Today);
        private static Istasyon Ist() => new(1, "Test İstasyon", null, 41.0m, 29.0m, 10);

        [Theory]
        [InlineData(14.99)]
        [InlineData(8.5)]
        [InlineData(0)]
        public void DusukBataryaliAracla_YolculukBaslatilamaz(double batarya)
        {
            var scooter = new Scooter("SMT-T01", batarya);

            Assert.False(scooter.MusaitMi);
            var ex = Assert.Throws<AracMusaitDegilException>(() => new Yolculuk(Uye(), scooter, Ist()));
            Assert.Contains("SMT-T01", ex.Message);
        }

        [Fact]
        public void EsikteBatarya_Musaittir()
        {
            Assert.True(new ElektrikliBisiklet("E", 15.0).MusaitMi);
            Assert.True(new Bisiklet("B").MusaitMi);                         // bataryasız
            Assert.False(new Bisiklet("B", TasitDurumu.Bakimda).MusaitMi);   // durum
        }

        [Fact]
        public void GecersizBatarya_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Scooter("S", 101));
        }

        [Fact]
        public void TurAdi_TekKaynak_EBisiklet()
        {
            Assert.Equal("E-Bisiklet", new ElektrikliBisiklet("E").TurAdi);
            Assert.Equal("E-Bisiklet", Tasit.GorunenAd("ElektrikliBisiklet"));
            Assert.Equal("ElektrikliBisiklet", new ElektrikliBisiklet("E").Tip);   // DB değeri değişmez
        }
    }
}
