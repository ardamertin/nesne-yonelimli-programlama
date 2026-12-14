using System.Drawing.Drawing2D;

namespace SimitProjesi.Services
{
    /// <summary>Kamera yokken Face ID için sentetik tarama görüntüsü üretir.</summary>
    internal sealed class FaceIdSimulasyon
    {
        private const int Genislik = 640;
        private const int Yukseklik = 480;
        private const double AlgilamaBaslangici = 1.2;

        private static readonly Color Arkaplan = ColorTranslator.FromHtml("#0B1021");
        private static readonly Color Mor = ColorTranslator.FromHtml("#9D4EDD");
        private static readonly Color Camgobegi = ColorTranslator.FromHtml("#00F5D4");

        private readonly string _neden;

        public FaceIdSimulasyon(string neden) => _neden = neden;

        public Bitmap KareUret(double saniye, out int yuzSayisi)
        {
            var bmp = new Bitmap(Genislik, Yukseklik);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Arkaplan);

            // Izgara
            using (var izgara = new Pen(Color.FromArgb(28, Camgobegi)))
            {
                for (int x = 0; x < Genislik; x += 32) g.DrawLine(izgara, x, 0, x, Yukseklik);
                for (int y = 0; y < Yukseklik; y += 32) g.DrawLine(izgara, 0, y, Genislik, y);
            }

            // Hafif nefes alma hareketi
            float salinim = (float)Math.Sin(saniye * 2.2) * 4f;
            var kafa = new RectangleF(Genislik / 2f - 95, 95 + salinim, 190, 240);

            using (var dolgu = new LinearGradientBrush(kafa, Color.FromArgb(70, Camgobegi), Color.FromArgb(20, Mor), 90f))
                g.FillEllipse(dolgu, kafa);
            using (var cizgi = new Pen(Color.FromArgb(170, Camgobegi), 2f))
            {
                g.DrawEllipse(cizgi, kafa);
                // Gözler, burun, ağız
                g.DrawEllipse(cizgi, kafa.X + 48, kafa.Y + 90, 30, 14);
                g.DrawEllipse(cizgi, kafa.Right - 78, kafa.Y + 90, 30, 14);
                g.DrawLine(cizgi, kafa.X + 95, kafa.Y + 115, kafa.X + 88, kafa.Y + 150);
                g.DrawArc(cizgi, kafa.X + 62, kafa.Y + 155, 66, 30, 20, 140);
                // Omuzlar
                g.DrawArc(cizgi, Genislik / 2f - 190, kafa.Bottom + 10, 380, 200, 200, 140);
            }

            // Yüz noktaları
            var rnd = new Random((int)(saniye * 10));
            using (var nokta = new SolidBrush(Color.FromArgb(200, Camgobegi)))
            {
                for (int i = 0; i < 26; i++)
                {
                    double aci = i / 26.0 * Math.PI * 2;
                    float px = kafa.X + kafa.Width / 2 + (float)(Math.Cos(aci) * (kafa.Width / 2 - 14));
                    float py = kafa.Y + kafa.Height / 2 + (float)(Math.Sin(aci) * (kafa.Height / 2 - 14));
                    float r = rnd.Next(2, 4);
                    g.FillEllipse(nokta, px - r, py - r, r * 2, r * 2);
                }
            }

            yuzSayisi = saniye >= AlgilamaBaslangici ? 1 : 0;
            if (yuzSayisi == 1)
            {
                var kutu = Rectangle.Round(RectangleF.Inflate(kafa, 18, 10));
                using var mor = new Pen(Mor, 3f);
                g.DrawRectangle(mor, kutu);
                using var etiketFont = new Font("Segoe UI", 10f, FontStyle.Bold);
                using var morFirca = new SolidBrush(Mor);
                g.FillRectangle(morFirca, kutu.X, kutu.Y - 24, 132, 22);
                g.DrawString("YÜZ ALGILANDI", etiketFont, Brushes.White, kutu.X + 6, kutu.Y - 22);
            }

            using (var yaziFont = new Font("Segoe UI", 9f))
            using (var yazi = new SolidBrush(Color.FromArgb(180, Color.White)))
            {
                g.DrawString("DEMO MODU", yaziFont, yazi, 14, 12);
                g.DrawString(_neden, yaziFont, yazi, 14, Yukseklik - 28);
            }

            return bmp;
        }
    }
}
