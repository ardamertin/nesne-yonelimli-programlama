using System.Net;
using System.Text;
using QRCoder;
using SimitProjesi.Models;

namespace SimitProjesi.Services
{
    /// <summary>Basılı QR paketinin sonucu.</summary>
    public sealed record QrPaketiSonucu(string Klasor, string HtmlYolu, IReadOnlyList<string> PngYollari);

    /// <summary>
    /// Her araç için telefonla okunacak kalıcı QR (PNG) ve tek yazdırılabilir HTML sayfası üretir.
    /// QR içeriği: <see cref="QrKodServisi.TelefonUrl"/> (bilgisayarın yerel IP'si + 5080).
    /// </summary>
    public static class QrPaketiServisi
    {
        public const string HtmlDosyaAdi = "SimitQR_yazdir.html";

        /// <summary>Varsayılan hedef: Belgelerim\SimitQR.</summary>
        public static string VarsayilanKlasor() =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SimitQR");

        public static QrPaketiSonucu Olustur(IEnumerable<Tasit> tasitlar, string ip, string klasor, int port = QrKodServisi.TelefonPortu)
        {
            ArgumentNullException.ThrowIfNull(tasitlar);
            if (string.IsNullOrWhiteSpace(ip)) throw new ArgumentException("IP adresi boş olamaz.", nameof(ip));
            if (string.IsNullOrWhiteSpace(klasor)) throw new ArgumentException("Klasör boş olamaz.", nameof(klasor));

            Directory.CreateDirectory(klasor);
            var liste = tasitlar.OrderBy(t => t.Kod, StringComparer.Ordinal).ToList();
            var pngler = new List<string>();
            var html = new StringBuilder();
            string Enc(string x) => WebUtility.HtmlEncode(x);

            html.Append("""
                <!DOCTYPE html><html lang="tr"><head><meta charset="utf-8"><title>Simit • Araç QR Kodları</title>
                <style>
                body{font-family:"Segoe UI",sans-serif;margin:16px}
                h1{font-size:18px;margin:0 0 4px}p.not{font-size:12px;margin:0 0 12px}
                .izgara{display:grid;grid-template-columns:repeat(4,1fr);gap:10px}
                .etiket{border:1px dashed;border-radius:8px;padding:8px;text-align:center;break-inside:avoid}
                .etiket img{width:100%;max-width:170px}.kod{font-size:16px;font-weight:700}.tur{font-size:12px}
                @media print{p.not{display:none}}
                </style></head><body>
                """);
            html.Append($"<h1>Simit • Araç QR Kodları</h1><p class=\"not\">Adres: http://{Enc(ip)}:{port} • Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm} • " +
                        "IP değişirse bu sayfayı Filo Yönetimi'nden yeniden üretin.</p><div class=\"izgara\">");

            using var uretici = new QRCodeGenerator();
            foreach (var t in liste)
            {
                string url = QrKodServisi.TelefonUrl(ip, t.Kod, port);
                using QRCodeData veri = uretici.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
                byte[] png = new PngByteQRCode(veri).GetGraphic(10);
                string dosyaAdi = GuvenliAd(t.Kod) + ".png";
                string yol = Path.Combine(klasor, dosyaAdi);
                File.WriteAllBytes(yol, png);
                pngler.Add(yol);

                html.Append($"<div class=\"etiket\"><img src=\"{Enc(dosyaAdi)}\" alt=\"{Enc(t.Kod)}\">" +
                            $"<div class=\"kod\">{Enc(t.Kod)}</div><div class=\"tur\">{Enc(t.TurAdi)}</div></div>");
            }
            html.Append("</div></body></html>");

            string htmlYolu = Path.Combine(klasor, HtmlDosyaAdi);
            File.WriteAllText(htmlYolu, html.ToString(), new UTF8Encoding(false));
            return new QrPaketiSonucu(klasor, htmlYolu, pngler);
        }

        private static string GuvenliAd(string kod)
        {
            var gecersiz = Path.GetInvalidFileNameChars();
            return new string(kod.Select(c => gecersiz.Contains(c) ? '_' : c).ToArray());
        }
    }
}
