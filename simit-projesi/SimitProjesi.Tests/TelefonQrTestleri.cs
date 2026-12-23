using System.Net;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Tests
{
    /// <summary>Kalıcı QR imzası, URL üretimi, QR paketi ve telefon sunucusu uç noktaları.</summary>
    public sealed class TelefonQrTestleri : TarifeSifirlayan
    {
        private static readonly Dictionary<string, string> Palet = new() { ["mor"] = "#9D4EDD" };

        // ---------- İmza ----------

        [Fact]
        public void KaliciImza_ZamandanBagimsiz_VeDogrulanir()
        {
            string a = QrKodServisi.KaliciImza("SMT-S001");
            Assert.Equal(a, QrKodServisi.KaliciImza("SMT-S001"));
            Assert.Equal(16, a.Length);
            Assert.True(QrKodServisi.KaliciImzaDogrula("SMT-S001", a));
            Assert.True(QrKodServisi.KaliciImzaDogrula("SMT-S001", a.ToLowerInvariant()));
        }

        [Fact]
        public void KaliciImza_BaskaAracVeyaBozukImza_Reddedilir()
        {
            string a = QrKodServisi.KaliciImza("SMT-S001");
            Assert.NotEqual(a, QrKodServisi.KaliciImza("SMT-S002"));
            Assert.False(QrKodServisi.KaliciImzaDogrula("SMT-S002", a));
            Assert.False(QrKodServisi.KaliciImzaDogrula("SMT-S001", "0000000000000000"));
            Assert.False(QrKodServisi.KaliciImzaDogrula("SMT-S001", null));
            Assert.False(QrKodServisi.KaliciImzaDogrula(null, a));
            Assert.Throws<ArgumentException>(() => QrKodServisi.KaliciImza(" "));
        }

        // ---------- URL ----------

        [Fact]
        public void TelefonUrl_IpPortKodVeImzaIcerir()
        {
            string url = QrKodServisi.TelefonUrl("192.168.1.20", "SMT-S001");
            Assert.Equal($"http://192.168.1.20:5080/a/SMT-S001?s={QrKodServisi.KaliciImza("SMT-S001")}", url);
            Assert.Throws<ArgumentException>(() => QrKodServisi.TelefonUrl("", "SMT-S001"));
        }

        [Fact]
        public void QrPaketi_HerAracIcinPngVeTekHtmlYazar()
        {
            using var db = new GeciciSqliteVeritabani();
            string klasor = Path.Combine(Path.GetTempPath(), $"simit_qr_{Guid.NewGuid():N}");
            try
            {
                var tasitlar = db.Db.TasitlariGetir();
                QrPaketiSonucu s = QrPaketiServisi.Olustur(tasitlar, "10.0.0.5", klasor);

                Assert.Equal(tasitlar.Count, s.PngYollari.Count);
                Assert.All(s.PngYollari, p => Assert.True(new FileInfo(p).Length > 100));
                string html = File.ReadAllText(s.HtmlYolu);
                Assert.All(tasitlar, t => Assert.Contains(t.Kod, html));
                Assert.Contains("http://10.0.0.5:5080", html);
            }
            finally
            {
                if (Directory.Exists(klasor)) Directory.Delete(klasor, recursive: true);
            }
        }

        // ---------- Uç noktalar ----------

        private sealed class Ortam : IAsyncDisposable
        {
            public GeciciSqliteVeritabani Db { get; } = new();
            public TelefonSunucusu Sunucu { get; }
            public HttpClient Http { get; } = new();
            public HashSet<string> MusaitDegil { get; } = new();
            public List<string> Istekler { get; } = new();

            public Ortam()
            {
                Sunucu = new TelefonSunucusu(kod =>
                {
                    Tasit? t = Db.Db.TasitlariGetir().FirstOrDefault(x => x.Kod == kod);
                    if (t is not null && MusaitDegil.Contains(kod)) t.Durum = TasitDurumu.Bakimda;
                    return t;
                }, Palet, "http://127.0.0.1:0");
                Sunucu.KiralamaIstendi += (_, kod) => Istekler.Add(kod);
            }

            public async Task<Ortam> Baslat()
            {
                await Sunucu.BaslatAsync();
                Http.BaseAddress = new Uri(Sunucu.DinlenenAdres!);
                return this;
            }

            public string MusaitKod() => Db.Db.TasitlariGetir().First(t => t.MusaitMi).Kod;

            public async ValueTask DisposeAsync()
            {
                Http.Dispose();
                await Sunucu.DisposeAsync();
                Db.Dispose();
            }
        }

        private static string Yol(string kod, string? imza = null, string ek = "") =>
            $"/a/{Uri.EscapeDataString(kod)}{ek}?s={imza ?? QrKodServisi.KaliciImza(kod)}";

        [Fact]
        public async Task Get_GecerliImza_200VeKiralaButonu()
        {
            await using var o = await new Ortam().Baslat();
            string kod = o.MusaitKod();

            var yanit = await o.Http.GetAsync(Yol(kod));
            string html = await yanit.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
            Assert.Contains(kod, html);
            Assert.Contains("Kirala</button>", html);
            Assert.Contains("Dakika ücreti", html);
        }

        [Fact]
        public async Task Get_YanlisImza_403()
        {
            await using var o = await new Ortam().Baslat();
            var yanit = await o.Http.GetAsync(Yol(o.MusaitKod(), "DEADBEEFDEADBEEF"));
            Assert.Equal(HttpStatusCode.Forbidden, yanit.StatusCode);
        }

        [Fact]
        public async Task Get_OlmayanArac_404()
        {
            await using var o = await new Ortam().Baslat();
            var yanit = await o.Http.GetAsync(Yol("SMT-YOK-999"));
            Assert.Equal(HttpStatusCode.NotFound, yanit.StatusCode);
        }

        [Fact]
        public async Task Get_MusaitOlmayanArac_MesajVarButonYok()
        {
            await using var o = await new Ortam().Baslat();
            string kod = o.MusaitKod();
            o.MusaitDegil.Add(kod);

            var yanit = await o.Http.GetAsync(Yol(kod));
            string html = await yanit.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
            Assert.Contains("kiralanamaz", html);
            Assert.DoesNotContain("<button", html);
        }

        [Fact]
        public async Task Post_Kirala_OlayYayinlarVeFaceIdBekleniyorSayfasi()
        {
            await using var o = await new Ortam().Baslat();
            string kod = o.MusaitKod();

            var yanit = await o.Http.PostAsync(Yol(kod, ek: "/kirala"), content: null);
            string html = await yanit.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
            Assert.Contains("Kilidi açmak için bilgisayarda Face ID bekleniyor", html);
            Assert.Equal(new[] { kod }, o.Istekler);
        }

        [Fact]
        public async Task Post_YanlisImzaVeyaMusaitDegil_OlayYok()
        {
            await using var o = await new Ortam().Baslat();
            string kod = o.MusaitKod();

            var yanlis = await o.Http.PostAsync(Yol(kod, "DEADBEEFDEADBEEF", "/kirala"), content: null);
            o.MusaitDegil.Add(kod);
            var musaitDegil = await o.Http.PostAsync(Yol(kod, ek: "/kirala"), content: null);

            Assert.Equal(HttpStatusCode.Forbidden, yanlis.StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, musaitDegil.StatusCode);
            Assert.Empty(o.Istekler);
        }
    }
}
