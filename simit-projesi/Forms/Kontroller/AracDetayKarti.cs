using System.Drawing.Drawing2D;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Kontroller
{
    /// <summary>
    /// Haritada pine tıklanınca sağda açılan neon mor çerçeveli araç detay / kiralama kartı.
    /// Araca özel dinamik QR kod (30 sn'de bir yenilenir) ve "QR Okut / Face ID ile Kilidi Aç" butonu içerir.
    /// </summary>
    internal sealed class AracDetayKarti : Panel
    {
        public const int KartGenisligi = 336;
        public const int KartYuksekligi = 512;
        private const int Kenar = 22;
        private const int Yaricap = 18;
        private const int QrBoyutu = 104;

        private readonly System.Windows.Forms.Timer _qrSayaci = new() { Interval = 1000 };
        private Tasit? _tasit;
        private DinamikQr? _qr;
        private PictureBox? _qrKutusu;
        private Label? _qrSure;

        public AracDetayKarti()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Size = new Size(KartGenisligi, KartYuksekligi);
            BackColor = Tema.Kart;
            Visible = false;
            _qrSayaci.Tick += (_, _) => QrTazele();
        }

        public Tasit? Tasit => _tasit;

        /// <summary>Kartta şu an gösterilen dinamik QR (tarama penceresi aynı görseli okur).</summary>
        public DinamikQr? GuncelQr => _qr;

        public event EventHandler<Tasit>? KiralaTiklandi;
        public event EventHandler? Kapatildi;

        public void Goster(Tasit tasit, string istasyonAdi, Sure ornekSure)
        {
            ArgumentNullException.ThrowIfNull(tasit);
            ArgumentNullException.ThrowIfNull(ornekSure);
            _tasit = tasit;
            _qr = null;

            SuspendLayout();
            _qrKutusu?.Image?.Dispose();
            while (Controls.Count > 0) Controls[0].Dispose();

            int ic = Width - 2 * Kenar;
            int solGenislik = ic - QrBoyutu - 12;
            Ekle(Etiket("ARAÇ DETAYI", Tema.KucukKalin, Tema.Camgobegi, Kenar, 20));

            var kapat = new Button
            {
                Text = "✕",
                Size = new Size(30, 30),
                Location = new Point(Width - Kenar - 26, 12),
                FlatStyle = FlatStyle.Flat,
                BackColor = Tema.Kart,
                ForeColor = Tema.MetinSoluk,
                Font = Tema.Kalin,
                Cursor = Cursors.Hand,
                TabStop = false,
                UseVisualStyleBackColor = false
            };
            kapat.FlatAppearance.BorderSize = 0;
            kapat.FlatAppearance.MouseOverBackColor = Tema.KartAcik;
            kapat.FlatAppearance.MouseDownBackColor = Tema.Cizgi;
            kapat.Click += (_, _) => Kapat();
            Ekle(kapat);

            Ekle(Etiket(tasit.Kod, Tema.Buyuk, Tema.Metin, Kenar - 3, 42));
            Color turRengi = tasit.Tip == "Scooter" ? Tema.Mor : Tema.Camgobegi;
            Ekle(Etiket(TurBasligi(tasit.Tip), Tema.KucukKalin, turRengi, Kenar, 88));
            var istasyon = Etiket("◉ " + istasyonAdi, Tema.Normal, Tema.MetinSoluk, Kenar, 108);
            istasyon.AutoSize = false;
            istasyon.AutoEllipsis = true;
            istasyon.Size = new Size(solGenislik, 22);
            Ekle(istasyon);

            // ---- Dinamik QR ----
            _qrKutusu = new PictureBox
            {
                Location = new Point(Width - Kenar - QrBoyutu, 46),
                Size = new Size(QrBoyutu, QrBoyutu),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            Ekle(_qrKutusu);
            _qrSure = Etiket("", Tema.Kucuk, Tema.MetinSoluk, 0, 46 + QrBoyutu + 4);
            Ekle(_qrSure);
            QrTazele();

            bool kritik = KiralamaServisi.KritikBatarya(tasit);
            (string durumMetni, Color durumRengi) = tasit.Durum != TasitDurumu.Musait
                ? ("● " + Tema.DurumAdi(tasit.Durum), Tema.MetinSoluk)
                : kritik ? ("● Düşük batarya — kiralanamaz", Tema.Kirmizi)
                         : ("● Müsait • hemen kiralanabilir", Tema.Camgobegi);
            var durum = Etiket(durumMetni, Tema.KucukKalin, durumRengi, Kenar, 138);
            durum.AutoSize = false;
            durum.AutoEllipsis = true;
            durum.Size = new Size(solGenislik, 20);
            Ekle(durum);

            const int yBatarya = 178;
            if (tasit.BataryaVarMi)
            {
                Ekle(Etiket("Batarya", Tema.Normal, Tema.MetinSoluk, Kenar, yBatarya));
                var deger = Etiket($"%{tasit.BataryaYuzdesi:0}", Tema.AltBaslik, kritik ? Tema.Kirmizi : Tema.Camgobegi, 0, yBatarya - 3);
                deger.Left = Width - Kenar - TextRenderer.MeasureText(deger.Text, Tema.AltBaslik).Width;
                Ekle(deger);
                Ekle(new BataryaCubugu { Location = new Point(Kenar, yBatarya + 28), Width = ic, Height = 10, Deger = tasit.BataryaYuzdesi });
            }
            else
            {
                Ekle(Etiket("Pedal gücü • batarya yok", Tema.Normal, Tema.MetinSoluk, Kenar, yBatarya + 8));
            }

            Ekle(new Panel { Location = new Point(Kenar, 232), Size = new Size(ic, 1), BackColor = Tema.Cizgi });

            Para acilis = KiralamaServisi.AcilisUcreti(tasit);
            Satir("Dakika ücreti", $"{KiralamaServisi.BirimDakikaUcreti(tasit)} / dk", Tema.Kalin, Tema.Metin, 246);
            Satir("Açılış ücreti", acilis.Tutar > 0 ? acilis.ToString() : "Yok", Tema.Kalin, Tema.Metin, 276);
            // Polimorfik hesap: her taşıt kendi DakikaUcretiHesapla override'ını kullanır (tarife çarpanı dahil).
            Satir($"Tahmini {ornekSure} ücreti", tasit.DakikaUcretiHesapla(ornekSure).ToString(), Tema.AltBaslik, Tema.Camgobegi, 306);
            Color tarifeRengi = Tarife.Carpan > 1 ? Tema.Mor : Tarife.Carpan < 1 ? Tema.Camgobegi : Tema.MetinSoluk;
            Satir("Tarife", $"{Tarife.Ad(Tarife.Mod)} • {Tarife.Carpan:0.0}x", Tema.KucukKalin, tarifeRengi, 340);

            Ekle(new Panel { Location = new Point(Kenar, 372), Size = new Size(ic, 1), BackColor = Tema.Cizgi });
            var ipucu = Etiket("Çift doğrulama: önce aracın QR kodu okutulur,\nardından Face ID ile kilit açılır.",
                Tema.Kucuk, Tema.MetinSoluk, Kenar, 384);
            Ekle(ipucu);

            var kirala = Tema.AnaButon("▣  QR Okut / Face ID ile Kilidi Aç", ic, 50);
            kirala.Location = new Point(Kenar, KartYuksekligi - Kenar - 50);
            if (tasit.Durum != TasitDurumu.Musait)
                Tema.PasifYap(kirala, Tema.DurumAdi(tasit.Durum), Tema.MetinSoluk);
            else if (!tasit.MusaitMi)
                Tema.PasifYap(kirala, "Düşük Batarya", Tema.Kirmizi);
            kirala.Click += (_, _) => { if (_tasit is not null) KiralaTiklandi?.Invoke(this, _tasit); };
            Ekle(kirala);

            ResumeLayout();
            Visible = true;
            BringToFront();
            _qrSayaci.Start();
        }

        /// <summary>QR penceresi değiştiyse yeni kod üretir; geri sayımı günceller.</summary>
        private void QrTazele()
        {
            if (_tasit is null || _qrKutusu is null || _qrSure is null) return;
            DateTime simdi = DateTime.Now;
            if (_qr is null || _qr.KalanSaniye(simdi) == 0)
            {
                _qr = QrKodServisi.Uret(_tasit.Kod, simdi);
                Image? eski = _qrKutusu.Image;
                _qrKutusu.Image = QrKodServisi.Gorsel(_qr.Icerik, Tema.Arkaplan, Color.White);
                eski?.Dispose();
            }
            _qrSure.Text = $"QR • {_qr.KalanSaniye(simdi)} sn";
            _qrSure.Left = _qrKutusu.Left + (_qrKutusu.Width - TextRenderer.MeasureText(_qrSure.Text, Tema.Kucuk).Width) / 2;
        }

        /// <summary>Tarama penceresine verilecek, kartta görünen QR'ın bir kopyası.</summary>
        public Bitmap? QrGoruntusuKopyala() => _qrKutusu?.Image is Image img ? new Bitmap(img) : null;

        public void Kapat()
        {
            if (!Visible) return;
            _qrSayaci.Stop();
            Visible = false;
            _tasit = null;
            _qr = null;
            Kapatildi?.Invoke(this, EventArgs.Empty);
        }

        private static string TurBasligi(string tip) => tip switch
        {
            "ElektrikliBisiklet" => "ELEKTRİKLİ BİSİKLET",
            _ => Tema.TurAdi(tip).ToUpperInvariant()
        };

        private void Satir(string baslik, string deger, Font font, Color renk, int y)
        {
            Ekle(Etiket(baslik, Tema.Normal, Tema.MetinSoluk, Kenar, y + 2));
            var d = Etiket(deger, font, renk, 0, y);
            d.Left = Width - Kenar - TextRenderer.MeasureText(deger, font).Width;
            Ekle(d);
        }

        private void Ekle(Control c) => Controls.Add(c);

        private static Label Etiket(string metin, Font font, Color renk, int x, int y) => new()
        {
            Text = metin,
            Font = font,
            ForeColor = renk,
            BackColor = Tema.Kart,
            AutoSize = true,
            Location = new Point(x, y)
        };

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            // Harita (ayrı pencere) üzerinde köşelerin temiz görünmesi için kartı yuvarlak bölgeye kırp.
            using var yol = Tema.YuvarlakDikdortgen(new Rectangle(0, 0, Width, Height), Yaricap);
            Region?.Dispose();
            Region = new Region(yol);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Tema.Kart);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var yol = Tema.YuvarlakDikdortgen(new Rectangle(1, 1, Width - 3, Height - 3), Yaricap - 1);
            using var kalem = new Pen(Tema.Mor, 2.5f);
            g.DrawPath(kalem, yol);
            using var ust = new LinearGradientBrush(new Rectangle(0, 0, Width, 4), Tema.Mor, Tema.Camgobegi, 0f);
            g.FillRectangle(ust, Yaricap, 2, Width - 2 * Yaricap, 3);
            if (_qrKutusu is not null)
            {
                using var qrCerceve = new Pen(Tema.Camgobegi, 2f);
                g.DrawRectangle(qrCerceve, Rectangle.Inflate(_qrKutusu.Bounds, 3, 3));
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _qrSayaci.Dispose();
                _qrKutusu?.Image?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
