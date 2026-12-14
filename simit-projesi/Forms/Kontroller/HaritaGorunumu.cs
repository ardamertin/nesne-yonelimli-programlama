using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Kontroller
{
    /// <summary>
    /// WebView2 + Leaflet.js ile koyu temalı canlı İstanbul haritası. İki modda çalışır:
    /// kiralama (araç pinleri, filtreler, yasaklı bölgeler, tarife rozeti) ve sürüş
    /// (hareket eden rota, HUD, geofence alarmı).
    /// C# → JS: <c>PostWebMessageAsJson</c>; JS → C#: <c>window.chrome.webview.postMessage</c>.
    /// </summary>
    internal sealed class HaritaGorunumu : Panel
    {
        private const string SanalAlanAdi = "simit.harita";
        private static readonly JsonSerializerOptions JsonAyar = new(JsonSerializerDefaults.Web);

        private readonly WebView2 _web = new() { Dock = DockStyle.Fill };
        private readonly HashSet<string> _bilinenKodlar = new(StringComparer.Ordinal);
        private readonly List<string> _bekleyenler = new();
        private bool _sayfaHazir;
        private bool _baslatildi;

        public HaritaGorunumu()
        {
            BackColor = Tema.Arkaplan;
            _web.DefaultBackgroundColor = Tema.Arkaplan;
            Controls.Add(_web);
        }

        public event EventHandler<string>? AracSecildi;
        public event EventHandler? SecimKaldirildi;
        public event EventHandler<string>? HaritaHatasi;
        public event EventHandler<SurusKonumu>? KonumAlindi;

        public bool Calisiyor { get; private set; } = true;

        protected override async void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (_baslatildi) return;
            _baslatildi = true;

            try
            {
                string veriKlasoru = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SimitProjesi", "WebView2");
                var ortam = await CoreWebView2Environment.CreateAsync(null, veriKlasoru);
                await _web.EnsureCoreWebView2Async(ortam);

                var ayar = _web.CoreWebView2.Settings;
                ayar.AreDefaultContextMenusEnabled = false;
                ayar.AreDevToolsEnabled = false;
                ayar.IsStatusBarEnabled = false;
                ayar.IsZoomControlEnabled = false;
                ayar.AreBrowserAcceleratorKeysEnabled = false;

                string klasor = Path.Combine(AppContext.BaseDirectory, "Assets", "Harita");
                _web.CoreWebView2.SetVirtualHostNameToFolderMapping(SanalAlanAdi, klasor, CoreWebView2HostResourceAccessKind.Deny);
                _web.CoreWebView2.WebMessageReceived += MesajAlindi;
                _web.CoreWebView2.NewWindowRequested += (_, a) => a.Handled = true;
                _web.CoreWebView2.Navigate($"https://{SanalAlanAdi}/harita.html");
            }
            catch (Exception ex) when (ex is WebView2RuntimeNotFoundException or COMException
                                           or InvalidOperationException or IOException or UnauthorizedAccessException)
            {
                Hata("Harita başlatılamadı (WebView2): " + ex.Message);
            }
        }

        // ===================== C# → JS =====================

        private void Gonder(object paket, bool sonuncuyuDegistir = false)
        {
            string json = JsonSerializer.Serialize(paket, JsonAyar);
            if (_sayfaHazir)
            {
                _web.CoreWebView2.PostWebMessageAsJson(json);
                return;
            }
            if (sonuncuyuDegistir) _bekleyenler.RemoveAll(j => j.StartsWith(json[..Math.Min(json.Length, 14)], StringComparison.Ordinal));
            _bekleyenler.Add(json);
        }

        private static string DakikaFiyati(Tasit t) =>
            KiralamaServisi.BirimDakikaUcreti(t).Tutar.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR")) + "₺/dk";

        private static object TarifeVerisi() => new { ad = Tarife.Ad(Tarife.Mod), carpan = Tarife.Carpan };

        private static object IstasyonVerisi(Istasyon i, IReadOnlyCollection<Tasit>? tasitlar) => new
        {
            id = i.Id,
            ad = i.Ad,
            enlem = (double)i.Enlem,
            boylam = (double)i.Boylam,
            kapasite = i.Kapasite,
            musait = tasitlar?.Count(t => t.IstasyonId == i.Id && t.MusaitMi) ?? 0
        };

        /// <summary>Kiralama modu: istasyon, araç, yasaklı bölge ve tarife verisini haritaya gönderir.</summary>
        public void VeriGonder(IEnumerable<Istasyon> istasyonlar, IReadOnlyCollection<Tasit> tasitlar)
        {
            _bilinenKodlar.Clear();
            foreach (Tasit t in tasitlar) _bilinenKodlar.Add(t.Kod);

            Gonder(new
            {
                tip = "veri",
                palet = Tema.WebPaleti(),
                tarife = TarifeVerisi(),
                bolgeler = GeofenceServisi.HaritaVerisi(),
                istasyonlar = istasyonlar.Select(i => IstasyonVerisi(i, tasitlar)),
                araclar = tasitlar.Select(t => new
                {
                    kod = t.Kod,
                    tip = t.Tip,
                    turAdi = Tema.TurAdi(t.Tip),
                    istasyonId = t.IstasyonId,
                    bataryaVar = t.BataryaVarMi,
                    batarya = t.BataryaVarMi ? Math.Round(t.BataryaYuzdesi, 1) : 0,
                    musait = t.MusaitMi,
                    kritik = KiralamaServisi.KritikBatarya(t),
                    fiyat = DakikaFiyati(t)
                })
            }, sonuncuyuDegistir: true);
        }

        /// <summary>Sürüş modu: başlangıç istasyonundan canlı rota simülasyonunu başlatır.</summary>
        public void SurusBaslat(Yolculuk yolculuk, IEnumerable<Istasyon> istasyonlar)
        {
            ArgumentNullException.ThrowIfNull(yolculuk);
            _bekleyenler.Clear();
            Gonder(new
            {
                tip = "surusBaslat",
                palet = Tema.WebPaleti(),
                bolgeler = GeofenceServisi.HaritaVerisi(),
                istasyonlar = istasyonlar.Select(i => IstasyonVerisi(i, null)),
                arac = new { kod = yolculuk.Tasit.Kod, tip = yolculuk.Tasit.Tip, turAdi = Tema.TurAdi(yolculuk.Tasit.Tip) },
                baslangic = new { enlem = (double)yolculuk.BaslangicIstasyonu.Enlem, boylam = (double)yolculuk.BaslangicIstasyonu.Boylam }
            });
        }

        public void HudGonder(string sure, string tutar, bool bataryaVar, double batarya, string? bolge)
        {
            if (!_sayfaHazir) return;
            Gonder(new { tip = "hud", sure, tutar, bataryaVar, batarya = Math.Round(batarya, 1), bolge });
        }

        public void UyariGoster(string mesaj)
        {
            if (_sayfaHazir) Gonder(new { tip = "uyari", mesaj });
        }

        public void SurusBitir()
        {
            _bekleyenler.Clear();
            if (_sayfaHazir) Gonder(new { tip = "surusBitti" });
        }

        public void SecimiTemizle()
        {
            if (_sayfaHazir) Gonder(new { tip = "secimTemizle" });
        }

        /// <summary>Sayfa görünür olduğunda / boyut değiştiğinde haritanın yeniden sığdırılmasını ister.</summary>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            BoyutBildir();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            BoyutBildir();
        }

        private void BoyutBildir()
        {
            if (_sayfaHazir && Visible && Width > 0 && Height > 0)
                _web.CoreWebView2.PostWebMessageAsJson("{\"tip\":\"boyut\"}");
        }

        // ===================== JS → C# =====================

        private void MesajAlindi(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            JsonElement kok;
            string? tip;
            try
            {
                using var belge = JsonDocument.Parse(e.WebMessageAsJson);
                kok = belge.RootElement.Clone();
                if (kok.ValueKind != JsonValueKind.Object || !kok.TryGetProperty("tip", out var tipOge)) return;
                tip = tipOge.GetString();
            }
            catch (JsonException)
            {
                return;
            }

            string? Metin(string ad) => kok.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            double Sayi(string ad) => kok.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : double.NaN;

            switch (tip)
            {
                case "hazir":
                    _sayfaHazir = true;
                    foreach (string json in _bekleyenler) _web.CoreWebView2.PostWebMessageAsJson(json);
                    _bekleyenler.Clear();
                    BoyutBildir();
                    break;
                case "aracSecildi" when Metin("kod") is { } kod && _bilinenKodlar.Contains(kod):
                    AracSecildi?.Invoke(this, kod);
                    break;
                case "secimKaldirildi":
                    SecimKaldirildi?.Invoke(this, EventArgs.Empty);
                    break;
                case "konum":
                    double enlem = Sayi("enlem"), boylam = Sayi("boylam");
                    if (double.IsFinite(enlem) && double.IsFinite(boylam) && Math.Abs(enlem) <= 90 && Math.Abs(boylam) <= 180)
                        KonumAlindi?.Invoke(this, new SurusKonumu(enlem, boylam,
                            double.IsFinite(Sayi("hiz")) ? Sayi("hiz") : 0, double.IsFinite(Sayi("mesafe")) ? Sayi("mesafe") : 0));
                    break;
                case "hata":
                    Hata(Metin("mesaj") ?? "Harita yüklenemedi.");
                    break;
            }
        }

        private void Hata(string mesaj)
        {
            Calisiyor = false;
            HaritaHatasi?.Invoke(this, mesaj);
        }
    }
}
