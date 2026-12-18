using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SimitProjesi.Models;

namespace SimitProjesi.Services
{
    /// <summary>
    /// Basılı QR'ı telefonla okutmak için küçük yerel web sunucusu (ASP.NET Core minimal API / Kestrel).
    /// Yalnızca uygulama açıkken çalışır; aynı Wi-Fi'deki telefon <c>http://&lt;IP&gt;:5080/a/&lt;kod&gt;?s=&lt;imza&gt;</c> açar.
    /// <list type="bullet">
    /// <item><c>GET /a/{kod}?s=</c> → araç bilgisi + "Kirala" butonu (imza yanlış 403, araç yok 404, müsait değil → buton yok).</item>
    /// <item><c>POST /a/{kod}/kirala?s=</c> → <see cref="KiralamaIstendi"/> olayı; bilgisayar Face ID ile devam eder.</item>
    /// </list>
    /// Demo kısıtı: telefondaki kullanıcı = uygulamadaki aktif üye (telefonda giriş yoktur).
    /// </summary>
    public sealed class TelefonSunucusu : IAsyncDisposable
    {
        public const string VarsayilanAdres = "http://0.0.0.0:5080";

        private readonly Func<string, Tasit?> _aracBul;
        private readonly IReadOnlyDictionary<string, string> _palet;
        private readonly string _adres;
        private WebApplication? _uygulama;

        /// <param name="aracBul">Araç koduyla güncel taşıtı getirir (Kestrel iş parçacığından çağrılır).</param>
        /// <param name="palet">Sayfa renkleri (CSS değişkeni olarak; Forms/Tema.WebPaleti).</param>
        /// <param name="adres">Dinlenecek adres; testlerde <c>http://127.0.0.1:0</c>.</param>
        public TelefonSunucusu(Func<string, Tasit?> aracBul, IReadOnlyDictionary<string, string> palet, string adres = VarsayilanAdres)
        {
            _aracBul = aracBul ?? throw new ArgumentNullException(nameof(aracBul));
            _palet = palet ?? throw new ArgumentNullException(nameof(palet));
            _adres = adres;
        }

        /// <summary>Telefondan "Kirala"ya basıldı (argüman: araç kodu). Kestrel iş parçacığında tetiklenir.</summary>
        public event EventHandler<string>? KiralamaIstendi;

        public bool Calisiyor => _uygulama is not null;

        /// <summary>Gerçekte dinlenen adres (port 0 verildiyse atanan port ile).</summary>
        public string? DinlenenAdres { get; private set; }

        public async Task BaslatAsync()
        {
            if (_uygulama is not null) return;

            var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions { ContentRootPath = AppContext.BaseDirectory });
            builder.Logging.ClearProviders();
            builder.WebHost.UseUrls(_adres);
            var uygulama = builder.Build();

            uygulama.MapGet("/", () => Results.Content(Sayfa("Simit", "<p>Bir aracın QR kodunu okutun.</p>"), "text/html; charset=utf-8"));
            uygulama.MapGet("/a/{kod}", (string kod, string? s) => AracSayfasi(kod, s));
            uygulama.MapPost("/a/{kod}/kirala", (string kod, string? s) => KiralaIstegi(kod, s));

            await uygulama.StartAsync().ConfigureAwait(false);
            DinlenenAdres = uygulama.Services.GetRequiredService<IServer>()
                .Features.Get<IServerAddressesFeature>()?.Addresses.FirstOrDefault();
            _uygulama = uygulama;
        }

        public async Task DurdurAsync()
        {
            var uygulama = _uygulama;
            _uygulama = null;
            DinlenenAdres = null;
            if (uygulama is null) return;
            await uygulama.StopAsync().ConfigureAwait(false);
            await uygulama.DisposeAsync().ConfigureAwait(false);
        }

        public ValueTask DisposeAsync() => new(DurdurAsync());

        // ===================== UÇ NOKTALAR =====================

        private IResult AracSayfasi(string kod, string? imza)
        {
            if (Kontrol(kod, imza, out Tasit? tasit) is IResult hata) return hata;
            var t = tasit!;
            string Enc(string x) => WebUtility.HtmlEncode(x);

            var govde = new StringBuilder();
            govde.Append($"<div class=\"kod\">{Enc(t.Kod)}</div><div class=\"tur\">{Enc(t.TurAdi)}</div><table>");
            govde.Append($"<tr><td>Batarya</td><td>{(t.BataryaVarMi ? $"%{t.BataryaYuzdesi:0}" : "—")}</td></tr>");
            govde.Append($"<tr><td>Dakika ücreti</td><td>{Enc(KiralamaServisi.BirimDakikaUcreti(t).ToString())}</td></tr>");
            govde.Append($"<tr><td>Açılış ücreti</td><td>{Enc(KiralamaServisi.AcilisUcreti(t).ToString())}</td></tr>");
            govde.Append($"<tr><td>Tarife</td><td>{Enc(Tarife.Ad(Tarife.Mod))} • {Tarife.Carpan:0.0}x</td></tr></table>");

            if (t.MusaitMi)
            {
                string eylem = $"/a/{Uri.EscapeDataString(t.Kod)}/kirala?s={Uri.EscapeDataString(imza!)}";
                govde.Append($"<form method=\"post\" action=\"{Enc(eylem)}\"><button type=\"submit\">Kirala</button></form>");
                govde.Append("<p class=\"soluk\">Kilit, bilgisayardaki aktif üyenin Face ID doğrulamasıyla açılır.</p>");
            }
            else
            {
                govde.Append("<p class=\"uyari\">Bu araç şu an kiralanamaz (kullanımda, bakımda veya bataryası düşük).</p>");
            }
            return Results.Content(Sayfa(t.Kod, govde.ToString()), "text/html; charset=utf-8");
        }

