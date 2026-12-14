using System.Drawing.Drawing2D;
using System.Reflection;

namespace SimitProjesi.Forms
{
    /// <summary>
    /// Simit tasarım sistemi. KESİN KURAL: yeşil renk kullanılmaz.
    /// </summary>
    internal static class Tema
    {
        // ---- Palet ----
        public static readonly Color Arkaplan = ColorTranslator.FromHtml("#0B1021");   // derin gece mavisi
        public static readonly Color Kart = ColorTranslator.FromHtml("#141B34");       // koyu lacivert (kart & sidebar)
        public static readonly Color Mor = ColorTranslator.FromHtml("#9D4EDD");        // neon mor (ana aksiyon, aktif çerçeve)
        public static readonly Color Camgobegi = ColorTranslator.FromHtml("#00F5D4");  // elektrik camgöbeği (ikincil vurgu)
        public static readonly Color Kirmizi = ColorTranslator.FromHtml("#FF2A5F");    // uyarı / düşük batarya

        // Türetilmiş tonlar (paletten)
        public static readonly Color MorAcik = ColorTranslator.FromHtml("#B57BEE");
        public static readonly Color MorKoyu = ColorTranslator.FromHtml("#7B2CBF");
        public static readonly Color KirmiziKoyu = ColorTranslator.FromHtml("#C81E48");
        public static readonly Color KartAcik = ColorTranslator.FromHtml("#1B2444");
        public static readonly Color Cizgi = ColorTranslator.FromHtml("#26305A");
        public static readonly Color Metin = ColorTranslator.FromHtml("#E8EAF6");
        public static readonly Color MetinSoluk = ColorTranslator.FromHtml("#8A93B8");

