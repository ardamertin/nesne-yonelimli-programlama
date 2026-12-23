using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using QRCoder;

namespace SimitProjesi.Services
{
    /// <summary>Belirli bir 30 sn'lik pencere için üretilmiş dinamik kilit QR kodu.</summary>
    public sealed record DinamikQr(string AracKodu, string Icerik, DateTime GecerlilikBitisi)
    {
        public int KalanSaniye(DateTime simdi) => Math.Max(0, (int)Math.Ceiling((GecerlilikBitisi - simdi).TotalSeconds));
    }

    /// <summary>
    /// Araç koduna özel, 30 saniyede bir yenilenen ve HMAC-SHA256 ile imzalanan dinamik QR kod.
    /// İçerik: <c>SIMIT://kilit?arac=SMT-S011&amp;t=&lt;pencere&gt;&amp;s=&lt;imza&gt;</c>.
    /// Görsel QRCoder ile üretilir, okuma OpenCV <see cref="QRCodeDetector"/> ile gerçek çözümleme yapar.
    /// </summary>
    public static class QrKodServisi
    {
        public const int PencereSaniye = 30;
        private const string Onek = "SIMIT://kilit?";

        // Demo amaçlı uygulama gizli anahtarı (gerçek üründe sunucuda tutulur).
        private static readonly byte[] Anahtar = SHA256.HashData(Encoding.UTF8.GetBytes("SimitProjesi|QR|363425012"));

        private static long Pencere(DateTime simdi) => new DateTimeOffset(simdi).ToUnixTimeSeconds() / PencereSaniye;

        private static string Imza(string aracKodu, long pencere)
        {
            byte[] h = HMACSHA256.HashData(Anahtar, Encoding.UTF8.GetBytes($"{aracKodu}|{pencere}"));
            return Convert.ToHexString(h, 0, 6);
        }

        public static DinamikQr Uret(string aracKodu, DateTime simdi)
        {
            if (string.IsNullOrWhiteSpace(aracKodu)) throw new ArgumentException("Araç kodu boş olamaz.", nameof(aracKodu));
            long p = Pencere(simdi);
            string icerik = $"{Onek}arac={aracKodu}&t={p}&s={Imza(aracKodu, p)}";
            DateTime bitis = DateTimeOffset.FromUnixTimeSeconds((p + 1) * PencereSaniye).LocalDateTime;
            return new DinamikQr(aracKodu, icerik, bitis);
        }

        // ---------- Kalıcı (basılı) QR: telefon kamerasıyla okunur ----------

        /// <summary>Telefon sunucusunun portu (<see cref="TelefonSunucusu"/>).</summary>
        public const int TelefonPortu = 5080;

        /// <summary>
        /// Basılı QR için zamansız imza: HMAC-SHA256(araç kodu), aynı uygulama anahtarıyla.
        /// Zaman penceresi yoktur; etiket araca yapıştırılıp süresiz kullanılabilir.
        /// </summary>
        public static string KaliciImza(string aracKodu)
        {
            if (string.IsNullOrWhiteSpace(aracKodu)) throw new ArgumentException("Araç kodu boş olamaz.", nameof(aracKodu));
            byte[] h = HMACSHA256.HashData(Anahtar, Encoding.UTF8.GetBytes(aracKodu));
            return Convert.ToHexString(h, 0, 8);
        }

        /// <summary>Kalıcı imzayı sabit sürede karşılaştırır (büyük/küçük harf duyarsız).</summary>
        public static bool KaliciImzaDogrula(string? aracKodu, string? imza)
        {
            if (string.IsNullOrWhiteSpace(aracKodu) || string.IsNullOrWhiteSpace(imza)) return false;
            return CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(imza.Trim().ToUpperInvariant()),
                Encoding.ASCII.GetBytes(KaliciImza(aracKodu)));
        }

