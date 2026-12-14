using System.Drawing.Drawing2D;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Services;

namespace SimitProjesi.Forms
{
    /// <summary>
    /// Neon mor çerçeveli Face ID doğrulama penceresi. Yüz art arda yeterli karede algılanınca
    /// DialogResult.OK ile kapanır. Kamera yoksa servis otomatik olarak demo simülasyonuna düşer.
    /// </summary>
    public sealed class FaceIdForm : Form
    {
        private const int GerekliArdisikKare = 12;
        private const int ZamanAsimiSaniye = 25;

        private readonly FaceIdService _servis = new();
        private readonly PictureBox _goruntu;
        private readonly Label _durum;
        private readonly Label _mod;
        private readonly BataryaCubugu _ilerleme;
        private readonly Button _tekrar;
        private readonly System.Windows.Forms.Timer _animasyon = new() { Interval = 30 };

        private int _ardisik;
        private float _taramaOrani;
        private float _taramaYonu = 1;
        private DateTime _baslangic;
        private bool _tamamlandi;
        private bool _zamanAsimi;
        private bool _kapaniyor;

        public FaceIdForm(string kullaniciAdi, string aracKodu)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 640);
            BackColor = Tema.Arkaplan;
            ForeColor = Tema.Metin;
            Font = Tema.Normal;
            ShowInTaskbar = false;
            KeyPreview = true;
            DoubleBuffered = true;
            Padding = new Padding(4);

            var baslik = new Label
            {
                Text = "FACE ID DOĞRULAMA",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Tema.Camgobegi,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 22, 500, 34)
            };
            var alt = new Label
            {
                Text = $"{kullaniciAdi} • {aracKodu} kilidini açmak için kameraya bakın",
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
                Bounds = new Rectangle(30, 512, 480, 30)
            };

            var iptal = Tema.IkincilButon("İptal", 150, 40);
            iptal.Location = new Point(110, 568);
            iptal.DialogResult = DialogResult.Cancel;
            CancelButton = iptal;

            _tekrar = Tema.AnaButon("Tekrar Dene", 150, 40);
            _tekrar.Location = new Point(280, 568);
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
            }
            catch (ObjectDisposedException)
            {
                // Pencere başlatma sırasında kapatıldı.
            }
        }

        private void ModuGoster()
        {
            if (IsDisposed) return;
            _mod.Text = _servis.ModAciklamasi;
            _mod.ForeColor = _servis.SimulasyonModu ? Tema.MorAcik : Tema.Camgobegi;
        }

        private void KareAlindi(object? sender, YuzKaresiEventArgs e)
        {
            if (_kapaniyor || IsDisposed || !IsHandleCreated)
            {
                e.Kare.Dispose();
                return;
            }
            try
            {
                BeginInvoke(() => KareIsle(e));
            }
            catch (InvalidOperationException)
            {
                e.Kare.Dispose();
            }
        }

        private void KareIsle(YuzKaresiEventArgs e)
        {
            if (_kapaniyor || IsDisposed)
            {
                e.Kare.Dispose();
                return;
            }

            Image? eski = _goruntu.Image;
            _goruntu.Image = e.Kare;
            eski?.Dispose();

            if (_tamamlandi || _zamanAsimi) return;

            if (e.YuzSayisi == 1)
            {
                _ardisik++;
                _durum.Text = "Yüz algılandı, sabit durun…";
                _durum.ForeColor = Tema.Camgobegi;
            }
            else if (e.YuzSayisi > 1)
            {
                _ardisik = 0;
                _durum.Text = "Birden fazla yüz algılandı";
                _durum.ForeColor = Tema.Kirmizi;
            }
            else
            {
                _ardisik = Math.Max(0, _ardisik - 2);
                _durum.Text = "Yüz aranıyor…";
                _durum.ForeColor = Tema.Metin;
            }

            _ilerleme.Deger = _ardisik * 100.0 / GerekliArdisikKare;
            if (_ardisik >= GerekliArdisikKare)
                Onayla();
        }

        private async void Onayla()
        {
            _tamamlandi = true;
            _ilerleme.Deger = 100;
            _durum.Text = "✓ Kimlik doğrulandı — kilit açılıyor";
            _durum.ForeColor = Tema.Camgobegi;
            await Task.Delay(800);
            if (!IsDisposed)
                DialogResult = DialogResult.OK;
        }

        private void SayaciSifirla()
        {
            _ardisik = 0;
            _zamanAsimi = false;
            _baslangic = DateTime.Now;
            _ilerleme.Deger = 0;
            _tekrar.Visible = false;
            _durum.Text = "Yüz aranıyor…";
            _durum.ForeColor = Tema.Metin;
        }

        private void AnimasyonAdimi(object? sender, EventArgs e)
        {
            _taramaOrani += 0.018f * _taramaYonu;
            if (_taramaOrani >= 1) { _taramaOrani = 1; _taramaYonu = -1; }
            if (_taramaOrani <= 0) { _taramaOrani = 0; _taramaYonu = 1; }
            _goruntu.Invalidate();

            if (!_tamamlandi && !_zamanAsimi && (DateTime.Now - _baslangic).TotalSeconds > ZamanAsimiSaniye)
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
                g.DrawLines(kose, new[] { new Point(P, P + L), new Point(P, P), new Point(P + L, P) });
                g.DrawLines(kose, new[] { new Point(r.Right - P - L, P), new Point(r.Right - P, P), new Point(r.Right - P, P + L) });
                g.DrawLines(kose, new[] { new Point(P, r.Bottom - P - L), new Point(P, r.Bottom - P), new Point(P + L, r.Bottom - P) });
                g.DrawLines(kose, new[] { new Point(r.Right - P - L, r.Bottom - P), new Point(r.Right - P, r.Bottom - P), new Point(r.Right - P, r.Bottom - P - L) });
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
            }
            base.Dispose(disposing);
        }
    }
}
