using SimitProjesi.Services;

namespace SimitProjesi.Tests
{
    public class GeofenceServisiTestleri
    {
        // Kadıköy Sahil Yürüyüş Yolu poligonunun ortası.
        private const double IcEnlem = 40.98835, IcBoylam = 29.02405;

        [Fact]
        public void YasakliBolgeIcindekiNokta_BolgeyiBulur()
        {
            YasakliBolge? bolge = GeofenceServisi.Bul(IcEnlem, IcBoylam);

            Assert.NotNull(bolge);
            Assert.Equal("Kadıköy Sahil Yürüyüş Yolu", bolge!.Ad);
        }

        [Fact]
        public void YasakliBolgeDisindakiNokta_NullDoner()
        {
            // Kadıköy Rıhtım'ın kuzeyi, poligonun dışı.
            Assert.Null(GeofenceServisi.Bul(40.99500, 29.02300));
        }

        [Fact]
        public void HerBolgeninKoseOrtalamasi_KendiBolgesiIcindedir()
        {
            foreach (YasakliBolge b in GeofenceServisi.Bolgeler)
            {
                double enlem = b.Noktalar.Average(n => n.Enlem);
                double boylam = b.Noktalar.Average(n => n.Boylam);
                Assert.True(b.Icerir(enlem, boylam), b.Ad);
            }
        }

        [Fact]
        public void PoligonUcNoktadanAz_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new YasakliBolge("x", "y", (0, 0), (1, 1)));
        }
    }
}
