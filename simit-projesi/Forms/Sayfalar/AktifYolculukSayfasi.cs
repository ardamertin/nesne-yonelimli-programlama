using System.Data.Common;
using System.Media;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Sayfalar
{
    /// <summary>
    /// Aktif sürüş modu: haritada hareket eden canlı rota (polyline), anlık hız (15-25 km/s simülasyonu),
    /// geçen süre, anlık tutar, batarya azalması ve yasaklı bölge (geofence) sesli/görsel uyarısı.
    /// </summary>
    internal sealed class AktifYolculukSayfasi : UserControl, ISayfa
    {
        private readonly UygulamaServisleri _s;
        private readonly System.Windows.Forms.Timer _sayac = new() { Interval = 1000 };

        private readonly Panel _bosDurum = new() { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan };
        private readonly Panel _aktifDurum = new() { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan };
        // Yasaklı bölge bandı için ayrılmış sabit alan: hiç gizlenmez, yalnızca stili değişir.
        private readonly Panel _geofenceBandi = new() { Dock = DockStyle.Top, Height = 52, BackColor = Tema.Kart };
        private readonly Label _geofenceMetni = new()
        {
            Dock = DockStyle.Fill,
            Font = Tema.AltBaslik,
            ForeColor = Tema.Camgobegi,
            BackColor = Tema.Kart,
            Text = "✓  Serbest bölge — sürüş bu konumda bitirilebilir.",
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(18, 0, 0, 0)
        };

        private readonly HaritaGorunumu _harita = new() { Dock = DockStyle.Fill };
        private readonly Label _arac = Tema.Etiket("", Tema.AltBaslik);
        private readonly Label _aracAlt = Tema.Etiket("", Tema.Kucuk, Tema.MetinSoluk);
        private readonly Label _haritaHatasi = new()
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Tema.AltBaslik,
            ForeColor = Tema.Kirmizi,
            BackColor = Tema.Kart,
            Visible = false
        };

        private readonly Label _saat = Tema.Etiket("00:00:00", Tema.Buyuk, Tema.Camgobegi);
        private readonly Label _hiz = Deger(Tema.Camgobegi);
        private readonly Label _mesafe = Deger();
        private readonly Label _anlikUcret = Deger(Tema.Camgobegi);
        private readonly Label _tarife = Deger();
        private readonly Label _bataryaEtiketi = Deger();
        private readonly BataryaCubugu _batarya = new() { Width = 300, Height = 10, Margin = new Padding(0, 0, 0, 10) };
        private readonly Label _bolgeDurumu = Deger();
        private readonly Label _bugunToplam = Deger();
        private readonly Label _cuzdan = Deger();
        private readonly Label _uyari = Tema.Etiket("", Tema.KucukKalin, Tema.Kirmizi);
        private readonly ComboBox _bitisIstasyonu = new() { Width = 300 };

        private Yolculuk? _yolculuk;
        private Sure _oncekiSure = new(0);
        private SurusKonumu? _konum;
        private YasakliBolge? _bolge;
        private int? _haritadakiYolculukId;
        private List<Istasyon> _istasyonlar = new();
        private double _sonOneriMesafesi;
        private bool _kullaniciSecti;

        public AktifYolculukSayfasi(UygulamaServisleri servisler)
        {
            _s = servisler;
            BackColor = Tema.Arkaplan;
            Dock = DockStyle.Fill;

            BosDurumOlustur();
            AktifDurumOlustur();
            Controls.Add(_aktifDurum);
            Controls.Add(_bosDurum);

            _sayac.Tick += (_, _) => Guncelle();
            _harita.KonumAlindi += (_, k) => KonumGuncelle(k);
            _harita.HaritaHatasi += (_, m) =>
            {
                _haritaHatasi.Text = "⚠  " + m + "\n\nSüre ve ücret sağdaki panelde canlı izlenebilir.";
                _haritaHatasi.Visible = true;
                _haritaHatasi.BringToFront();
            };
        }

        public string Baslik => "Aktif Yolculuk";
        public string Aciklama => "Canlı sürüş: rota, hız, süre, anlık tutar ve yasaklı bölge uyarıları.";

        public event EventHandler? KiralamayaGit;

        private static Label Deger(Color? renk = null) => Tema.Etiket("—", Tema.AltBaslik, renk ?? Tema.Metin);

        // ===================== KURULUM =====================

        private void BosDurumOlustur()
        {
            var kart = new KartPanel { Size = new Size(540, 250), Anchor = AnchorStyles.None };
            var akis = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, BackColor = Tema.Kart, Padding = new Padding(10) };
            akis.Controls.Add(Tema.Etiket("➤", Tema.Baslik, Tema.Mor));
            akis.Controls.Add(Tema.Etiket("Şu an aktif bir yolculuğunuz yok", Tema.AltBaslik));
            akis.Controls.Add(Tema.Etiket("Haritadan müsait bir aracı seçip QR + Face ID ile kilidini açın.", Tema.Normal, Tema.MetinSoluk));
            var git = Tema.AnaButon("Araç Kirala", 180, 42);
            git.Margin = new Padding(0, 18, 0, 0);
            git.Click += (_, _) => KiralamayaGit?.Invoke(this, EventArgs.Empty);
            akis.Controls.Add(git);
            kart.Icerik.Controls.Add(akis);

            _bosDurum.Controls.Add(kart);
            _bosDurum.Resize += (_, _) =>
                kart.Location = new Point(Math.Max(0, (_bosDurum.Width - kart.Width) / 2), Math.Max(0, (_bosDurum.Height - kart.Height) / 3));
        }

        private void AktifDurumOlustur()
        {
            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Tema.Arkaplan };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));

            // Sol: canlı harita
            var haritaKarti = new KartPanel { Dock = DockStyle.Fill, CerceveRengi = Tema.Mor, Padding = new Padding(14) };
            var ust = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Tema.Kart };
            _arac.Location = new Point(4, 2);
            _aracAlt.Location = new Point(6, 30);
            ust.Controls.Add(_arac);
            ust.Controls.Add(_aracAlt);
            var haritaAlani = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart };
            haritaAlani.Controls.Add(_harita);
            haritaAlani.Controls.Add(_haritaHatasi);
            haritaKarti.Icerik.Controls.Add(haritaAlani);
            haritaKarti.Icerik.Controls.Add(ust);

            // Sağ: özet + bırakma
            var ozet = new KartPanel("SÜRÜŞ PANELİ") { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 14) };
            ozet.BaslikEtiketi!.ForeColor = Tema.Camgobegi;
            var sag = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Tema.Kart
            };
            sag.Controls.Add(Tema.Etiket("GEÇEN SÜRE", Tema.KucukKalin, Tema.MetinSoluk));
            _saat.Margin = new Padding(0, 0, 0, 8);
            sag.Controls.Add(_saat);
            Satir(sag, "Anlık hız", _hiz);
            Satir(sag, "Kat edilen mesafe", _mesafe);
            Satir(sag, "Anlık tutar", _anlikUcret);
            Satir(sag, "Tarife", _tarife);
            sag.Controls.Add(Tema.Etiket("BATARYA", Tema.KucukKalin, Tema.MetinSoluk));
            _bataryaEtiketi.Margin = Padding.Empty;
            sag.Controls.Add(_bataryaEtiketi);
            sag.Controls.Add(_batarya);
            Satir(sag, "Bölge durumu", _bolgeDurumu);
            Satir(sag, "Bugünkü toplam süre", _bugunToplam);
            Satir(sag, "Cüzdan", _cuzdan);
            _uyari.MaximumSize = new Size(300, 0);
            sag.Controls.Add(_uyari);
            sag.Controls.Add(Tema.Etiket("BIRAKMA İSTASYONU (en yakın önerilir)", Tema.KucukKalin, Tema.MetinSoluk));
            Tema.GirdiStil(_bitisIstasyonu);
            _bitisIstasyonu.SelectionChangeCommitted += (_, _) => _kullaniciSecti = true;
            sag.Controls.Add(_bitisIstasyonu);
            var birak = Tema.AnaButon("■  Sürüşü Bitir & Kilitle", 300, 46);
            birak.Margin = new Padding(0, 12, 0, 0);
            birak.Click += (_, _) => Birak();
            sag.Controls.Add(birak);
            ozet.Icerik.Controls.Add(sag);

            duzen.Controls.Add(haritaKarti, 0, 0);
            duzen.Controls.Add(ozet, 1, 0);

            _geofenceBandi.Controls.Add(_geofenceMetni);
            _aktifDurum.Controls.Add(duzen);
            _aktifDurum.Controls.Add(_geofenceBandi);
        }

        private static void Satir(FlowLayoutPanel akis, string baslik, Label deger)
        {
            akis.Controls.Add(Tema.Etiket(baslik.ToUpperInvariant(), Tema.KucukKalin, Tema.MetinSoluk));
            deger.Margin = new Padding(0, 0, 0, 8);
            akis.Controls.Add(deger);
        }

        // ===================== VERİ =====================

        public void Yenile()
        {
            try
            {
                Kullanici? k = _s.Oturum.AktifKullanici;
                _yolculuk = k is null ? null : _s.Kiralama.AktifYolculukGetir(k);

                if (_yolculuk is null || k is null)
                {
                    _sayac.Stop();
                    _bosDurum.Visible = true;
                    _aktifDurum.Visible = false;
                    if (_haritadakiYolculukId is not null) _harita.SurusBitir();
                    _haritadakiYolculukId = null;
                    BolgeDegisti(null, sesli: false);
                    return;
                }

                _bosDurum.Visible = false;
                _aktifDurum.Visible = true;

                Tasit t = _yolculuk.Tasit;
                _arac.Text = $"{t.Kod}  •  {Tema.TurAdi(t.Tip)}  •  canlı sürüş";
                _aracAlt.Text = $"◉ {_yolculuk.BaslangicIstasyonu.Ad}  •  başlangıç {_yolculuk.BaslangicZamani:HH:mm}  •  kırmızı alanlar park edilmez";
                _cuzdan.Text = k.Bakiye.ToString();
                _batarya.Visible = t.BataryaVarMi;
                _oncekiSure = new Sure(_s.Db.BugunkuToplamDakika(k.Id));
                _istasyonlar = _s.Db.IstasyonlariGetir();

                if (_haritadakiYolculukId != _yolculuk.Id)
                {
                    _haritadakiYolculukId = _yolculuk.Id;
                    _konum = null;
                    _sonOneriMesafesi = 0;
                    _kullaniciSecti = false;
                    BolgeDegisti(null, sesli: false);
                    _harita.SurusBaslat(_yolculuk, _istasyonlar);
                }

                IstasyonlariDoldur();
                Guncelle();
                _sayac.Start();
            }
            catch (DbException ex)
            {
                _sayac.Stop();
                Tema.Hata(FindForm(), "Aktif yolculuk yüklenemedi:\n" + ex.Message);
            }
        }

        private void IstasyonlariDoldur(Istasyon? oneri = null)
        {
            int? secili = (_bitisIstasyonu.SelectedItem as SecimOgesi)?.Deger is Istasyon si ? si.Id : null;
            int hedef = oneri?.Id ?? secili ?? _yolculuk?.BaslangicIstasyonu.Id ?? 0;
            _bitisIstasyonu.BeginUpdate();
            _bitisIstasyonu.Items.Clear();
            foreach (var i in _istasyonlar)
            {
                string mesafe = _konum is null ? ""
                    : $"  •  {GeofenceServisi.MesafeMetre(_konum.Enlem, _konum.Boylam, (double)i.Enlem, (double)i.Boylam) / 1000:0.0} km";
                int idx = _bitisIstasyonu.Items.Add(new SecimOgesi(i.Ad + mesafe, i));
                if (i.Id == hedef) _bitisIstasyonu.SelectedIndex = idx;
            }
            if (_bitisIstasyonu.SelectedIndex < 0 && _bitisIstasyonu.Items.Count > 0) _bitisIstasyonu.SelectedIndex = 0;
            _bitisIstasyonu.EndUpdate();
        }

        /// <summary>Her saniye: süre, anlık tutar (tarife dahil), batarya azalması; HUD'a gönderilir.</summary>
        private void Guncelle()
        {
            if (_yolculuk is null) return;
            Tasit t = _yolculuk.Tasit;
            Kullanici k = _yolculuk.Kullanici;

            TimeSpan zaman = _yolculuk.GecenZaman();
            if (zaman < TimeSpan.Zero) zaman = TimeSpan.Zero;
            string saat = $"{(int)zaman.TotalHours:00}:{zaman.Minutes:00}:{zaman.Seconds:00}";
            _saat.Text = saat;

            Sure gecen = _yolculuk.GecenSure();
            Para ucret = t.DakikaUcretiHesapla(gecen);
            Sure toplam = _oncekiSure + gecen;                      // Sure + operatörü
            _anlikUcret.Text = ucret.ToString();
            _bugunToplam.Text = toplam.ToString();
            _tarife.Text = $"{Tarife.Ad(Tarife.Mod)} • {Tarife.Carpan:0.0}x";
            _tarife.ForeColor = Tarife.Carpan > 1 ? Tema.Mor : Tarife.Carpan < 1 ? Tema.Camgobegi : Tema.Metin;

            double tahmini = 100;
            var uyarilar = new List<string>();
            if (t.BataryaVarMi)
            {
                tahmini = Math.Max(0, t.BataryaYuzdesi - t.BataryaTuketimi(gecen));
                _batarya.Deger = tahmini;
                _bataryaEtiketi.Text = $"%{tahmini:0}  (başlangıç %{t.BataryaYuzdesi:0})";
                _bataryaEtiketi.ForeColor = tahmini < Tasit.MinimumKiralamaBataryasi ? Tema.Kirmizi : Tema.Metin;
                if (tahmini < Tasit.MinimumKiralamaBataryasi)
                    uyarilar.Add("⚠ Batarya kritik seviyede, en yakın istasyona bırakın.");
            }
            else
            {
                _bataryaEtiketi.Text = "Pedal gücü • tüketim yok";
                _bataryaEtiketi.ForeColor = Tema.MetinSoluk;
            }

            if (gecen > KiralamaServisi.UzunSurusEsigi)                     // Sure > operatörü
                uyarilar.Add($"⚠ {KiralamaServisi.UzunSurusEsigi} sınırını aştınız.");
            if (ucret.Tutar > k.Bakiye.Tutar)
                uyarilar.Add("⚠ Ücret bakiyeyi aşıyor; fark kredi kartından çekilecek.");
            _uyari.Text = string.Join(Environment.NewLine, uyarilar);

            _harita.HudGonder(saat, ucret.ToString(), t.BataryaVarMi, tahmini, _bolge?.Ad);
        }

        /// <summary>Harita simülasyonundan gelen konum: hız/mesafe ve geofence kontrolü (C# tek doğruluk kaynağı).</summary>
        private void KonumGuncelle(SurusKonumu konum)
        {
            if (_yolculuk is null) return;
            bool ilk = _konum is null;
            _konum = konum;
            _hiz.Text = $"{konum.HizKmh:0} km/s";
            _mesafe.Text = konum.MesafeMetre >= 1000 ? $"{konum.MesafeMetre / 1000:0.00} km" : $"{konum.MesafeMetre:0} m";

            YasakliBolge? bolge = GeofenceServisi.Bul(konum.Enlem, konum.Boylam);
            if (bolge != _bolge) BolgeDegisti(bolge, sesli: true);

            // Her ~100 m'de istasyon mesafeleri tazelenir; kullanıcı elle seçmediyse en yakın istasyon önerilir.
            if (ilk || konum.MesafeMetre - _sonOneriMesafesi >= 100)
            {
                _sonOneriMesafesi = konum.MesafeMetre;
                IstasyonlariDoldur(_kullaniciSecti ? null : GeofenceServisi.EnYakinIstasyon(_istasyonlar, konum.Enlem, konum.Boylam));
            }
        }

        private void BolgeDegisti(YasakliBolge? bolge, bool sesli)
        {
            _bolge = bolge;
            // Bant her zaman görünür (sabit yükseklik); yalnızca rengi ve metni değişir,
            // böylece bölgeye girip çıkarken "Sürüşü Bitir" butonu yerinden kaymaz.
            if (bolge is null)
            {
                BantStili(yasakli: false, "✓  Serbest bölge — sürüş bu konumda bitirilebilir.");
                _bolgeDurumu.Text = "✓ Serbest bölge";
                _bolgeDurumu.ForeColor = Tema.Camgobegi;
                return;
            }
            BantStili(yasakli: true, $"⛔  YASAKLI BÖLGE: {bolge.Ad} — {bolge.Aciklama}. Burada park edilemez, sürüş bitirilemez!");
            _bolgeDurumu.Text = "⛔ " + bolge.Ad;
            _bolgeDurumu.ForeColor = Tema.Kirmizi;
            if (sesli) AlarmCal();
            if (_yolculuk is not null) Guncelle();
        }

        private void BantStili(bool yasakli, string metin)
        {
            Color zemin = yasakli ? Tema.Kirmizi : Tema.Kart;
            _geofenceBandi.BackColor = zemin;
            _geofenceMetni.BackColor = zemin;
            _geofenceMetni.ForeColor = yasakli ? Color.White : Tema.Camgobegi;
            _geofenceMetni.Text = metin;
        }

        /// <summary>Sesli geofence uyarısı (sistem uyarı sesi + iki tonlu bip).</summary>
        private static void AlarmCal()
        {
            SystemSounds.Hand.Play();
            Task.Run(() =>
            {
                try
                {
                    Console.Beep(1400, 160);
                    Console.Beep(900, 220);
                    Console.Beep(1400, 160);
                }
                catch (Exception ex) when (ex is PlatformNotSupportedException or InvalidOperationException or IOException)
                {
                    // Hoparlör sürücüsü yoksa yalnızca sistem sesi çalar.
                }
            });
        }

        private void Birak()
        {
            var sahip = FindForm();
            Kullanici? k = _s.Oturum.AktifKullanici;
            if (_yolculuk is null || k is null) return;
            if (_bitisIstasyonu.SelectedItem is not SecimOgesi { Deger: Istasyon bitis })
            {
                Tema.Uyari(sahip, "Bırakma istasyonu seçin.");
                return;
            }

            // Geofence: yasaklı bölgede bitirme girişimi → sesli + görsel kırmızı uyarı.
            if (_konum is not null && GeofenceServisi.Bul(_konum.Enlem, _konum.Boylam) is { } bolge)
            {
                AlarmCal();
                _harita.UyariGoster($"⛔ {bolge.Ad}: burada sürüş bitirilemez!");
                BolgeDegisti(bolge, sesli: false);
                Tema.Uyari(sahip, new GeofenceIhlaliException(bolge));
                return;
            }

            if (!Tema.Onay(sahip, $"{_yolculuk.Tasit.Kod} aracını '{bitis.Ad}' istasyonuna bırakıp sürüşü bitirmek istiyor musunuz?"))
                return;

            try
            {
                _sayac.Stop();
                BirakmaSonucu sonuc = _s.Kiralama.YolculukBitir(k, bitis, _konum);
                string mesafe = _konum is null ? "" : $"Mesafe: {_konum.MesafeMetre / 1000:0.00} km\n";
                _yolculuk = null;
                _harita.SurusBitir();
                _haritadakiYolculukId = null;
                BolgeDegisti(null, sesli: false);
                _s.Oturum.Yenile();

                Tema.Bilgi(sahip,
                    $"✓ {sonuc.AracKodu} kilitlendi.\n\n" +
                    $"Süre: {sonuc.Sure}\n" + mesafe +
                    $"Ücret: {sonuc.Ucret}  ({Tarife.Ad(Tarife.Mod)} {Tarife.Carpan:0.0}x)\n" +
                    $"Ödeme: {(sonuc.OdemeYontemi == "Bakiye" ? "Cüzdan bakiyesi" : "Kredi kartı")}\n" +
                    (sonuc.KalanBatarya is double b ? $"Kalan batarya: %{b:0}\n" : "") +
                    $"Yeni bakiye: {_s.Oturum.AktifKullanici?.Bakiye}");
                _s.VeriDegistiBildir();
            }
            catch (GeofenceIhlaliException ex)
            {
                AlarmCal();
                Tema.Uyari(sahip, ex);
                _sayac.Start();
            }
            catch (InvalidOperationException ex)
            {
                Tema.Uyari(sahip, ex);
                Yenile();
            }
            catch (DbException ex)
            {
                Tema.Hata(sahip, "Bırakma kaydedilemedi:\n" + ex.Message);
                Yenile();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _sayac.Dispose();
            base.Dispose(disposing);
        }
    }
}
