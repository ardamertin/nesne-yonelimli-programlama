using System.Globalization;

namespace SimitProjesi.Services
{
    /// <summary>
    /// Her Face ID doğrulama karesinin LBPH mesafesini eşik ayarı için kaydeder.
    /// Dosya: %LOCALAPPDATA%\SimitProjesi\Logs\yuz_mesafe.txt (repoya girmez).
    /// Satır biçimi: zaman;kullanici;mesafe;esik;eslesti|eslesmedi
    /// </summary>
    public sealed class YuzMesafeLogu
    {
        public YuzMesafeLogu(string? dosyaYolu = null)
        {
            DosyaYolu = dosyaYolu ?? VarsayilanYol;
        }

        public static string VarsayilanYol =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                         "SimitProjesi", "Logs", "yuz_mesafe.txt");

        public string DosyaYolu { get; }

        public static string Satir(DateTime zaman, int kullaniciId, double mesafe, bool eslesti) =>
            string.Join(';',
                zaman.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                $"kullanici={kullaniciId}",
                "mesafe=" + mesafe.ToString("0.00", CultureInfo.InvariantCulture),
                "esik=" + YuzDogrulayici.GuvenEsigi.ToString("0.##", CultureInfo.InvariantCulture),
                eslesti ? "eslesti" : "eslesmedi");

        /// <summary>Satırı dosyaya ekler. Log yazılamazsa doğrulama engellenmez (false döner).</summary>
        public bool Yaz(DateTime zaman, int kullaniciId, double mesafe, bool eslesti)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
                File.AppendAllText(DosyaYolu, Satir(zaman, kullaniciId, mesafe, eslesti) + Environment.NewLine);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
