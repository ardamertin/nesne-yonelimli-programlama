namespace SimitProjesi.Models
{
    /// <summary>
    /// Bir kiralama oturumu. IDisposable + yıkıcı ile yaşam döngüsünü loglar.
    /// </summary>
    public class Yolculuk : IDisposable
    {
        private static readonly object LogKilidi = new();
        // Tek dosya (.exe) yayında AppContext.BaseDirectory geçici açılma klasörüdür; loglar .exe'nin yanına yazılır.
        private static readonly string LogDosyasi =
            Path.Combine(Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory, "Logs", "yolculuk_log.txt");

        private bool _disposed;

        public int Id { get; set; }
        public Kullanici Kullanici { get; }
        public Tasit Tasit { get; }
        public Istasyon BaslangicIstasyonu { get; }
        public Istasyon? BitisIstasyonu { get; private set; }
        public DateTime BaslangicZamani { get; }
        public DateTime? BitisZamani { get; private set; }
        public Sure? Sure { get; private set; }
        public Para? Ucret { get; private set; }

        public bool DevamEdiyorMu => BitisZamani is null;

        public Yolculuk(Kullanici kullanici, Tasit tasit, Istasyon baslangicIstasyonu)
            : this(kullanici, tasit, baslangicIstasyonu, DateTime.Now)
        {
        }

        public Yolculuk(Kullanici kullanici, Tasit tasit, Istasyon baslangicIstasyonu, DateTime baslangicZamani)
            : this(kullanici, tasit, baslangicIstasyonu, baslangicZamani, geriYukleme: false)
        {
        }

        private Yolculuk(Kullanici kullanici, Tasit tasit, Istasyon baslangicIstasyonu, DateTime baslangicZamani, bool geriYukleme)
        {
            Kullanici = kullanici ?? throw new ArgumentNullException(nameof(kullanici));
            Tasit = tasit ?? throw new ArgumentNullException(nameof(tasit));
            BaslangicIstasyonu = baslangicIstasyonu ?? throw new ArgumentNullException(nameof(baslangicIstasyonu));

            if (!geriYukleme && !tasit.MusaitMi)
                throw new AracMusaitDegilException(tasit);

            BaslangicZamani = baslangicZamani;
            Tasit.Durum = TasitDurumu.Kullanimda;
            Tasit.IstasyonId = null;

            Logla(geriYukleme
                ? $"DEVAM    | Kullanıcı: {Kullanici.AdSoyad} | Araç: {Tasit.Kod} | Başlangıç: {BaslangicZamani:HH:mm}"
                : $"BAŞLADI  | Kullanıcı: {Kullanici.AdSoyad} | Araç: {Tasit.Kod} | İstasyon: {BaslangicIstasyonu.Ad}");
        }

        /// <summary>Veritabanında açık kalan bir yolculuğu (uygulama yeniden açıldığında) belleğe geri yükler.</summary>
        public static Yolculuk GeriYukle(int id, Kullanici kullanici, Tasit tasit, Istasyon baslangicIstasyonu, DateTime baslangicZamani) =>
            new(kullanici, tasit, baslangicIstasyonu, baslangicZamani, geriYukleme: true) { Id = id };

        /// <summary>Başlangıçtan şu ana kadar geçen faturalanabilir süre.</summary>
        public Sure GecenSure() => Sure.Arasinda(BaslangicZamani, BitisZamani ?? DateTime.Now);

        public TimeSpan GecenZaman() => (BitisZamani ?? DateTime.Now) - BaslangicZamani;

        /// <summary>Yolculuğu sonlandırır, ücreti hesaplar ve aracı bitiş istasyonuna bırakır.</summary>
        public Para Bitir(Istasyon bitisIstasyonu) => Bitir(bitisIstasyonu, DateTime.Now);

        public Para Bitir(Istasyon bitisIstasyonu, DateTime bitisZamani)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            ArgumentNullException.ThrowIfNull(bitisIstasyonu);
            if (!DevamEdiyorMu)
                throw new InvalidOperationException("Yolculuk zaten tamamlanmış.");

            BitisIstasyonu = bitisIstasyonu;
            BitisZamani = bitisZamani;
            Sure = Sure.Arasinda(BaslangicZamani, bitisZamani);
            Ucret = Tasit.DakikaUcretiHesapla(Sure);

            Tasit.BataryaDus(Sure);
            Tasit.Durum = TasitDurumu.Musait;
            Tasit.IstasyonId = bitisIstasyonu.Id;

            Logla($"BİTTİ    | Araç: {Tasit.Kod} | Süre: {Sure} | Ücret: {Ucret} | Bitiş: {bitisIstasyonu.Ad}");
            return Ucret;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                if (DevamEdiyorMu)
                    Logla($"UYARI    | {Tasit.Kod} yolculuğu bitirilmeden Dispose edildi.");
                Logla($"DISPOSE  | Yolculuk #{Id} ({Tasit.Kod}) kaynakları serbest bırakıldı.");
            }
            else
            {
                Logla($"YIKICI   | Yolculuk #{Id} GC tarafından sonlandırıldı (Dispose çağrılmadı).");
            }

            _disposed = true;
        }

        ~Yolculuk()
        {
            Dispose(false);
        }

        private static void Logla(string mesaj)
        {
            try
            {
                lock (LogKilidi)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(LogDosyasi)!);
                    File.AppendAllText(LogDosyasi, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {mesaj}{Environment.NewLine}");
                }
            }
            catch (IOException)
            {
                // Loglama hatası uygulamayı durdurmamalı.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        public override string ToString() =>
            DevamEdiyorMu
                ? $"{Tasit.Kod} - devam ediyor ({BaslangicZamani:HH:mm})"
                : $"{Tasit.Kod} - {Sure} - {Ucret}";
    }
}
