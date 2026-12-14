using OpenCvSharp;
using OpenCvSharp.Face;

namespace SimitProjesi.Services
{
    /// <summary>
    /// Üyelerin yüz kaydını (gri, ölçekli yüz kareleri + LBPH modeli) saklar ve yükler.
    /// Yüz verisi YALNIZCA %LOCALAPPDATA%\SimitProjesi\YuzVerisi altında tutulur;
    /// proje klasörüne ve veritabanına yazılmaz.
    /// </summary>
    public sealed class YuzDeposu
    {
        /// <summary>Kayıt sırasında kameradan alınan yüz karesi sayısı.</summary>
        public const int KayitKareSayisi = 20;

        /// <summary>Kaydedilen ve karşılaştırılan yüz görüntüsünün boyutu (piksel).</summary>
        public const int YuzKenari = 100;

        private const string ModelDosyasi = "lbph_model.yml";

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

        public bool KayitVarMi(int kullaniciId) => File.Exists(ModelYolu(kullaniciId));

        /// <summary>Gri karedeki yüz bölgesini kırpar, histogramını eşitler ve sabit boyuta ölçekler.</summary>
        public static Mat YuzuHazirla(Mat gri, Rect yuz)
        {
            ArgumentNullException.ThrowIfNull(gri);
            Rect sinirli = yuz & new Rect(0, 0, gri.Width, gri.Height);
            if (sinirli.Width <= 0 || sinirli.Height <= 0)
                throw new ArgumentException("Yüz bölgesi görüntünün dışında.", nameof(yuz));
            using var kirpik = new Mat(gri, sinirli);
            var sonuc = new Mat();
            Cv2.Resize(kirpik, sonuc, new OpenCvSharp.Size(YuzKenari, YuzKenari));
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

            string klasor = KullaniciKlasoru(kullaniciId);
            Directory.CreateDirectory(klasor);
            foreach (string eski in Directory.GetFiles(klasor, "yuz_*.png"))
                File.Delete(eski);

            for (int i = 0; i < yuzler.Count; i++)
                Cv2.ImWrite(Path.Combine(klasor, $"yuz_{i:00}.png"), yuzler[i]);

            using var tanici = LBPHFaceRecognizer.Create();
            tanici.Train(yuzler, Enumerable.Repeat(kullaniciId, yuzler.Count));
            tanici.Write(ModelYolu(kullaniciId));
        }

        /// <summary>Kullanıcının LBPH modelini yükler; kayıt yoksa null döner. Çağıran Dispose eder.</summary>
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