        // ---- Yazı tipleri ----
        public static readonly Font Normal = new("Segoe UI", 10f);
        public static readonly Font Kalin = new("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font Kucuk = new("Segoe UI", 8.5f);
        public static readonly Font KucukKalin = new("Segoe UI", 8.5f, FontStyle.Bold);
        public static readonly Font AltBaslik = new("Segoe UI Semibold", 12f);
        public static readonly Font Baslik = new("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font Buyuk = new("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font Sayac = new("Segoe UI Light", 46f);
        public static readonly Font KartKod = new("Segoe UI", 13f, FontStyle.Bold);

        public static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

        /// <summary>Harita (WebView2) sayfasına CSS değişkeni olarak aktarılan palet.</summary>
        public static Dictionary<string, string> WebPaleti() => new()
        {
            ["arkaplan"] = Hex(Arkaplan),
            ["kart"] = Hex(Kart),
            ["kartAcik"] = Hex(KartAcik),
            ["cizgi"] = Hex(Cizgi),
            ["mor"] = Hex(Mor),
            ["morAcik"] = Hex(MorAcik),
            ["camgobegi"] = Hex(Camgobegi),
            ["kirmizi"] = Hex(Kirmizi),
            ["metin"] = Hex(Metin),
            ["metinSoluk"] = Hex(MetinSoluk)
        };

        // ---- Bileşen fabrikaları ----

        public static Label Etiket(string metin, Font? font = null, Color? renk = null) => new()
        {
            Text = metin,
            Font = font ?? Normal,
            ForeColor = renk ?? Metin,
            BackColor = Color.Transparent,
            AutoSize = true,
            UseMnemonic = false
        };

        public static Button AnaButon(string metin, int genislik = 140, int yukseklik = 40)
        {
            var b = new Button
            {
                Text = metin,
                Size = new Size(genislik, yukseklik),
                FlatStyle = FlatStyle.Flat,
                BackColor = Mor,
                ForeColor = Color.White,
                Font = Kalin,
                Cursor = Cursors.Hand,
                UseMnemonic = false,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = MorAcik;
            b.FlatAppearance.MouseDownBackColor = MorKoyu;
            return b;
        }

        public static Button IkincilButon(string metin, int genislik = 120, int yukseklik = 36)
        {
            var b = new Button
            {
                Text = metin,
                Size = new Size(genislik, yukseklik),
                FlatStyle = FlatStyle.Flat,
                BackColor = Kart,
                ForeColor = Camgobegi,
                Font = Kalin,
                Cursor = Cursors.Hand,
                UseMnemonic = false,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = Camgobegi;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = KartAcik;
            b.FlatAppearance.MouseDownBackColor = Cizgi;
            return b;
        }

        public static void PasifYap(Button b, string metin, Color renk)
        {
            b.Enabled = false;
            b.Text = metin;
            b.BackColor = Cizgi;
            b.ForeColor = renk;
        }

        public static void GirdiStil(Control c)
        {
            c.BackColor = KartAcik;
            c.ForeColor = Metin;
            c.Font = Normal;
            switch (c)
            {
                case TextBox t:
                    t.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.DropDownStyle = ComboBoxStyle.DropDownList;
                    break;
                case NumericUpDown n:
                    n.BorderStyle = BorderStyle.FixedSingle;
                    break;
            }
        }

        public static void GridStil(DataGridView g)
        {
            g.BackgroundColor = Kart;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Cizgi;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 40;
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Arkaplan,
                ForeColor = Camgobegi,
                SelectionBackColor = Arkaplan,
                SelectionForeColor = Camgobegi,
                Font = KucukKalin,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            g.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Kart,
                ForeColor = Metin,
                SelectionBackColor = Mor,
                SelectionForeColor = Color.White,
                Font = Normal,
                Padding = new Padding(8, 0, 0, 0)
            };
            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = KartAcik };
            g.RowHeadersVisible = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.RowTemplate.Height = 36;

            typeof(DataGridView)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?
                .SetValue(g, true);
        }

        /// <summary>DataTable bağlı tablolarda tarih / para sütunlarını biçimlendirir.</summary>
        public static void SutunlariBicimlendir(DataGridView g)
        {
            foreach (DataGridViewColumn c in g.Columns)
            {
                if (c.ValueType == typeof(DateTime))
                    c.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                else if (c.ValueType == typeof(decimal))
                {
                    c.DefaultCellStyle.Format = "N2";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        public static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
        {
            var yol = new GraphicsPath();
            int d = yaricap * 2;
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static string TurAdi(string tip) => Models.Tasit.GorunenAd(tip);

        /// <summary>Türkçe büyük harf (i → İ): "E-Bisiklet" → "E-BİSİKLET".</summary>
        public static string TurBasligi(string tip) =>
            TurAdi(tip).ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));

        public static string DurumAdi(Models.TasitDurumu d) => d switch
        {
            Models.TasitDurumu.Musait => "Müsait",
            Models.TasitDurumu.Kullanimda => "Kullanımda",
            Models.TasitDurumu.Bakimda => "Bakımda",
            _ => d.ToString()
        };

        // ---- Mesajlar ----
        public static void Bilgi(IWin32Window? sahip, string mesaj) =>
            MessageBox.Show(sahip, mesaj, "Simit", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Uyari(IWin32Window? sahip, string mesaj) =>
            MessageBox.Show(sahip, mesaj, "Simit", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        /// <summary>ArgumentException'ın "(Parameter 'x')" ekini kırparak kullanıcıya gösterir.</summary>
        public static void Uyari(IWin32Window? sahip, Exception ex)
        {
            string mesaj = ex.Message;
            if (ex is ArgumentException { ParamName: not null } ae)
            {
                int i = mesaj.LastIndexOf(" (", StringComparison.Ordinal);
                if (i > 0 && mesaj.EndsWith(')') && mesaj.Contains(ae.ParamName, StringComparison.Ordinal))
                    mesaj = mesaj[..i];
            }
            Uyari(sahip, mesaj);
        }

        public static void Hata(IWin32Window? sahip, string mesaj) =>
            MessageBox.Show(sahip, mesaj, "Simit • Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Onay(IWin32Window? sahip, string mesaj) =>
            MessageBox.Show(sahip, mesaj, "Simit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    /// <summary>ComboBox öğesi.</summary>
    internal sealed record SecimOgesi(string Metin, object? Deger)
    {
        public override string ToString() => Metin;
    }
}
