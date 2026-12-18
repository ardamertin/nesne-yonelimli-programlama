using System.Data.Common;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Forms.Sayfalar;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms
{
    /// <summary>Sol dikey sidebar + üst özet kartları + sayfa alanı.</summary>
    public sealed class AnaForm : Form
    {
        private readonly UygulamaServisleri _s;
        private readonly List<(SidebarButon Buton, UserControl Sayfa)> _menu = new();
        private readonly Panel _sayfaAlani = new() { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan, Padding = new Padding(0, 6, 0, 0) };
        private readonly Label _sayfaBasligi = Tema.Etiket("", Tema.Baslik);
        private readonly Label _sayfaAciklamasi = Tema.Etiket("", Tema.Normal, Tema.MetinSoluk);
        private readonly IstatistikKarti _toplamArac = new("Toplam Araç", Tema.Mor);
        private readonly IstatistikKarti _aktifSurus = new("Aktif Sürüş", Tema.Camgobegi);
        private readonly IstatistikKarti _cuzdan = new("Cüzdan Bakiyesi", Tema.Mor);
        private readonly Label _uyeAdi = Tema.Etiket("", Tema.Kalin);
        private readonly Label _uyeBakiye = Tema.Etiket("", Tema.Kucuk, Tema.Camgobegi);
        private readonly Label _veritabani = Tema.Etiket("", Tema.Kucuk, Tema.MetinSoluk);
        private readonly AdminServisi _admin = new();
        private readonly TelefonSunucusu _telefon;
        private FiloYonetimiSayfasi? _filo;
        private UserControl? _aktifSayfa;

        public AnaForm(UygulamaServisleri servisler)
        {
            _s = servisler;

            Text = "Simit • Mikromobilite";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1440, 880);
            MinimumSize = new Size(1240, 760);
            BackColor = Tema.Arkaplan;
            ForeColor = Tema.Metin;
            Font = Tema.Normal;
            DoubleBuffered = true;

            var kiralama = new IstasyonlarKiralamaSayfasi(_s);
            var aktif = new AktifYolculukSayfasi(_s);
            var bakim = new BakimRaporSayfasi(_s);
            var uye = new UyeBakiyeSayfasi(_s);

            // Basılı QR → telefon → bu pencerede aynı kiralama akışı (yalnızca simüle QR adımı atlanır).
            _telefon = new TelefonSunucusu(kod => _s.Db.TasitlariGetir().FirstOrDefault(t => t.Kod == kod), Tema.WebPaleti());
            _telefon.KiralamaIstendi += (_, kod) =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(() =>
                {
                    if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                    Activate();
                    Goster(kiralama);
                    kiralama.TelefondanKirala(kod);
                });
            };
            _filo = new FiloYonetimiSayfasi(_s, _admin, _telefon);

            // Dock sırası: önce Fill, sonra Left.
            Controls.Add(AnaAlan());
            Controls.Add(Sidebar(new (string, string, UserControl)[]
            {
                ("◎", "İstasyonlar & Kiralama", kiralama),
                ("➤", "Aktif Yolculuk", aktif),
                ("⚙", "Bakım & Raporlar", bakim),
                ("◆", "Üye & Bakiye", uye),
                ("🔒", "Filo Yönetimi", _filo)
            }));

            kiralama.KiralamaBasladi += (_, _) => Goster(aktif);
            aktif.KiralamayaGit += (_, _) => Goster(kiralama);
            _s.VeriDegisti += (_, _) => TumunuYenile();
            _s.Oturum.Degisti += (_, _) => UyeBilgisiYaz();
            // Dinamik tarife değişince harita, kartlar ve tablolar anında yeni dakika ücretleriyle tazelenir.
            Tarife.Degisti += TarifeDegisti;
            _filo.CikisYapildi += (_, _) => Goster(kiralama);
            _veritabani.Text = "▣ " + (_s.Db.Saglayici == Data.VeritabaniSaglayici.Sqlite ? "SQLite • simit_local.db" : "SQL Server / LocalDB");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                _s.Oturum.VarsayilaniSec();
            }
            catch (DbException ex)
            {
                Tema.Hata(this, "Üyeler yüklenemedi:\n" + ex.Message);
            }
            Goster(_menu[0].Sayfa);
            TelefonSunucusunuBaslat();
        }

        /// <summary>Port meşgulse veya izin yoksa uygulama sessizce yalnızca masaüstü akışıyla devam eder.</summary>
        private async void TelefonSunucusunuBaslat()
        {
            try
            {
                await _telefon.BaslatAsync();
            }
            catch (Exception ex) when (ex is IOException or System.Net.Sockets.SocketException or InvalidOperationException)
            {
                System.Diagnostics.Debug.WriteLine("Telefon sunucusu başlatılamadı: " + ex.Message);
            }
        }

        private Control Sidebar((string Ikon, string Metin, UserControl Sayfa)[] ogeler)
        {
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 252, BackColor = Tema.Kart, Padding = new Padding(8, 0, 8, 16) };

            var logo = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Tema.Kart };
            var logoYazi = Tema.Etiket("◉ SİMİT", new Font("Segoe UI", 22f, FontStyle.Bold), Tema.Mor);
            logoYazi.Location = new Point(18, 24);
            var logoAlt = Tema.Etiket("MİKROMOBİLİTE", Tema.KucukKalin, Tema.Camgobegi);
            logoAlt.Location = new Point(24, 66);
            logo.Controls.Add(logoYazi);
            logo.Controls.Add(logoAlt);

            var menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Tema.Kart,
                Padding = new Padding(0, 8, 0, 0)
            };
            foreach (var (ikon, metin, sayfa) in ogeler)
            {
                var b = new SidebarButon(ikon, metin);
                b.Click += (_, _) => GosterYetkili(sayfa);
                menu.Controls.Add(b);
                _menu.Add((b, sayfa));
                sayfa.Visible = false;
                _sayfaAlani.Controls.Add(sayfa);
            }

            var uyeKarti = new KartPanel { Dock = DockStyle.Bottom, Height = 108, Margin = Padding.Empty, Padding = new Padding(16, 12, 12, 10) };
            uyeKarti.Icerik.BackColor = Tema.Kart;
            var uyeAkis = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, BackColor = Tema.Kart, WrapContents = false };
            uyeAkis.Controls.Add(Tema.Etiket("AKTİF ÜYE", Tema.KucukKalin, Tema.MetinSoluk));
            uyeAkis.Controls.Add(_uyeAdi);
            uyeAkis.Controls.Add(_uyeBakiye);
            _veritabani.Margin = new Padding(0, 4, 0, 0);
            uyeAkis.Controls.Add(_veritabani);
            uyeKarti.Icerik.Controls.Add(uyeAkis);

            sidebar.Controls.Add(menu);
            sidebar.Controls.Add(uyeKarti);
            sidebar.Controls.Add(logo);
            return sidebar;
        }

        private Control AnaAlan()
        {
            var alan = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Tema.Arkaplan,
                Padding = new Padding(24, 20, 24, 20)
            };
            alan.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
            alan.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            alan.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Tema.Arkaplan, Margin = Padding.Empty };
            for (int i = 0; i < 3; i++) kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            _cuzdan.Margin = new Padding(0, 0, 0, 14);
            kartlar.Controls.Add(_toplamArac, 0, 0);
            kartlar.Controls.Add(_aktifSurus, 1, 0);
            kartlar.Controls.Add(_cuzdan, 2, 0);

            var baslik = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, BackColor = Tema.Arkaplan, WrapContents = false, Margin = Padding.Empty };
            baslik.Controls.Add(_sayfaBasligi);
            baslik.Controls.Add(_sayfaAciklamasi);

            alan.Controls.Add(kartlar, 0, 0);
            alan.Controls.Add(baslik, 0, 1);
            alan.Controls.Add(_sayfaAlani, 0, 2);
            return alan;
        }

        private void TarifeDegisti(object? sender, EventArgs e)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(() => _s.VeriDegistiBildir());
            else _s.VeriDegistiBildir();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Tarife.Degisti -= TarifeDegisti;
            // Sunucu yalnızca uygulama açıkken çalışır.
            try { _telefon.DurdurAsync().Wait(TimeSpan.FromSeconds(3)); }
            catch (AggregateException ex) { System.Diagnostics.Debug.WriteLine(ex); }
            base.OnFormClosed(e);
        }

        /// <summary>Filo Yönetimi şifre korumalıdır (admin123); diğer sayfalar doğrudan açılır.</summary>
        private void GosterYetkili(UserControl sayfa)
        {
            if (sayfa == _filo && !_admin.GirisYapildi)
            {
                using var giris = new AdminGirisForm(_admin);
                if (giris.ShowDialog(this) != DialogResult.OK) return;
            }
            Goster(sayfa);
        }

        private void Goster(UserControl sayfa)
        {
            _aktifSayfa = sayfa;
            foreach (var (buton, s) in _menu)
            {
                buton.Aktif = s == sayfa;
                s.Visible = s == sayfa;
            }
            if (sayfa is ISayfa isayfa)
            {
                _sayfaBasligi.Text = isayfa.Baslik;
                _sayfaAciklamasi.Text = isayfa.Aciklama;
            }
            TumunuYenile();
        }

        private void TumunuYenile()
        {
            IstatistikleriYenile();
            UyeBilgisiYaz();
            (_aktifSayfa as ISayfa)?.Yenile();
        }

        private void IstatistikleriYenile()
        {
            try
            {
                OzetIstatistik ozet = _s.Rapor.Ozet();
                _toplamArac.Guncelle(ozet.ToplamArac.ToString(), $"{ozet.MusaitArac} müsait • {ozet.KritikBatarya} kritik batarya");
                _aktifSurus.Guncelle(ozet.AktifSurus.ToString(), ozet.AktifSurus == 0 ? "şu an yolda araç yok" : "araç şu an yolda");

                var k = _s.Oturum.AktifKullanici;
                _cuzdan.Guncelle(k?.Bakiye.ToString() ?? "—", k?.AdSoyad ?? "üye seçilmedi");
            }
            catch (DbException ex)
            {
                _toplamArac.Guncelle("!", "veritabanına ulaşılamadı");
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void UyeBilgisiYaz()
        {
            var k = _s.Oturum.AktifKullanici;
            _uyeAdi.Text = k?.AdSoyad ?? "Seçilmedi";
            _uyeBakiye.Text = k?.Bakiye.ToString() ?? "";
            _cuzdan.Guncelle(k?.Bakiye.ToString() ?? "—", k?.AdSoyad ?? "üye seçilmedi");
        }
    }
}
