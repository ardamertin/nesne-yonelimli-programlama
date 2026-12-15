using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace SimitProjesi.Services
{
    public sealed class YuzKaresiEventArgs : EventArgs
    {
        public YuzKaresiEventArgs(Bitmap kare, int yuzSayisi, Mat? yuz = null)
        {
            Kare = kare;
            YuzSayisi = yuzSayisi;
            Yuz = yuz;
        }

        /// <summary>Alıcı bu bitmap'in sahibidir ve Dispose etmelidir.</summary>
        public Bitmap Kare { get; }
        public int YuzSayisi { get; }

        /// <summary>
        /// Karede tam bir yüz varsa gri, ölçekli yüz bölgesi (YuzDeposu.YuzKenari²); yoksa ya da
        /// simülasyonda null. Alıcı bu Mat'in sahibidir ve Dispose etmelidir.
        /// </summary>
        public Mat? Yuz { get; }

        /// <summary>Kare ve yüz görüntüsünü birlikte serbest bırakır (kullanılmayan olay için).</summary>
        public void HepsiniBirak()
        {
            Kare.Dispose();
            Yuz?.Dispose();
        }
    }

    /// <summary>
    /// OpenCvSharp4 ile web kamerasından canlı görüntü alır ve Haar Cascade ile yüz algılar.
    /// Kamera / model / native kütüphane bulunamazsa otomatik olarak demo simülasyonuna geçer.
    /// </summary>
    public sealed class FaceIdService : IDisposable
    {
        private static readonly Scalar MorBgr = new(0xDD, 0x4E, 0x9D);       // #9D4EDD
        private static readonly Scalar CamgobegiBgr = new(0xD4, 0xF5, 0x00); // #00F5D4

        private readonly object _kilit = new();
        private VideoCapture? _kamera;
        private CascadeClassifier? _model;
        private CancellationTokenSource? _cts;
        private Task? _dongu;
        private bool _disposed;

        public static string ModelYolu =>
            Path.Combine(AppContext.BaseDirectory, "Assets", "haarcascade_frontalface_default.xml");

        public bool SimulasyonModu { get; private set; }
        public string ModAciklamasi { get; private set; } = "Başlatılıyor…";

        /// <summary>Arka plan iş parçacığından tetiklenir.</summary>
        public event EventHandler<YuzKaresiEventArgs>? KareAlindi;

        /// <summary>Canlı kamera ↔ simülasyon modu değiştiğinde tetiklenir (arka plan iş parçacığı olabilir).</summary>
        public event EventHandler? ModDegisti;

        public async Task BaslatAsync()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_dongu is not null) return;

            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;
            var hazir = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var basla = new ManualResetEventSlim(false);

            // Kamera TEK bir iş parçacığında açılır, okunur ve kapatılır. OpenCV'nin DirectShow arka ucu
            // açarken CoInitialize, kapatırken CoUninitialize çağırır; kapatma arayüz (STA) iş parçacığında
            // yapılırsa onun COM'u düşer ve sonradan oluşturulan WebView2 CO_E_NOTINITIALIZED verir.
            _dongu = Task.Factory.StartNew(() => KameraIsParcacigi(token, hazir, basla),
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);

            bool kameraHazir = await hazir.Task;
            if (_disposed) return;   // iptal edildi; iş parçacığı kaynakları kendisi bırakır

            if (kameraHazir)
            {
                SimulasyonModu = false;
                ModAciklamasi = "Canlı kamera • OpenCV yüz algılama";
            }
            ModDegisti?.Invoke(this, EventArgs.Empty);
            basla.Set();
        }

        private void KameraIsParcacigi(CancellationToken token, TaskCompletionSource<bool> hazir, ManualResetEventSlim basla)
        {
            try
            {
                bool kameraHazir = KamerayiHazirla();
                hazir.TrySetResult(kameraHazir);
                basla.Wait(token);
                if (kameraHazir) KameraDongusu(token);
                else SimulasyonDongusu(token);
            }
            catch (OperationCanceledException)
            {
                hazir.TrySetResult(false);
            }
            catch (Exception ex)
            {
                hazir.TrySetException(ex);   // BaslatAsync'i bekleyen taraf hatayı görür, asılı kalmaz
            }
            finally
            {
                KaynaklariBirak();   // açan iş parçacığında kapat (COM sayacı dengeli kalır)
            }
        }

        private bool KamerayiHazirla()
        {
            try
            {
                if (!File.Exists(ModelYolu))
                    return SimulasyonaAyarla("Yüz modeli bulunamadı");

                var model = new CascadeClassifier(ModelYolu);
                if (model.Empty())
                {
                    model.Dispose();
                    return SimulasyonaAyarla("Yüz modeli yüklenemedi");
                }

                var kamera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                if (!kamera.IsOpened())
                {
                    kamera.Dispose();
                    model.Dispose();
                    return SimulasyonaAyarla("Kamera bulunamadı");
                }

                using (var deneme = new Mat())
                {
                    if (!kamera.Read(deneme) || deneme.Empty())
                    {
                        kamera.Release();
                        kamera.Dispose();
                        model.Dispose();
                        return SimulasyonaAyarla("Kameradan görüntü alınamadı");
                    }
                }

                lock (_kilit)
                {
                    _kamera = kamera;
                    _model = model;
                }
                return true;
            }
            catch (Exception ex) when (ex is DllNotFoundException or TypeInitializationException
                                           or BadImageFormatException or OpenCvSharpException)
            {
                return SimulasyonaAyarla("OpenCV yüklenemedi");
            }
        }

        private bool SimulasyonaAyarla(string neden)
        {
            SimulasyonModu = true;
            ModAciklamasi = $"Demo simülasyonu • {neden}";
            return false;
        }

        private void KameraDongusu(CancellationToken token)
        {
            int ardisikHata = 0;
            using var kare = new Mat();
            using var gri = new Mat();

            while (!token.IsCancellationRequested)
            {
                VideoCapture? kamera;
                CascadeClassifier? model;
                lock (_kilit)
                {
                    kamera = _kamera;
                    model = _model;
                }
                if (kamera is null || model is null) return;

                if (!kamera.Read(kare) || kare.Empty())
                {
                    if (++ardisikHata > 30)
                    {
                        SimulasyonaAyarla("Kamera bağlantısı kesildi");
                        ModDegisti?.Invoke(this, EventArgs.Empty);
                        SimulasyonDongusu(token);
                        return;
                    }
                    Thread.Sleep(50);
                    continue;
                }
                ardisikHata = 0;

                Cv2.Flip(kare, kare, FlipMode.Y);
                Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);
                Cv2.EqualizeHist(gri, gri);

                Rect[] yuzler = model.DetectMultiScale(gri, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(90, 90));
                // Tanıma için yalnızca tek yüzlü karelerde yüz bölgesi. Çizimden önce, ham kareden alınır;
                // kayıt ve doğrulama aynı ön işlemi kullanır: YuzuHazirla (gri, 100x100, EqualizeHist).
                Mat? yuz = yuzler.Length == 1 ? YuzDeposu.YuzuHazirla(kare, yuzler[0]) : null;
                foreach (Rect r in yuzler)
                {
                    Cv2.Rectangle(kare, r, MorBgr, 3, LineTypes.AntiAlias);
                    Cv2.Rectangle(kare, new Rect(r.X - 6, r.Y - 6, r.Width + 12, r.Height + 12), CamgobegiBgr, 1, LineTypes.AntiAlias);
                }

                Bitmap bmp = BitmapConverter.ToBitmap(kare);
                KareYayinla(bmp, yuzler.Length, yuz);
            }
        }

        private void SimulasyonDongusu(CancellationToken token)
        {
            var simulasyon = new FaceIdSimulasyon(ModAciklamasi);
            var kronometre = System.Diagnostics.Stopwatch.StartNew();
            while (!token.IsCancellationRequested)
            {
                Bitmap bmp = simulasyon.KareUret(kronometre.Elapsed.TotalSeconds, out int yuzSayisi);
                KareYayinla(bmp, yuzSayisi);
                Thread.Sleep(33);
            }
        }

        private void KareYayinla(Bitmap bmp, int yuzSayisi, Mat? yuz = null)
        {
            var args = new YuzKaresiEventArgs(bmp, yuzSayisi, yuz);
            var dinleyici = KareAlindi;
            if (dinleyici is null)
            {
                args.HepsiniBirak();
                return;
            }
            dinleyici(this, args);
        }

        public void Durdur()
        {
            _cts?.Cancel();
            try
            {
                _dongu?.Wait(TimeSpan.FromSeconds(2));
            }
            catch (AggregateException)
            {
                // Döngü içindeki hatalar kapanışı engellemez.
            }
            _dongu = null;
        }

        private void KaynaklariBirak()
        {
            lock (_kilit)
            {
                if (_kamera is not null)
                {
                    _kamera.Release();
                    _kamera.Dispose();
                    _kamera = null;
                }
                _model?.Dispose();
                _model = null;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            KareAlindi = null;
            Durdur();   // kamera, açıldığı iş parçacığında (KameraIsParcacigi) kapatılır
            _cts?.Dispose();
        }
    }
}
