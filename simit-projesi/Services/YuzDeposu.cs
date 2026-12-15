using OpenCvSharp;
using OpenCvSharp.Face;

namespace SimitProjesi.Services
{
    /// <summary>
    /// Üyelerin yüz kaydını (gri, ölçekli yüz kareleri + LBPH modeli) saklar ve yükler.
    /// Yüz verisi YALNIZCA %LOCALAPPDATA%\SimitProjesi\YuzVerisi altında tutulur;
    /// proje klasörüne ve veritabanına yazılmaz.
    /// </summary>
    public enum YuzKayitDurumu
    {
        /// <summary>Bu üye için yüz kaydı yok.</summary>
        Yok,

        /// <summary>Kayıt var ama eski / farklı ön işlemle yapılmış; yeniden kayıt gerekir.</summary>
        Uyumsuz,

        /// <summary>Kayıt güncel ön işlemle yapılmış; doğrulamada kullanılabilir.</summary>
        Gecerli
    }

    public sealed class YuzDeposu
    {
        /// <summary>Kayıt sırasında kameradan alınan yüz karesi sayısı.</summary>
        public const int KayitKareSayisi = 30;

        /// <summary>Kaydedilen ve karşılaştırılan yüz görüntüsünün boyutu (piksel).</summary>
        public const int YuzKenari = 100;

        /// <summary>
        /// Kayıtta ve doğrulamada uygulanan ortak ön işlemin kimliği (<see cref="YuzuHazirla"/>).
        /// Ön işlem değişirse bu değer de değişir; eski modeller "uyumsuz" sayılır ve yeniden kayıt istenir.
        /// </summary>
        public const string OnIslemSurumu = "v2;gri;100x100;EqualizeHist;30kare";

        private const string ModelDosyasi = "lbph_model.yml";
        private const string SurumDosyasi = "on_islem.txt";

        public YuzDeposu(string? kokKlasor = null)
        {
            KokKlasor = kokKlasor ?? VarsayilanKok;
        }

        public static string VarsayilanKok =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                         "SimitProjesi", "YuzVerisi");

        public string KokKlasor { get; }

        public string KullaniciKlasoru(int kullaniciId)
        {
            if (kullaniciId <= 0)
                throw new ArgumentException("Kullanıcı Id pozitif olmalıdır.", nameof(kullaniciId));
            return Path.Combine(KokKlasor, $"kullanici_{kullaniciId}");
        }

        public string ModelYolu(int kullaniciId) => Path.Combine(KullaniciKlasoru(kullaniciId), ModelDosyasi);

        private string SurumYolu(int kullaniciId) => Path.Combine(KullaniciKlasoru(kullaniciId), SurumDosyasi);

        public YuzKayitDurumu KayitDurumu(int kullaniciId)
        {
            if (!File.Exists(ModelYolu(kullaniciId))) return YuzKayitDurumu.Yok;
            string surumYolu = SurumYolu(kullaniciId);
            return File.Exists(surumYolu) && File.ReadAllText(surumYolu).Trim() == OnIslemSurumu
                ? YuzKayitDurumu.Gecerli
                : YuzKayitDurumu.Uyumsuz;
        }

        /// <summary>Doğrulamada kullanılabilir (güncel ön işlemle yapılmış) kayıt var mı?</summary>
        public bool KayitVarMi(int kullaniciId) => KayitDurumu(kullaniciId) == YuzKayitDurumu.Gecerli;

        /// <summary>
        /// Kayıtta ve doğrulamada AYNI ön işlem: gri → yüz bölgesini kırp → 100x100 → Cv2.EqualizeHist.
        /// Renkli görüntü gelirse önce griye çevrilir.
        /// </summary>
        public static Mat YuzuHazirla(Mat goruntu, Rect yuz)
        {
            ArgumentNullException.ThrowIfNull(goruntu);
            Rect sinirli = yuz & new Rect(0, 0, goruntu.Width, goruntu.Height);
            if (sinirli.Width <= 0 || sinirli.Height <= 0)
                throw new ArgumentException("Yüz bölgesi görüntünün dışında.", nameof(yuz));

            using var kirpik = new Mat(goruntu, sinirli);
            using var gri = new Mat();
            if (kirpik.Channels() == 1) kirpik.CopyTo(gri);
            else Cv2.CvtColor(kirpik, gri, kirpik.Channels() == 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY);

            var sonuc = new Mat();
            Cv2.Resize(gri, sonuc, new OpenCvSharp.Size(YuzKenari, YuzKenari), 0, 0, InterpolationFlags.Area);
            Cv2.EqualizeHist(sonuc, sonuc);
            return sonuc;
        }

        /// <summary>
        /// Yüz karelerini PNG olarak kaydeder ve kullanıcıya özel LBPH modelini eğitip yazar.
        /// Önceki kayıt varsa üzerine yazılır.
        /// </summary>
        public void Kaydet(int kullaniciId, IReadOnlyList<Mat> yuzler)
        {
            ArgumentNullException.ThrowIfNull(yuzler);
            if (yuzler.Count < KayitKareSayisi)
                throw new ArgumentException($"En az {KayitKareSayisi} yüz karesi gerekir.", nameof(yuzler));
            if (yuzler.Any(m => m.Width != YuzKenari || m.Height != YuzKenari || m.Channels() != 1))
                throw new ArgumentException($"Yüz kareleri YuzuHazirla ile hazırlanmalı (gri, {YuzKenari}x{YuzKenari}).", nameof(yuzler));

            string klasor = KullaniciKlasoru(kullaniciId);
            Directory.CreateDirectory(klasor);
            File.Delete(SurumYolu(kullaniciId));   // yarım kalan kayıt "geçerli" görünmesin
            foreach (string eski in Directory.GetFiles(klasor, "yuz_*.png"))
                File.Delete(eski);

            for (int i = 0; i < yuzler.Count; i++)
                Cv2.ImWrite(Path.Combine(klasor, $"yuz_{i:00}.png"), yuzler[i]);

            using var tanici = LBPHFaceRecognizer.Create();
            tanici.Train(yuzler, Enumerable.Repeat(kullaniciId, yuzler.Count));
            tanici.Write(ModelYolu(kullaniciId));
            File.WriteAllText(SurumYolu(kullaniciId), OnIslemSurumu);
        }

        /// <summary>Kullanıcının LBPH modelini yükler; geçerli kayıt yoksa (yok/uyumsuz) null döner. Çağıran Dispose eder.</summary>
        public LBPHFaceRecognizer? Yukle(int kullaniciId)
        {
            if (!KayitVarMi(kullaniciId)) return null;
            var tanici = LBPHFaceRecognizer.Create();
            tanici.Read(ModelYolu(kullaniciId));
            return tanici;
        }

        public void Sil(int kullaniciId)
        {
            string klasor = KullaniciKlasoru(kullaniciId);
            if (Directory.Exists(klasor))
                Directory.Delete(klasor, recursive: true);
        }
    }
}
