using System.Data.Common;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Sayfalar
{
    /// <summary>Aktif üye seçimi, cüzdan yükleme, yeni üye kaydı ve ödeme geçmişi.</summary>
    internal sealed class UyeBakiyeSayfasi : UserControl, ISayfa
    {
        private readonly UygulamaServisleri _s;
        private readonly ComboBox _uyeSecimi = new() { Width = 330 };
        private readonly Label _adSoyad = Tema.Etiket("", Tema.AltBaslik);
        private readonly Label _iletisim = Tema.Etiket("", Tema.Normal, Tema.MetinSoluk);
        private readonly Label _bakiye = Tema.Etiket("", Tema.Buyuk, Tema.Camgobegi);
        private readonly Label _yuzDurumu = Tema.Etiket("", Tema.Kucuk, Tema.MetinSoluk);
        private readonly NumericUpDown _tutar = new()
        {
            Width = 120,
            Minimum = 1,
            Maximum = OdemeServisi.TekSeferlikUstLimit.Tutar,
            DecimalPlaces = 2,
            Value = 100
        };
        private readonly TextBox _ad = new() { Width = 330 };
        private readonly TextBox _soyad = new() { Width = 330 };
        private readonly TextBox _email = new() { Width = 330 };
        private readonly TextBox _telefon = new() { Width = 330, PlaceholderText = "05XXXXXXXXX (isteğe bağlı)" };
        private readonly DataGridView _odemeler = new() { Dock = DockStyle.Fill };
        private bool _yukleniyor;

        public UyeBakiyeSayfasi(UygulamaServisleri servisler)
        {
            _s = servisler;
            BackColor = Tema.Arkaplan;
            Dock = DockStyle.Fill;

            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Tema.Arkaplan };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 410));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            duzen.Controls.Add(UyeKarti(), 0, 0);
            duzen.Controls.Add(KayitKarti(), 1, 0);

            var gecmis = new KartPanel("ÖDEME GEÇMİŞİ") { Dock = DockStyle.Fill, Margin = Padding.Empty };
            Tema.GridStil(_odemeler);
            _odemeler.DataBindingComplete += (_, _) => Tema.SutunlariBicimlendir(_odemeler);
            gecmis.Icerik.Controls.Add(_odemeler);
            duzen.Controls.Add(gecmis, 0, 1);
            duzen.SetColumnSpan(gecmis, 2);

            Controls.Add(duzen);
        }

        public string Baslik => "Üye & Bakiye";
        public string Aciklama => "Aktif üyeyi seçin, cüzdan yükleyin veya yeni üye kaydedin.";

        private Control UyeKarti()
        {
            var kart = new KartPanel("AKTİF ÜYE") { Dock = DockStyle.Fill, CerceveRengi = Tema.Mor };
            var akis = Akis();

            Tema.GirdiStil(_uyeSecimi);
            _uyeSecimi.SelectedIndexChanged += (_, _) =>
            {
                if (_yukleniyor || _uyeSecimi.SelectedItem is not SecimOgesi { Deger: Kullanici k }) return;
                _s.Oturum.Sec(k);
                _s.VeriDegistiBildir();
            };
            akis.Controls.Add(_uyeSecimi);
            akis.Controls.Add(Bosluk(8));
            akis.Controls.Add(_adSoyad);
            akis.Controls.Add(_iletisim);
            akis.Controls.Add(Bosluk(8));
            akis.Controls.Add(Tema.Etiket("CÜZDAN BAKİYESİ", Tema.KucukKalin, Tema.MetinSoluk));
            akis.Controls.Add(_bakiye);
            akis.Controls.Add(Bosluk(6));

            var hizli = new FlowLayoutPanel { AutoSize = true, BackColor = Tema.Kart, WrapContents = false, Margin = Padding.Empty };
            foreach (int miktar in new[] { 50, 100, 250 })
            {
                var b = Tema.IkincilButon($"+{miktar} TL", 90, 34);
                b.Margin = new Padding(0, 0, 8, 0);
                b.Click += (_, _) => Yukle(new Para(miktar));
                hizli.Controls.Add(b);
            }
            akis.Controls.Add(hizli);

            var ozel = new FlowLayoutPanel { AutoSize = true, BackColor = Tema.Kart, WrapContents = false, Margin = new Padding(0, 10, 0, 0) };
            Tema.GirdiStil(_tutar);
            _tutar.Margin = new Padding(0, 4, 8, 0);
            var yukle = Tema.AnaButon("Bakiye Yükle", 150, 36);
            yukle.Click += (_, _) => Yukle(new Para(_tutar.Value));
            ozel.Controls.Add(_tutar);
            ozel.Controls.Add(yukle);
            akis.Controls.Add(ozel);

            var yuzSatiri = new FlowLayoutPanel { AutoSize = true, BackColor = Tema.Kart, WrapContents = false, Margin = new Padding(0, 12, 0, 0) };
            var yuzKaydet = Tema.IkincilButon("Yüzümü Kaydet", 150, 36);
            yuzKaydet.Margin = new Padding(0, 0, 10, 0);
            yuzKaydet.Click += (_, _) => YuzKaydet();
            _yuzDurumu.Margin = new Padding(0, 9, 0, 0);
            yuzSatiri.Controls.Add(yuzKaydet);
            yuzSatiri.Controls.Add(_yuzDurumu);
            akis.Controls.Add(yuzSatiri);

            kart.Icerik.Controls.Add(akis);
            return kart;
        }

        private Control KayitKarti()
        {
            var kart = new KartPanel("YENİ ÜYE KAYDI") { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 14) };
            var akis = Akis();
            Alan(akis, "AD", _ad);
            Alan(akis, "SOYAD", _soyad);
            Alan(akis, "E-POSTA", _email);
            Alan(akis, "TELEFON", _telefon);
            var kaydet = Tema.AnaButon("Üye Kaydet", 160, 40);
            kaydet.Margin = new Padding(0, 6, 0, 0);
            kaydet.Click += (_, _) => Kaydet();
            akis.Controls.Add(kaydet);
            kart.Icerik.Controls.Add(akis);
            return kart;
        }

        private static FlowLayoutPanel Akis() => new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Tema.Kart
        };

        private static Control Bosluk(int yukseklik) => new Panel { Height = yukseklik, Width = 10, BackColor = Tema.Kart, Margin = Padding.Empty };

        private static void Alan(FlowLayoutPanel akis, string etiket, TextBox kutu)
        {
            akis.Controls.Add(Tema.Etiket(etiket, Tema.KucukKalin, Tema.MetinSoluk));
            Tema.GirdiStil(kutu);
            kutu.Margin = new Padding(0, 2, 0, 10);
            akis.Controls.Add(kutu);
        }

        public void Yenile()
        {
            _yukleniyor = true;
            try
            {
                Kullanici? aktif = _s.Oturum.AktifKullanici;
                _uyeSecimi.Items.Clear();
                foreach (Kullanici k in _s.Odeme.Uyeler())
                {
                    int i = _uyeSecimi.Items.Add(new SecimOgesi($"{k.AdSoyad}  •  {k.Email}", k));
                    if (aktif is not null && k.Id == aktif.Id) _uyeSecimi.SelectedIndex = i;
                }

                if (aktif is null)
                {
                    _adSoyad.Text = "Üye seçilmedi";
                    _iletisim.Text = _bakiye.Text = _yuzDurumu.Text = "";
                    _odemeler.DataSource = null;
                    return;
                }

                (_yuzDurumu.Text, _yuzDurumu.ForeColor) = _s.Yuz.KayitDurumu(aktif.Id) switch
                {
                    YuzKayitDurumu.Gecerli => ("✓ Yüz kayıtlı", Tema.Camgobegi),
                    YuzKayitDurumu.Uyumsuz => ("Eski kayıt — yeniden kaydedin", Tema.Kirmizi),
                    _ => ("Yüz kaydı yok", Tema.MetinSoluk)
                };

                _adSoyad.Text = aktif.AdSoyad;
                _iletisim.Text = $"{aktif.Email}  •  {aktif.Telefon ?? "telefon yok"}  •  üye: {aktif.KayitTarihi:dd.MM.yyyy}";
                _bakiye.Text = aktif.Bakiye.ToString();
                _bakiye.ForeColor = aktif.Bakiye.Tutar < 20 ? Tema.Kirmizi : Tema.Camgobegi;
                _odemeler.DataSource = _s.Odeme.OdemeGecmisi(aktif.Id);
            }
            catch (DbException ex)
            {
                Tema.Hata(FindForm(), "Üye bilgileri yüklenemedi:\n" + ex.Message);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void Yukle(Para miktar)
        {
            var sahip = FindForm();
            Kullanici? k = _s.Oturum.AktifKullanici;
            if (k is null)
            {
                Tema.Uyari(sahip, "Önce bir üye seçin.");
                return;
            }
            try
            {
                _s.Odeme.BakiyeYukle(k, miktar);
                _s.Oturum.Yenile();
                _s.VeriDegistiBildir();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                Tema.Uyari(sahip, ex);
            }
            catch (DbException ex)
            {
                Tema.Hata(sahip, "Bakiye yüklenemedi:\n" + ex.Message);
            }
        }

        private void YuzKaydet()
        {
            var sahip = FindForm();
            Kullanici? k = _s.Oturum.AktifKullanici;
            if (k is null)
            {
                Tema.Uyari(sahip, "Önce bir üye seçin.");
                return;
            }
            using (var form = new FaceIdForm(FaceIdModu.Kayit, k, _s.Yuz))
            {
                if (form.ShowDialog(sahip) == DialogResult.OK)
                    Tema.Bilgi(sahip, $"{k.AdSoyad} için yüz kaydı tamamlandı.\nKiralamada yüzünüz bu kayıtla karşılaştırılacak.");
            }
            Yenile();
        }

        private void Kaydet()
        {
            var sahip = FindForm();
            try
            {
                Kullanici yeni = _s.Odeme.UyeKaydet(_ad.Text, _soyad.Text, _email.Text, _telefon.Text);
                foreach (var t in new[] { _ad, _soyad, _email, _telefon }) t.Clear();
                _s.Oturum.Sec(yeni);
                Tema.Bilgi(sahip, $"{yeni.AdSoyad} kaydedildi ve aktif üye olarak seçildi.");
                _s.VeriDegistiBildir();
            }
            catch (ArgumentException ex)
            {
                Tema.Uyari(sahip, ex);
            }
            catch (DbException ex)
            {
                Tema.Hata(sahip, "Üye kaydedilemedi:\n" + ex.Message);
            }
        }
    }
}
