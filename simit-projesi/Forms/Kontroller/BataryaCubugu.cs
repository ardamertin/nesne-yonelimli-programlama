using System.Drawing.Drawing2D;
using SimitProjesi.Models;

namespace SimitProjesi.Forms.Kontroller
{
    /// <summary>Neon mor → camgöbeği gradyanlı ilerleme çubuğu; kritik seviyede kırmızı.</summary>
    internal sealed class BataryaCubugu : Control
    {
        private double _deger;

        public BataryaCubugu()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Height = 10;
            BackColor = Tema.Kart;
        }

        /// <summary>0-100 arası.</summary>
        public double Deger
        {
            get => _deger;
            set
            {
                _deger = Math.Clamp(value, 0, 100);
                Invalidate();
            }
        }

        /// <summary>Bu değerin altı kırmızı çizilir. 0 → hiç kırmızı olmaz.</summary>
        public double KritikEsik { get; set; } = Tasit.MinimumKiralamaBataryasi;

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int yaricap = Math.Max(1, Height / 2 - 1);
            var iz = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var izYolu = Tema.YuvarlakDikdortgen(iz, yaricap))
            using (var izFirca = new SolidBrush(Tema.Cizgi))
                g.FillPath(izFirca, izYolu);

            int dolu = (int)Math.Round((Width - 1) * _deger / 100.0);
            if (dolu < Height) return;

            var dolguAlani = new Rectangle(0, 0, dolu, Height - 1);
            using var dolguYolu = Tema.YuvarlakDikdortgen(dolguAlani, yaricap);
            using Brush firca = _deger < KritikEsik
                ? new SolidBrush(Tema.Kirmizi)
                : new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, Width), Height), Tema.Mor, Tema.Camgobegi, 0f);
            g.FillPath(firca, dolguYolu);
        }
    }
}
