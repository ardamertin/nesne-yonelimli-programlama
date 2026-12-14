using System.Drawing.Drawing2D;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Kontroller
{
    /// <summary>Modern araç kartı: kod, tür, istasyon, batarya çubuğu, dakika ücreti, Kirala butonu.</summary>
    internal sealed class AracKarti : Panel
    {
        private readonly Color _cerceve;

        public AracKarti(Tasit tasit, string istasyonAdi)
        {
            Tasit = tasit;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Size = new Size(232, 212);
            Margin = new Padding(0, 4, 14, 4);
            BackColor = Tema.Arkaplan;

            bool kritik = KiralamaServisi.KritikBatarya(tasit);
            _cerceve = kritik ? Tema.Kirmizi : tasit.MusaitMi ? Tema.Mor : Tema.Cizgi;

            var kod = Etiket(tasit.Kod, Tema.KartKod, Tema.Metin, 16, 14);
            var tur = Etiket(Tema.TurAdi(tasit.Tip).ToUpperInvariant(), Tema.KucukKalin, Tema.Camgobegi, 18, 42);
            var istasyon = Etiket("◉ " + istasyonAdi, Tema.Kucuk, Tema.MetinSoluk, 16, 62);
            Controls.AddRange(new Control[] { kod, tur, istasyon });

            if (tasit.BataryaVarMi)
            {
                var bataryaBaslik = Etiket("Batarya", Tema.Kucuk, Tema.MetinSoluk, 16, 88);
                var bataryaDeger = Etiket($"%{tasit.BataryaYuzdesi:0}", Tema.KucukKalin,
                    kritik ? Tema.Kirmizi : Tema.Camgobegi, 0, 88);
                bataryaDeger.Left = Width - 16 - TextRenderer.MeasureText(bataryaDeger.Text, Tema.KucukKalin).Width;
                var cubuk = new BataryaCubugu { Location = new Point(16, 110), Width = Width - 32, Deger = tasit.BataryaYuzdesi };
                Controls.AddRange(new Control[] { bataryaBaslik, bataryaDeger, cubuk });
            }
            else
            {
                Controls.Add(Etiket("Pedal gücü • batarya yok", Tema.Kucuk, Tema.MetinSoluk, 16, 98));
            }

            Para birim = KiralamaServisi.BirimDakikaUcreti(tasit);
            Para acilis = KiralamaServisi.AcilisUcreti(tasit);
            var ucret = Etiket($"{birim} / dk", Tema.Kalin, Tema.Metin, 16, 128);
            var acilisEtiketi = Etiket(acilis.Tutar > 0 ? $"+ {acilis} açılış" : "açılış ücreti yok",
                Tema.Kucuk, Tema.MetinSoluk, 16, 148);
            Controls.AddRange(new Control[] { ucret, acilisEtiketi });

            var kirala = Tema.AnaButon("Kirala", Width - 32, 34);
            kirala.Location = new Point(16, 168);
            if (tasit.Durum != TasitDurumu.Musait)
                Tema.PasifYap(kirala, Tema.DurumAdi(tasit.Durum), Tema.MetinSoluk);
            else if (!tasit.MusaitMi)
                Tema.PasifYap(kirala, "Düşük Batarya", Tema.Kirmizi);
            kirala.Click += (_, _) => KiralaTiklandi?.Invoke(this, Tasit);
            Controls.Add(kirala);
        }

        public Tasit Tasit { get; }

        public event EventHandler<Tasit>? KiralaTiklandi;

        private static Label Etiket(string metin, Font font, Color renk, int x, int y) => new()
        {
            Text = metin,
            Font = font,
            ForeColor = renk,
            BackColor = Tema.Kart,
            AutoSize = true,
            Location = new Point(x, y)
        };

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Tema.Arkaplan);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, 1, Width - 3, Height - 3);
            using var yol = Tema.YuvarlakDikdortgen(r, 14);
            using var dolgu = new SolidBrush(Tema.Kart);
            using var kalem = new Pen(_cerceve, 2f);
            e.Graphics.FillPath(dolgu, yol);
            e.Graphics.DrawPath(kalem, yol);
        }
    }
}
