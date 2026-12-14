using System.Drawing.Drawing2D;

namespace SimitProjesi.Forms.Kontroller
{
    /// <summary>Yuvarlatılmış köşeli koyu lacivert kart. İçerik <see cref="Icerik"/> paneline eklenir.</summary>
    internal class KartPanel : Panel
    {
        private Color _cerceve = Tema.Cizgi;

        public KartPanel(string? baslik = null)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Tema.Arkaplan;
            Padding = new Padding(18, 14, 18, 14);
            Margin = new Padding(0, 0, 14, 14);

            Icerik = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart };
            Controls.Add(Icerik);

            if (baslik is not null)
            {
                BaslikEtiketi = new Label
                {
                    Text = baslik,
                    Dock = DockStyle.Top,
                    Height = 32,
                    Font = Tema.AltBaslik,
                    ForeColor = Tema.Metin,
                    BackColor = Tema.Kart
                };
                Controls.Add(BaslikEtiketi);
            }
        }

        public Panel Icerik { get; }
        public Label? BaslikEtiketi { get; }

        public Color CerceveRengi
        {
            get => _cerceve;
            set
            {
                _cerceve = value;
                Invalidate();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Tema.Arkaplan);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, 1, Width - 3, Height - 3);
            using var yol = Tema.YuvarlakDikdortgen(r, 12);
            using var dolgu = new SolidBrush(Tema.Kart);
            using var kalem = new Pen(_cerceve, 1.5f);
            e.Graphics.FillPath(dolgu, yol);
            e.Graphics.DrawPath(kalem, yol);
        }
    }
}