        private IResult KiralaIstegi(string kod, string? imza)
        {
            if (Kontrol(kod, imza, out Tasit? tasit) is IResult hata) return hata;
            if (!tasit!.MusaitMi)
                return Html(StatusCodes.Status409Conflict, tasit.Kod,
                    "<p class=\"uyari\">Bu araç şu an kiralanamaz.</p>");

            KiralamaIstendi?.Invoke(this, tasit.Kod);
            return Results.Content(Sayfa(tasit.Kod,
                $"<div class=\"kod\">{WebUtility.HtmlEncode(tasit.Kod)}</div>" +
                "<p class=\"bekle\">Kilidi açmak için bilgisayarda Face ID bekleniyor</p>" +
                "<p class=\"soluk\">Bilgisayardaki pencerede yüz doğrulamasını tamamlayın.</p>"),
                "text/html; charset=utf-8");
        }

        /// <summary>İmza → 403, araç yok → 404. Hata yoksa null döner ve taşıtı verir.</summary>
        private IResult? Kontrol(string kod, string? imza, out Tasit? tasit)
        {
            tasit = null;
            if (!QrKodServisi.KaliciImzaDogrula(kod, imza))
                return Html(StatusCodes.Status403Forbidden, "Geçersiz QR", "<p class=\"uyari\">QR imzası geçersiz.</p>");
            tasit = _aracBul(kod);
            if (tasit is null)
                return Html(StatusCodes.Status404NotFound, "Bulunamadı", "<p class=\"uyari\">Araç bulunamadı.</p>");
            return null;
        }

        private IResult Html(int durum, string baslik, string govde) =>
            Results.Content(Sayfa(baslik, govde), "text/html; charset=utf-8", Encoding.UTF8, durum);

        private string Sayfa(string baslik, string govde)
        {
            string P(string ad) => _palet.TryGetValue(ad, out var v) ? v : "inherit";
            return $$"""
                <!DOCTYPE html><html lang="tr"><head><meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <title>{{WebUtility.HtmlEncode(baslik)}} • Simit</title>
                <style>
                body{margin:0;padding:24px;font-family:"Segoe UI",system-ui,sans-serif;background:{{P("arkaplan")}};color:{{P("metin")}}}
                .kart{max-width:420px;margin:auto;background:{{P("kart")}};border:2px solid {{P("mor")}};border-radius:14px;padding:22px}
                .logo{color:{{P("mor")}};font-weight:700;font-size:22px;margin-bottom:12px}
                .kod{color:{{P("camgobegi")}};font-size:28px;font-weight:700}.tur{color:{{P("metinSoluk")}};margin-bottom:14px}
                table{width:100%;border-collapse:collapse}td{padding:8px 0;border-bottom:1px solid {{P("cizgi")}}}td:last-child{text-align:right}
                button{width:100%;margin-top:18px;padding:16px;font-size:18px;font-weight:700;border:0;border-radius:10px;background:{{P("mor")}};color:#fff}
                .uyari{color:{{P("kirmizi")}};font-weight:600}.bekle{color:{{P("camgobegi")}};font-size:20px;font-weight:600}.soluk{color:{{P("metinSoluk")}};font-size:14px}
                </style></head><body><div class="kart"><div class="logo">◉ SİMİT</div>{{govde}}</div></body></html>
                """;
        }

        // ===================== YEREL IP =====================

        /// <summary>
        /// Telefonun erişeceği yerel IPv4 adresi: açık, geri döngü olmayan, ağ geçidi olan arayüz tercih edilir.
        /// Bulunamazsa null.
        /// </summary>
        public static string? YerelIpBul()
        {
            try
            {
                var adaylar = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                                n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
                    .Select(n => (Ozellik: n.GetIPProperties(), Ag: n))
                    .SelectMany(x => x.Ozellik.UnicastAddresses
                        .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork &&
                                    !IPAddress.IsLoopback(a.Address) &&
                                    !a.Address.ToString().StartsWith("169.254.", StringComparison.Ordinal))
                        .Select(a => (Ip: a.Address.ToString(),
                                      GecitVar: x.Ozellik.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork &&
                                                                                    !g.Address.Equals(IPAddress.Any)))))
                    .OrderByDescending(a => a.GecitVar)
                    .ToList();
                return adaylar.Count == 0 ? null : adaylar[0].Ip;
            }
            catch (NetworkInformationException)
            {
                return null;
            }
        }
    }
}
