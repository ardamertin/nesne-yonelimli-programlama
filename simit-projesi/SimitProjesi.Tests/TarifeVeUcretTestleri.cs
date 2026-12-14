using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Tests
{
    public class TarifeVeUcretTestleri : TarifeSifirlayan
    {
        [Theory]
        [InlineData(TarifeModu.GeceIndirimi, 0.8)]
        [InlineData(TarifeModu.Normal, 1.0)]
        [InlineData(TarifeModu.YagmurluYogunSaat, 1.5)]
        public void TarifeCarpanlari(TarifeModu mod, decimal beklenen)
        {
            Assert.Equal(beklenen, Tarife.CarpanGetir(mod));
            Tarife.Mod = mod;
            Assert.Equal(beklenen, Tarife.Carpan);
            Assert.Equal(new Para(10m * beklenen), Tarife.Uygula(new Para(10m)));
        }

        [Fact]
        public void PolimorfikDakikaUcreti_UcAracTuru_NormalTarife()
        {
            List<Tasit> tasitlar = new()
            {
                new Bisiklet("B"),
                new Scooter("S"),
                new ElektrikliBisiklet("E")
            };
            var sure = new Sure(10);

            var ucretler = KiralamaServisi.UcretTablosu(tasitlar, sure).Select(x => x.Ucret.Tutar).ToList();

            Assert.Equal(new[] { 25.00m, 45.00m, 35.50m }, ucretler);  // 0+2.5×10, 5+4×10, 3+3.25×10
        }

        [Fact]
        public void PolimorfikDakikaUcreti_TasitReferansiUzerindenOverrideCagrilir()
        {
            Tasit t = new ElektrikliBisiklet("E");
            Assert.IsType<ElektrikliBisiklet>(t);
            Assert.IsAssignableFrom<Bisiklet>(t);                       // ElektrikliBisiklet : Bisiklet
            Assert.Equal(new Para(6.25m), t.DakikaUcretiHesapla(new Sure(1)));
            Assert.Equal(0.6 * 5, t.BataryaTuketimi(new Sure(5)), 6);
            Assert.Equal(0, new Bisiklet("B").BataryaTuketimi(new Sure(5)));
        }

        [Fact]
        public void GosterilenDakikaUcreti_YagmurluTarifede_4_88()
        {
            Tarife.Mod = TarifeModu.YagmurluYogunSaat;
            var e = new ElektrikliBisiklet("E");

            Assert.Equal(4.88m, KiralamaServisi.BirimDakikaUcreti(e).Tutar);   // 3,25 × 1,5 = 4,875 → 4,88
            Assert.Equal(4.50m, KiralamaServisi.AcilisUcreti(e).Tutar);        // 3,00 × 1,5
            Assert.Equal(6.00m, KiralamaServisi.BirimDakikaUcreti(new Scooter("S")).Tutar);
            Assert.Equal(3.75m, KiralamaServisi.BirimDakikaUcreti(new Bisiklet("B")).Tutar);
        }

        /// <summary>
        /// Tahsil edilen tutar değişmedi: DakikaUcretiHesapla her zaman
        /// round((açılış + dakika × süre) × çarpan, 2, AwayFromZero) — düzeltmeden önceki formülün aynısı.
        /// </summary>
        [Theory]
        [InlineData(TarifeModu.Normal)]
        [InlineData(TarifeModu.YagmurluYogunSaat)]
        [InlineData(TarifeModu.GeceIndirimi)]
        public void TahsilEdilenTutar_EskiFormulleAyni(TarifeModu mod)
        {
            Tarife.Mod = mod;
            decimal c = Tarife.CarpanGetir(mod);
            var turler = new (Tasit Tasit, decimal Acilis, decimal Dakika)[]
            {
                (new Bisiklet("B"), 0m, 2.50m),
                (new Scooter("S"), 5m, 4.00m),
                (new ElektrikliBisiklet("E"), 3m, 3.25m)
            };

            foreach (var (tasit, acilis, dakika) in turler)
                for (int dk = 1; dk <= 120; dk++)
                {
                    decimal beklenen = Math.Round((acilis + dakika * dk) * c, 2, MidpointRounding.AwayFromZero);
                    Assert.Equal(beklenen, tasit.DakikaUcretiHesapla(new Sure(dk)).Tutar);
                }
        }

        [Fact]
        public void TahsilEdilenTutar_OrnekDegerler()
        {
            var e = new ElektrikliBisiklet("E");
            Tarife.Mod = TarifeModu.YagmurluYogunSaat;
            Assert.Equal(9.38m, e.DakikaUcretiHesapla(new Sure(1)).Tutar);    // 6,25 × 1,5 = 9,375
            Assert.Equal(14.25m, e.DakikaUcretiHesapla(new Sure(2)).Tutar);   // 9,50 × 1,5
            Tarife.Mod = TarifeModu.GeceIndirimi;
            Assert.Equal(13.60m, new Scooter("S").DakikaUcretiHesapla(new Sure(3)).Tutar);  // 17 × 0,8
        }
    }
}
