using System.Drawing.Drawing2D;
using OpenCvSharp;
using OpenCvSharp.Face;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms
{
    public enum FaceIdModu
    {
        /// <summary>Kiralamada: kameradaki yüz, üyenin kayıtlı yüzüyle (LBPH) karşılaştırılır.</summary>
        Dogrulama,

        /// <summary>Üye & Bakiye'de: kameradan yüz kareleri alınır ve LBPH modeli eğitilir.</summary>
        Kayit
    }

    /// <summary>
    /// Neon mor çerçeveli Face ID penceresi.
    /// Doğrulama: canlı kamerada kayıtlı yüzle eşleşme (eşik: <see cref="YuzDogrulayici.GuvenEsigi"/>).
    /// Kayıt: <see cref="YuzDeposu.KayitKareSayisi"/> yüz karesi alınıp model eğitilir.
    /// Kamera / model / OpenCV yoksa servis demo simülasyonuna düşer ve ekranda "SİMÜLASYON" yazar;
    /// simülasyonda doğrulama eski davranışla (yalnızca yüz algılama) çalışır, kayıt yapılamaz.
    /// </summary>
    public sealed class FaceIdForm : Form
    {
        private const int SimulasyonGerekliKare = 12;
        private const int ZamanAsimiSaniye = 25;
        private const int KayitKareAraligi = 3;

        private readonly FaceIdModu _modu;
        private readonly Kullanici _kullanici;
        private readonly YuzDeposu _depo;
        private readonly FaceIdService _servis = new();
        private readonly PictureBox _goruntu;
        private readonly Label _durum;
        private readonly Label _mod;
        private readonly BataryaCubugu _ilerleme;
        private readonly Button _tekrar;
        private readonly System.Windows.Forms.Timer _animasyon = new() { Interval = 30 };
        private readonly YuzDogrulayici _dogrulayici;
        private readonly List<Mat> _kayitKareleri = new();
        private readonly YuzMesafeLogu _mesafeLogu = new();

        private LBPHFaceRecognizer? _tanici;
        private bool _hazir;
        private bool _engellendi;
        private int _ardisik;
        private int _kareSayaci;
        private float _taramaOrani;
        private float _taramaYonu = 1;
        private DateTime _baslangic;
        private bool _tamamlandi;
        private bool _zamanAsimi;
        private bool _kapaniyor;

        public FaceIdForm(FaceIdModu modu, Kullanici kullanici, YuzDeposu depo, string? aracKodu = null)
        {
            ArgumentNullException.ThrowIfNull(kullanici);
            ArgumentNullException.ThrowIfNull(depo);
            _modu = modu;
            _kullanici = kullanici;
            _depo = depo;
            _dogrulayici = new YuzDogrulayici(kullanici.Id);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new System.Drawing.Size(540, 640);
            BackColor = Tema.Arkaplan;
            ForeColor = Tema.Metin;
            Font = Tema.Normal;
            ShowInTaskbar = false;
            KeyPreview = true;
            DoubleBuffered = true;
            Padding = new Padding(4);

            var baslik = new Label
            {
                Text = modu == FaceIdModu.Kayit ? "YÜZ KAYDI" : "FACE ID DOĞRULAMA",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Tema.Camgobegi,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 22, 500, 34)
            };
            var alt = new Label
            {
                Text = modu == FaceIdModu.Kayit
                    ? $"{kullanici.AdSoyad} • başınızı hafifçe oynatarak kameraya bakın"
                    : $"{kullanici.AdSoyad} • {aracKodu} kilidini açmak için kameraya bakın",
                Font = Tema.Normal,
                ForeColor = Tema.MetinSoluk,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 58, 500, 22)
            };

            _goruntu = new PictureBox
            {
                Bounds = new Rectangle(30, 96, 480, 360),
                BackColor = Color.Black,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            _goruntu.Paint += GoruntuUzeriniCiz;

            _mod = new Label
            {
                Text = "Kamera başlatılıyor…",
                Font = Tema.Kucuk,
                ForeColor = Tema.MetinSoluk,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(30, 462, 480, 20)
            };

            _ilerleme = new BataryaCubugu { Bounds = new Rectangle(30, 492, 480, 10), BackColor = Tema.Arkaplan, KritikEsik = 0 };

            _durum = new Label
            {
                Text = "Yüz aranıyor…",
                Font = Tema.AltBaslik,
                ForeColor = Tema.Metin,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 508, 500, 50)
            };

            var iptal = Tema.IkincilButon("İptal", 150, 40);
            iptal.Location = new System.Drawing.Point(110, 568);
            iptal.DialogResult = DialogResult.Cancel;
            CancelButton = iptal;

            _tekrar = Tema.AnaButon("Tekrar Dene", 150, 40);
            _tekrar.Location = new System.Drawing.Point(280, 568);
            _tekrar.Visible = false;
            _tekrar.Click += (_, _) => SayaciSifirla();

            Controls.AddRange(new Control[] { baslik, alt, _goruntu, _mod, _ilerleme, _durum, iptal, _tekrar });

            _servis.KareAlindi += KareAlindi;
            _servis.ModDegisti += (_, _) => GuvenliCalistir(ModuGoster);
            _animasyon.Tick += AnimasyonAdimi;

            // Çerçevesiz pencereyi sürükleyerek taşıma
            MouseDown += Surukle;
            baslik.MouseDown += Surukle;
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _baslangic = DateTime.Now;
            _animasyon.Start();
            try
            {
                await _servis.BaslatAsync();
                ModuGoster();
                Hazirla();
            }
            catch (ObjectDisposedException)
            {
                // Pencere başlatma sırasında kapatıldı.
            }
        }

        /// <summary>Kamera modu belli olduktan sonra kayıt / model durumunu denetler.</summary>
        private void Hazirla()
        {
            if (IsDisposed) return;

            if (_servis.SimulasyonModu)
            {
                if (_modu == FaceIdModu.Kayit)
                    Engelle("Kamera yok: yüz kaydı yapılamaz (SİMÜLASYON).");
                _hazir = true;
                return;
            }

            if (_modu == FaceIdModu.Dogrulama)
            {
                YuzKayitDurumu durum = _depo.KayitDurumu(_kullanici.Id);
                if (durum == YuzKayitDurumu.Yok)
                {
                    Engelle("Önce yüzünü kaydet:\nÜye & Bakiye → Yüzümü Kaydet");
                    return;
                }
                if (durum == YuzKayitDurumu.Uyumsuz)
                {
                    Engelle("Yüz kaydın eski sürümle yapılmış.\nLütfen yeniden kaydet: Üye & Bakiye → Yüzümü Kaydet");
                    return;
                }
                try
                {
                    _tanici = _depo.Yukle(_kullanici.Id);
                }
                catch (OpenCvSharpException)
                {
                    _tanici = null;
                }
                if (_tanici is null)
                {
                    Engelle("Yüz kaydı okunamadı.\nLütfen yeniden kaydet: Üye & Bakiye → Yüzümü Kaydet");
                    return;
                }
            }
            else
            {
                _durum.Text = KayitYonergesi(0);
            }
            _hazir = true;
        }

        private void Engelle(string mesaj)
        {
            _engellendi = true;
            _durum.Text = mesaj;
            _durum.ForeColor = Tema.Kirmizi;
            _ilerleme.Deger = 0;
        }

        private void ModuGoster()
        {
            if (IsDisposed) return;
            if (_servis.SimulasyonModu)
            {
                _mod.Text = "SİMÜLASYON • " + _servis.ModAciklamasi;
                _mod.ForeColor = Tema.MorAcik;
            }
            else
            {
                _mod.Text = _modu == FaceIdModu.Kayit
                    ? "Canlı kamera • yüz kaydı (LBPH)"
                    : $"Canlı kamera • yüz tanıma (LBPH, eşik {YuzDogrulayici.GuvenEsigi:0})";
                _mod.ForeColor = Tema.Camgobegi;
            }
        }

        private void KareAlindi(object? sender, YuzKaresiEventArgs e)
        {
            if (_kapaniyor || IsDisposed || !IsHandleCreated)
            {
                e.HepsiniBirak();
                return;
            }
            try
            {
                BeginInvoke(() => KareIsle(e));
            }
            catch (InvalidOperationException)
            {
                e.HepsiniBirak();
            }
        }

        private void KareIsle(YuzKaresiEventArgs e)
        {
            if (_kapaniyor || IsDisposed)
            {
                e.HepsiniBirak();
                return;
            }

            Image? eski = _goruntu.Image;
            _goruntu.Image = e.Kare;
            eski?.Dispose();

            Mat? yuz = e.Yuz;
            try
            {
                if (!_hazir || _engellendi || _tamamlandi || _zamanAsimi) return;

                if (e.YuzSayisi > 1)
                {
                    _durum.Text = "Birden fazla yüz algılandı";
                    _durum.ForeColor = Tema.Kirmizi;
                    return;
                }

                if (_servis.SimulasyonModu)
                    SimulasyonKaresi(e.YuzSayisi);
                else if (_modu == FaceIdModu.Kayit)
                    yuz = KayitKaresi(yuz);   // listeye alınırsa sahiplik devredilir (null döner)
                else
                    DogrulamaKaresi(yuz);
            }
            finally
            {
                yuz?.Dispose();
            }
        }

        /// <summary>Simülasyon: eski davranış — art arda tek yüz algılanınca onay (kimlik karşılaştırması yok).</summary>
        private void SimulasyonKaresi(int yuzSayisi)
        {
            if (yuzSayisi == 1)
            {
                _ardisik++;
                _durum.Text = "Yüz algılandı, sabit durun… (SİMÜLASYON)";
                _durum.ForeColor = Tema.Camgobegi;
            }
            else
            {
                _ardisik = Math.Max(0, _ardisik - 2);
                _durum.Text = "Yüz aranıyor…";
                _durum.ForeColor = Tema.Metin;
            }
            _ilerleme.Deger = _ardisik * 100.0 / SimulasyonGerekliKare;
            if (_ardisik >= SimulasyonGerekliKare)
                Onayla("✓ Yüz algılandı (SİMÜLASYON) — kilit açılıyor");
        }

        private Mat? KayitKaresi(Mat? yuz)
        {
            if (yuz is null)
            {
                _durum.Text = "Yüz aranıyor…\n" + KayitYonergesi(_kayitKareleri.Count);
                _durum.ForeColor = Tema.Metin;
                return null;
            }
            // Birbirine çok benzeyen ardışık kareler yerine her N karede bir örnek al.
            if (++_kareSayaci % KayitKareAraligi != 0) return yuz;

            _kayitKareleri.Add(yuz);
            int adet = _kayitKareleri.Count;
            _ilerleme.Deger = adet * 100.0 / YuzDeposu.KayitKareSayisi;
            _durum.Text = $"{adet}/{YuzDeposu.KayitKareSayisi} • {KayitYonergesi(adet)}";
            _durum.ForeColor = Tema.Camgobegi;
            if (adet >= YuzDeposu.KayitKareSayisi)
                KaydiTamamla();
            return null;
        }

        /// <summary>Farklı açı/ışık için kayıt aşamasına göre yönerge: düz → sağa → sola.</summary>
        private static string KayitYonergesi(int adet)
        {
            int ucte = YuzDeposu.KayitKareSayisi / 3;
            return adet < ucte ? "Kameraya düz bakın"
                 : adet < 2 * ucte ? "Başını hafifçe SAĞA çevir"
                 : "Başını hafifçe SOLA çevir";
        }

        private async void KaydiTamamla()
        {
            _tamamlandi = true;
            _durum.Text = "Model eğitiliyor…";
            try
            {
                Mat[] kareler = _kayitKareleri.ToArray();
                int id = _kullanici.Id;
                await Task.Run(() => _depo.Kaydet(id, kareler));
            }
            catch (Exception ex) when (ex is OpenCvSharpException or IOException or UnauthorizedAccessException or ArgumentException)
            {
                if (IsDisposed) return;
                _tamamlandi = false;
                KayitKareleriniBirak();
                Engelle("Yüz kaydedilemedi: " + ex.Message);
                _tekrar.Visible = true;
                return;
            }
            Onayla("✓ Yüz kaydedildi");
        }

        private void DogrulamaKaresi(Mat? yuz)
        {
            if (yuz is null || _tanici is null)
            {
                _durum.Text = "Yüz aranıyor…";
                _durum.ForeColor = Tema.Metin;
                return;
            }

            _tanici.Predict(yuz, out int etiket, out double mesafe);
            YuzKarari karar = _dogrulayici.KareIsle(etiket, mesafe);
            bool eslesti = YuzDogrulayici.Eslesir(_kullanici.Id, etiket, mesafe);
            _mesafeLogu.Yaz(DateTime.Now, _kullanici.Id, mesafe, eslesti);

            _ilerleme.Deger = Math.Min(100, _dogrulayici.PenceredekiEslesme * 100.0 / YuzDogrulayici.GerekliEslesme);
            string sayac = $"{_dogrulayici.PenceredekiEslesme}/{YuzDogrulayici.GerekliEslesme}";
            _durum.Text = eslesti
                ? $"Yüz eşleşiyor, sabit durun… {sayac} (mesafe {mesafe:0})"
                : $"Kayıtlı yüzle eşleşmiyor {sayac} (mesafe {mesafe:0} > {YuzDogrulayici.GuvenEsigi:0})";
            _durum.ForeColor = eslesti ? Tema.Camgobegi : Tema.Kirmizi;

            if (karar == YuzKarari.Onaylandi)
            {
                Onayla("✓ Kimlik doğrulandı — kilit açılıyor");
            }
            else if (karar == YuzKarari.Reddedildi)
            {
                Engelle("✗ Yüz kayıtlı üyeyle eşleşmedi — kilit açılmadı");
                _tekrar.Visible = true;
            }
        }

        private async void Onayla(string mesaj)
        {
            _tamamlandi = true;
            _ilerleme.Deger = 100;
            _durum.Text = mesaj;
            _durum.ForeColor = Tema.Camgobegi;
            await Task.Delay(800);
            if (!IsDisposed)
                DialogResult = DialogResult.OK;
        }

        private void SayaciSifirla()
        {
            if (_servis.SimulasyonModu && _modu == FaceIdModu.Kayit) return;
            _ardisik = 0;
            _kareSayaci = 0;
            _dogrulayici.Sifirla();
            KayitKareleriniBirak();
            _engellendi = false;
            _zamanAsimi = false;
            _baslangic = DateTime.Now;
            _ilerleme.Deger = 0;
            _tekrar.Visible = false;
            _durum.Text = "Yüz aranıyor…";
            _durum.ForeColor = Tema.Metin;
        }

        private void KayitKareleriniBirak()
        {
            foreach (Mat m in _kayitKareleri) m.Dispose();
            _kayitKareleri.Clear();
        }

        private void AnimasyonAdimi(object? sender, EventArgs e)
        {
            _taramaOrani += 0.018f * _taramaYonu;
            if (_taramaOrani >= 1) { _taramaOrani = 1; _taramaYonu = -1; }
            if (_taramaOrani <= 0) { _taramaOrani = 0; _taramaYonu = 1; }
            _goruntu.Invalidate();

            if (_hazir && !_engellendi && !_tamamlandi && !_zamanAsimi &&
                (DateTime.Now - _baslangic).TotalSeconds > ZamanAsimiSaniye)
            {
                _zamanAsimi = true;
                _durum.Text = "Yüz algılanamadı. Işığı kontrol edip tekrar deneyin.";
                _durum.ForeColor = Tema.Kirmizi;
                _tekrar.Visible = true;
            }
        }

        private void GoruntuUzeriniCiz(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = _goruntu.ClientRectangle;

            // Köşe parantezleri (neon mor)
            Color koseRengi = _tamamlandi ? Tema.Camgobegi : Tema.Mor;
            using (var kose = new Pen(koseRengi, 4f))
            {
                const int L = 36, P = 12;
                g.DrawLines(kose, new[] { new System.Drawing.Point(P, P + L), new System.Drawing.Point(P, P), new System.Drawing.Point(P + L, P) });
                g.DrawLines(kose, new[] { new System.Drawing.Point(r.Right - P - L, P), new System.Drawing.Point(r.Right - P, P), new System.Drawing.Point(r.Right - P, P + L) });
                g.DrawLines(kose, new[] { new System.Drawing.Point(P, r.Bottom - P - L), new System.Drawing.Point(P, r.Bottom - P), new System.Drawing.Point(P + L, r.Bottom - P) });
                g.DrawLines(kose, new[] { new System.Drawing.Point(r.Right - P - L, r.Bottom - P), new System.Drawing.Point(r.Right - P, r.Bottom - P), new System.Drawing.Point(r.Right - P, r.Bottom - P - L) });
            }

            if (_servis.SimulasyonModu)
            {
                using var font = new Font("Segoe UI", 11f, FontStyle.Bold);
                using var firca = new SolidBrush(Tema.MorAcik);
                g.DrawString("SİMÜLASYON", font, firca, 18, r.Bottom - 40);
            }

            if (_tamamlandi) return;

            // Tarama çizgisi (camgöbeği)
            int y = (int)(r.Height * _taramaOrani);
            var bant = new Rectangle(0, Math.Max(0, y - 18), r.Width, 36);
            using (var parilti = new LinearGradientBrush(bant, Color.FromArgb(0, Tema.Camgobegi), Color.FromArgb(70, Tema.Camgobegi), 90f))
            {
                parilti.SetBlendTriangularShape(0.5f);
                g.FillRectangle(parilti, bant);
            }
            using var cizgi = new Pen(Color.FromArgb(220, Tema.Camgobegi), 2f);
            g.DrawLine(cizgi, 0, y, r.Width, y);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var parilti = new Pen(Color.FromArgb(70, Tema.Mor), 8f))
                g.DrawRectangle(parilti, 4, 4, ClientSize.Width - 9, ClientSize.Height - 9);
            using (var cerceve = new Pen(Tema.Mor, 3f))
                g.DrawRectangle(cerceve, 1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
            using var goruntuCercevesi = new Pen(Tema.Mor, 2f);
            g.DrawRectangle(goruntuCercevesi, Rectangle.Inflate(_goruntu.Bounds, 2, 2));
        }

        private void GuvenliCalistir(Action eylem)
        {
            if (_kapaniyor || IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) BeginInvoke(eylem);
                else eylem();
            }
            catch (InvalidOperationException)
            {
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private void Surukle(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1 /* WM_NCLBUTTONDOWN */, (IntPtr)2 /* HTCAPTION */, IntPtr.Zero);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _kapaniyor = true;
            _animasyon.Stop();
            _servis.KareAlindi -= KareAlindi;
            _servis.Dispose();
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animasyon.Dispose();
                _servis.Dispose();
                _goruntu.Image?.Dispose();
                _tanici?.Dispose();
                KayitKareleriniBirak();
            }
            base.Dispose(disposing);
        }
    }
}
