using SimitProjesi.Models;

namespace SimitProjesi.Tests
{
    public class ParaSureOperatorTestleri
    {
        [Fact]
        public void Para_Toplama_Cikarma()
        {
            Assert.Equal(new Para(7.75m), new Para(5.00m) + new Para(2.75m));
            Assert.Equal(new Para(2.25m), new Para(5.00m) - new Para(2.75m));
        }

        [Fact]
        public void Para_DecimalIleCarpma_IkiYonde()
        {
            Assert.Equal(new Para(6.00m), new Para(4.00m) * 1.5m);
            Assert.Equal(new Para(6.00m), 1.5m * new Para(4.00m));
        }

        [Fact]
        public void Para_SureIleCarpma()
        {
            Assert.Equal(new Para(32.50m), new Para(3.25m) * new Sure(10));
        }

        [Fact]
        public void Para_EsitlikOperatorleri()
        {
            Assert.True(new Para(1.10m) == new Para(1.1m));
            Assert.True(new Para(1.10m) != new Para(1.11m));
            Assert.False(new Para(1m) == null);
        }

        [Theory]
        [InlineData(4.875, 4.88)]   // orta nokta sıfırdan uzağa
        [InlineData(4.874, 4.87)]
        [InlineData(2.005, 2.01)]
        [InlineData(-1.005, -1.01)]
        public void Para_TekYerdeYuvarlar_AwayFromZero(decimal ham, decimal beklenen)
        {
            Assert.Equal(beklenen, new Para(ham).Tutar);
        }

        [Fact]
        public void Sure_Toplama_Cikarma()
        {
            Assert.Equal(new Sure(15), new Sure(10) + new Sure(5));
            Assert.Equal(new Sure(5), new Sure(10) - new Sure(5));
        }

        [Fact]
        public void Sure_NegatifSonuc_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Sure(3) - new Sure(5));
            Assert.Throws<ArgumentException>(() => new Sure(-1));
        }

        [Fact]
        public void Sure_KarsilastirmaVeEsitlik()
        {
            Assert.True(new Sure(3) < new Sure(5));
            Assert.True(new Sure(5) > new Sure(3));
            Assert.True(new Sure(4) == new Sure(4));
            Assert.True(new Sure(4) != new Sure(5));
        }

        [Fact]
        public void Sure_Arasinda_YukariYuvarlarEnAzBirDakika()
        {
            var t0 = new DateTime(2026, 12, 14, 10, 0, 0);
            Assert.Equal(new Sure(1), Sure.Arasinda(t0, t0.AddSeconds(5)));
            Assert.Equal(new Sure(3), Sure.Arasinda(t0, t0.AddSeconds(133)));
        }
    }
}
