namespace SimitProjesi.Forms.Kontroller
{
    /// <summary>Üst özet kartı (Toplam Araç, Aktif Sürüş, Cüzdan Bakiyesi).</summary>
    internal sealed class IstatistikKarti : KartPanel
    {
        private readonly Label _deger;
        private readonly Label _alt;

        public IstatistikKarti(string baslik, Color vurgu)
        {
            Dock = DockStyle.Fill;
            Padding = new Padding(20, 12, 18, 10);

            var serit = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = vurgu };
            var bosluk = new Panel { Dock = DockStyle.Left, Width = 14, BackColor = Tema.Kart };
            var ust = new Label
            {
                Text = baslik.ToUpperInvariant(),
                Dock = DockStyle.Top,
                Height = 22,
                Font = Tema.KucukKalin,
                ForeColor = Tema.MetinSoluk,
                BackColor = Tema.Kart
            };
            _deger = new Label
            {
                Text = "—",
                Dock = DockStyle.Fill,
                Font = Tema.Buyuk,
                ForeColor = vurgu,
                BackColor = Tema.Kart,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _alt = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 20,
                Font = Tema.Kucuk,
                ForeColor = Tema.MetinSoluk,
                BackColor = Tema.Kart
            };

            Icerik.Controls.Add(_deger);
            Icerik.Controls.Add(_alt);
            Icerik.Controls.Add(ust);
            Icerik.Controls.Add(bosluk);
            Icerik.Controls.Add(serit);
        }

        public void Guncelle(string deger, string altMetin = "")
        {
            _deger.Text = deger;
            _alt.Text = altMetin;
        }
    }
}
