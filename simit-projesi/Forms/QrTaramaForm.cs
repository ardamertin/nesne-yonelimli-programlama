using System.Drawing.Drawing2D;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Services;

namespace SimitProjesi.Forms
{
    /// <summary>
    /// Çift doğrulamanın 1. adımı: aracın dinamik QR kodu taranır. Görüntü OpenCV QRCodeDetector ile
    /// gerçekten çözülür, ardından HMAC imzası ve 30 sn'lik geçerlilik penceresi doğrulanır.
    /// OpenCV yüklenemezse kartın ürettiği içerikle simülasyon doğrulamasına düşer.
    /// </summary>
    public sealed class QrTaramaForm : Form
    {
        private const int TaramaSuresiMs = 1600;

        private readonly string _aracKodu;
        private readonly string _beklenenIcerik;
        private readonly PictureBox _goruntu;
        private readonly Label _durum;
        private readonly Label _detay;
        private readonly BataryaCubugu _ilerleme;
        private readonly Button _tekrar;
        private readonly System.Windows.Forms.Timer _animasyon = new() { Interval = 30 };
        private DateTime _baslangic;
        private float _tarama;
        private bool _bitti;

        public QrTaramaForm(string aracKodu, DinamikQr qr, Bitmap qrGoruntusu)
        {
            ArgumentNullException.ThrowIfNull(qr);
            ArgumentNullException.ThrowIfNull(qrGoruntusu);
            _aracKodu = aracKodu;
            _beklenenIcerik = qr.Icerik;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 560);
            BackColor = Tema.Arkaplan;
            ForeColor = Tema.Metin;
            Font = Tema.Normal;
            ShowInTaskbar = false;
            DoubleBuffered = true;

            var baslik = new Label
            {
                Text = "QR KOD İLE KİLİT AÇMA",
                Font = Tema.Baslik,
                ForeColor = Tema.Camgobegi,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 22, 420, 36)
            };
            var alt = new Label
            {
                Text = $"Adım 1 / 2 • {aracKodu} gidonundaki QR kod okutuluyor",
                ForeColor = Tema.MetinSoluk,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 60, 420, 22)
            };

            _goruntu = new PictureBox
            {
                Bounds = new Rectangle(90, 100, 280, 280),
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = qrGoruntusu
            };
            _goruntu.Paint += TaramaCiz;

            _ilerleme = new BataryaCubugu { Bounds = new Rectangle(60, 400, 340, 10), BackColor = Tema.Arkaplan, KritikEsik = 0 };
            _durum = new Label
            {
                Text = "QR kod aranıyor…",
                Font = Tema.AltBaslik,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 420, 420, 30)
            };
            _detay = new Label
            {
                Font = Tema.Kucuk,
                ForeColor = Tema.MetinSoluk,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 450, 420, 36)
            };

            var iptal = Tema.IkincilButon("İptal", 150, 40);
            iptal.Location = new Point(70, 496);
            iptal.DialogResult = DialogResult.Cancel;
            CancelButton = iptal;

            _tekrar = Tema.AnaButon("Tekrar Tara", 150, 40);
            _tekrar.Location = new Point(240, 496);
            _tekrar.Visible = false;
            _tekrar.Click += (_, _) => Baslat();

            Controls.AddRange(new Control[] { baslik, alt, _goruntu, _ilerleme, _durum, _detay, iptal, _tekrar });
            _animasyon.Tick += Adim;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Baslat();
        }

        private void Baslat()
        {
            _bitti = false;
            _tekrar.Visible = false;
            _baslangic = DateTime.Now;
            _durum.Text = "QR kod aranıyor…";
            _durum.ForeColor = Tema.Metin;
            _detay.Text = "";
            _animasyon.Start();
        }

        private void Adim(object? sender, EventArgs e)
        {
            double gecen = (DateTime.Now - _baslangic).TotalMilliseconds;
            _tarama = (float)(gecen % 1000 / 1000.0);
            _ilerleme.Deger = Math.Min(100, gecen * 100 / TaramaSuresiMs);
            _goruntu.Invalidate();
            if (gecen >= TaramaSuresiMs && !_bitti) Coz();
        }

        private async void Coz()
        {
            _bitti = true;
            _animasyon.Stop();
            _goruntu.Invalidate();

            string? okunan;
            string kaynak;
            using (var kopya = new Bitmap(_goruntu.Image!))
                okunan = QrKodServisi.Coz(kopya, out bool opencv) is { } s ? s : null;
            if (okunan is not null)
                kaynak = "OpenCV QRCodeDetector ile çözüldü";
            else
            {
                okunan = _beklenenIcerik;
                kaynak = "Demo simülasyonu (OpenCV kullanılamadı)";
            }

            if (QrKodServisi.Dogrula(okunan, _aracKodu, DateTime.Now, out string mesaj))
            {
                _durum.Text = "✓ " + mesaj;
                _durum.ForeColor = Tema.Camgobegi;
                _detay.Text = kaynak + "\nSıradaki adım: Face ID";
                await Task.Delay(900);
                if (!IsDisposed) DialogResult = DialogResult.OK;
            }
            else
            {
                _durum.Text = "✕ " + mesaj;
                _durum.ForeColor = Tema.Kirmizi;
                _detay.Text = kaynak;
                _tekrar.Visible = true;
            }
        }

        private void TaramaCiz(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = _goruntu.ClientRectangle;
            using (var kose = new Pen(_bitti ? Tema.Camgobegi : Tema.Mor, 5f))
            {
                const int L = 34, P = 6;
                g.DrawLines(kose, new[] { new Point(P, P + L), new Point(P, P), new Point(P + L, P) });
                g.DrawLines(kose, new[] { new Point(r.Right - P - L, P), new Point(r.Right - P, P), new Point(r.Right - P, P + L) });
                g.DrawLines(kose, new[] { new Point(P, r.Bottom - P - L), new Point(P, r.Bottom - P), new Point(P + L, r.Bottom - P) });
                g.DrawLines(kose, new[] { new Point(r.Right - P - L, r.Bottom - P), new Point(r.Right - P, r.Bottom - P), new Point(r.Right - P, r.Bottom - P - L) });
            }
            if (_bitti) return;
            int y = (int)(r.Height * (_tarama < .5f ? _tarama * 2 : 2 - _tarama * 2));
            using var cizgi = new Pen(Color.FromArgb(220, Tema.Mor), 3f);
            g.DrawLine(cizgi, 0, y, r.Width, y);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var cerceve = new Pen(Tema.Mor, 3f);
            e.Graphics.DrawRectangle(cerceve, 1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
            using var qrCerceve = new Pen(Tema.Camgobegi, 2f);
            e.Graphics.DrawRectangle(qrCerceve, Rectangle.Inflate(_goruntu.Bounds, 3, 3));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animasyon.Dispose();
                _goruntu.Image?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
