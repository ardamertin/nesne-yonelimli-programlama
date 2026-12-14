namespace SimitProjesi.Forms.Kontroller
{
    /// <summary>Sol menü butonu; aktifken neon mor şerit gösterir.</summary>
    internal sealed class SidebarButon : Button
    {
        private readonly string _etiket;
        private bool _aktif;

        public SidebarButon(string ikon, string metin)
        {
            // Metin OnPaint'te tek satır çizilir (uzun başlıklar alt satıra kaymasın).
            _etiket = $"{ikon}  {metin}";
            Text = string.Empty;
            AccessibleName = metin;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = Tema.KartAcik;
            FlatAppearance.MouseDownBackColor = Tema.Cizgi;
            BackColor = Tema.Kart;
            ForeColor = Tema.MetinSoluk;
            Font = Tema.Kalin;
            TextAlign = ContentAlignment.MiddleLeft;
            UseMnemonic = false;
            Padding = new Padding(16, 0, 0, 0);
            Size = new Size(236, 50);
            Margin = new Padding(0, 0, 0, 4);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        public bool Aktif
        {
            get => _aktif;
            set
            {
                _aktif = value;
                BackColor = value ? Tema.KartAcik : Tema.Kart;
                ForeColor = value ? Tema.Metin : Tema.MetinSoluk;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var alan = new Rectangle(Padding.Left, 0, Width - Padding.Left - 4, Height);
            TextRenderer.DrawText(e.Graphics, _etiket, Font, alan, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (!_aktif) return;
            using var mor = new SolidBrush(Tema.Mor);
            e.Graphics.FillRectangle(mor, 0, 8, 4, Height - 16);
        }
    }
}