        /// <summary>Basılı QR'ın içeriği: <c>http://&lt;yerel IP&gt;:5080/a/&lt;kod&gt;?s=&lt;imza&gt;</c>.</summary>
        public static string TelefonUrl(string ip, string aracKodu, int port = TelefonPortu)
        {
            if (string.IsNullOrWhiteSpace(ip)) throw new ArgumentException("IP adresi boş olamaz.", nameof(ip));
            return $"http://{ip.Trim()}:{port}/a/{Uri.EscapeDataString(aracKodu)}?s={KaliciImza(aracKodu)}";
        }

        /// <summary>QR görseli (koyu modüller, açık zemin; okunabilirlik için yüksek kontrast).</summary>
        public static Bitmap Gorsel(string icerik, Color koyu, Color acik, int modulPiksel = 8)
        {
            using var uretici = new QRCodeGenerator();
            using QRCodeData veri = uretici.CreateQrCode(icerik, QRCodeGenerator.ECCLevel.Q);
            byte[] png = new PngByteQRCode(veri).GetGraphic(modulPiksel,
                new[] { koyu.R, koyu.G, koyu.B, (byte)255 }, new[] { acik.R, acik.G, acik.B, (byte)255 });
            using var akis = new MemoryStream(png);
            using var gecici = new Bitmap(akis);
            return new Bitmap(gecici);
        }

        /// <summary>Okunan QR içeriğini doğrular: doğru araç, geçerli imza, süresi dolmamış (±1 pencere tolerans).</summary>
        public static bool Dogrula(string? okunan, string beklenenAracKodu, DateTime simdi, out string mesaj)
        {
            mesaj = "QR kod okunamadı.";
            if (string.IsNullOrWhiteSpace(okunan) || !okunan.StartsWith(Onek, StringComparison.Ordinal))
                return false;

            var alanlar = okunan[Onek.Length..].Split('&')
                .Select(a => a.Split('=', 2))
                .Where(a => a.Length == 2)
                .ToDictionary(a => a[0], a => a[1], StringComparer.Ordinal);

            if (!alanlar.TryGetValue("arac", out var arac) || !alanlar.TryGetValue("t", out var tMetin) ||
                !alanlar.TryGetValue("s", out var imza) || !long.TryParse(tMetin, NumberStyles.None, CultureInfo.InvariantCulture, out long t))
            {
                mesaj = "Geçersiz Simit QR kodu.";
                return false;
            }
            if (!string.Equals(arac, beklenenAracKodu, StringComparison.Ordinal))
            {
                mesaj = $"Bu QR kod başka bir araca ait ({arac}).";
                return false;
            }
            if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(imza), Encoding.ASCII.GetBytes(Imza(arac, t))))
            {
                mesaj = "QR imzası doğrulanamadı.";
                return false;
            }
            long simdiki = Pencere(simdi);
            if (t < simdiki - 1 || t > simdiki)
            {
                mesaj = "QR kodun süresi dolmuş. Yenilenen kodu okutun.";
                return false;
            }
            mesaj = $"QR doğrulandı • {arac}";
            return true;
        }

        /// <summary>
        /// Görseldeki QR kodu OpenCV ile çözer. OpenCV yüklenemezse null döner (çağıran simülasyona düşer).
        /// </summary>
        public static string? Coz(Bitmap goruntu, out bool opencvKullanildi)
        {
            opencvKullanildi = false;
            try
            {
                using Mat renkli = BitmapConverter.ToMat(goruntu);
                using var gri = new Mat();
                Cv2.CvtColor(renkli, gri, renkli.Channels() == 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY);
                using var dedektor = new QRCodeDetector();
                string sonuc = dedektor.DetectAndDecode(gri, out _);
                opencvKullanildi = true;
                return string.IsNullOrEmpty(sonuc) ? null : sonuc;
            }
            catch (Exception ex) when (ex is DllNotFoundException or TypeInitializationException
                                           or BadImageFormatException or OpenCvSharpException)
            {
                return null;
            }
        }
    }
}
