using System.Data.Common;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Sayfalar
{
    /// <summary>
    /// Harita odaklı kiralama ekranı: varsayılan olarak canlı İstanbul haritası (WebView2 + Leaflet),
    /// pine tıklayınca sağda araç detay kartı. "Liste Görünümü" ile filtreli DataGridView'e geçilir.
    /// </summary>
    internal sealed class IstasyonlarKiralamaSayfasi : UserControl, ISayfa
    {
        private static readonly Sure OrnekSure = new(10);
        private const int KartBoslugu = 16;

        private readonly UygulamaServisleri _s;

        // Görünüm geçişi
        private readonly Button _haritaButonu = GorunumButonu("🗺  Harita Görünümü");
        private readonly Button _listeButonu = GorunumButonu("☰  Liste Görünümü");
        private readonly Label _sonucSayisi = Tema.Etiket("", Tema.Kucuk, Tema.MetinSoluk);
        private readonly Panel _haritaAlani = new() { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan };
        private readonly Panel _listeAlani = new() { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan, Visible = false };

        // Harita
        private readonly HaritaGorunumu _harita = new() { Dock = DockStyle.Fill };
        private readonly AracDetayKarti _detayKarti = new();
        private readonly Label _haritaHatasi = new()
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Tema.AltBaslik,
            ForeColor = Tema.Kirmizi,
            BackColor = Tema.Arkaplan,
            Visible = false
        };

        // Liste
        private readonly ComboBox _turSecimi = new() { Width = 170 };
        private readonly ComboBox _istasyonSecimi = new() { Width = 210 };
        private readonly CheckBox _sadeceMusait = new()
        {
            Text = "Sadece müsait",
            AutoSize = true,
            ForeColor = Tema.Metin,
            Font = Tema.Normal,
            Margin = new Padding(12, 8, 12, 0)
        };
        private readonly DataGridView _tablo = new() { Dock = DockStyle.Fill };

        private Dictionary<string, Tasit> _tasitlar = new(StringComparer.Ordinal);
        private Dictionary<int, string> _istasyonAdlari = new();
        private bool _yukleniyor;

        public IstasyonlarKiralamaSayfasi(UygulamaServisleri servisler)
        {
            _s = servisler;
            BackColor = Tema.Arkaplan;
            Dock = DockStyle.Fill;

            HaritaAlaniniKur();
            ListeAlaniniKur();

            var icerik = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan };
            icerik.Controls.Add(_haritaAlani);
            icerik.Controls.Add(_listeAlani);

            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Tema.Arkaplan };
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            duzen.Controls.Add(UstCubuk(), 0, 0);
            duzen.Controls.Add(icerik, 0, 1);
            Controls.Add(duzen);

            GorunumSec(harita: true);
        }

        public string Baslik => "İstasyonlar & Kiralama";
        public string Aciklama => "Haritada bir araca dokunun; QR + Face ID çift doğrulamayla kilidi açın. Kırmızı alanlar park edilmez bölgelerdir.";

        public event EventHandler? KiralamaBasladi;

        // ===================== KURULUM =====================

        private Control UstCubuk()
        {
            var cubuk = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan };

            var sol = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false, BackColor = Tema.Arkaplan };
            _haritaButonu.Margin = new Padding(0, 6, 0, 0);
            _listeButonu.Margin = new Padding(6, 6, 0, 0);
            _haritaButonu.Click += (_, _) => GorunumSec(harita: true);
            _listeButonu.Click += (_, _) => GorunumSec(harita: false);
            sol.Controls.Add(_haritaButonu);
            sol.Controls.Add(_listeButonu);

            var sag = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Tema.Arkaplan
            };
            _sonucSayisi.Margin = new Padding(0, 16, 14, 0);
            var yenile = Tema.IkincilButon("⟳  Yenile", 110, 36);
            yenile.Margin = new Padding(0, 6, 0, 0);
            yenile.Click += (_, _) => Yenile();
            sag.Controls.Add(_sonucSayisi);
            sag.Controls.Add(yenile);

            cubuk.Controls.Add(sol);
            cubuk.Controls.Add(sag);
            return cubuk;
        }

        private void HaritaAlaniniKur()
        {
            _haritaAlani.Controls.Add(_harita);
            _haritaAlani.Controls.Add(_haritaHatasi);
            _haritaAlani.Controls.Add(_detayKarti);
            _detayKarti.BringToFront();
            _haritaAlani.Resize += (_, _) => KartiKonumla();

            _harita.AracSecildi += (_, kod) => AracDetayiniAc(kod);
            _harita.SecimKaldirildi += (_, _) => _detayKarti.Kapat();
            _harita.HaritaHatasi += (_, mesaj) => HaritaKullanilamiyor(mesaj);
            _detayKarti.Kapatildi += (_, _) => _harita.SecimiTemizle();
            _detayKarti.KiralaTiklandi += (_, t) => Kirala(t);
        }

        private void ListeAlaniniKur()
        {
            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Tema.Arkaplan };
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            duzen.Controls.Add(FiltreCubugu(), 0, 0);
            duzen.Controls.Add(new Label
            {
                Text = "ARAÇ LİSTESİ  •  satıra çift tıklayarak kiralayın",
                Dock = DockStyle.Fill,
                Font = Tema.KucukKalin,
                ForeColor = Tema.Camgobegi,
                BackColor = Tema.Arkaplan,
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 1);

            var tabloKarti = new KartPanel { Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(12) };
            Tema.GridStil(_tablo);
            TabloSutunlari();
            _tablo.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && _tablo.Rows[e.RowIndex].Tag is Tasit t) Kirala(t);
            };
            tabloKarti.Icerik.Controls.Add(_tablo);
            duzen.Controls.Add(tabloKarti, 0, 2);

            _listeAlani.Controls.Add(duzen);
        }

        private Control FiltreCubugu()
        {
            var cubuk = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan, WrapContents = false };

            Tema.GirdiStil(_turSecimi);
            Tema.GirdiStil(_istasyonSecimi);
            _turSecimi.Items.AddRange(new object[]
            {
                new SecimOgesi("Tüm türler", null),
                new SecimOgesi("Bisiklet", "Bisiklet"),
                new SecimOgesi("Scooter", "Scooter"),
                new SecimOgesi("E-Bisiklet", "ElektrikliBisiklet")
            });
            _turSecimi.SelectedIndex = 0;

            _turSecimi.SelectedIndexChanged += (_, _) => { if (!_yukleniyor) TabloyuDoldur(); };
            _istasyonSecimi.SelectedIndexChanged += (_, _) => { if (!_yukleniyor) TabloyuDoldur(); };
            _sadeceMusait.CheckedChanged += (_, _) => { if (!_yukleniyor) TabloyuDoldur(); };

            cubuk.Controls.Add(FiltreEtiketi("Tür"));
            cubuk.Controls.Add(_turSecimi);
            cubuk.Controls.Add(FiltreEtiketi("İstasyon"));
            cubuk.Controls.Add(_istasyonSecimi);
            cubuk.Controls.Add(_sadeceMusait);
            return cubuk;
        }

        private static Label FiltreEtiketi(string metin)
        {
            var l = Tema.Etiket(metin, Tema.KucukKalin, Tema.MetinSoluk);
            l.Margin = new Padding(0, 9, 6, 0);
            return l;
        }

        private void TabloSutunlari()
        {
            _tablo.Columns.Add("Kod", "KOD");
            _tablo.Columns.Add("Tur", "TÜR");
            _tablo.Columns.Add("Istasyon", "İSTASYON");
            _tablo.Columns.Add("Batarya", "BATARYA");
            _tablo.Columns.Add("Durum", "DURUM");
            _tablo.Columns.Add("Dakika", "DAKİKA ÜCRETİ");
            _tablo.Columns.Add("Acilis", "AÇILIŞ");
            _tablo.Columns.Add("Tahmin", $"{OrnekSure} TAHMİNİ");
            _tablo.Columns["Istasyon"]!.FillWeight = 150;
        }

        private static Button GorunumButonu(string metin)
        {
            var b = Tema.IkincilButon(metin, 186, 38);
            b.Font = Tema.KucukKalin;
            return b;
        }

        // ===================== GÖRÜNÜM =====================

        private void GorunumSec(bool harita)
        {
            if (harita && !_harita.Calisiyor) harita = false;
            _haritaAlani.Visible = harita;
            _listeAlani.Visible = !harita;
            if (!harita) _detayKarti.Kapat();

            ButonStili(_haritaButonu, harita);
            ButonStili(_listeButonu, !harita);
        }

        private static void ButonStili(Button b, bool aktif)
        {
            b.BackColor = aktif ? Tema.Mor : Tema.Kart;
            b.ForeColor = aktif ? Color.White : Tema.Camgobegi;
            b.FlatAppearance.BorderColor = aktif ? Tema.MorAcik : Tema.Cizgi;
            b.FlatAppearance.MouseOverBackColor = aktif ? Tema.MorAcik : Tema.KartAcik;
        }

        private void KartiKonumla() =>
            _detayKarti.Location = new Point(
                Math.Max(KartBoslugu, _haritaAlani.ClientSize.Width - _detayKarti.Width - KartBoslugu), KartBoslugu);

        private void HaritaKullanilamiyor(string mesaj)
        {
            _haritaHatasi.Text = "⚠  " + mesaj + "\n\nAraçlar liste görünümünde gösteriliyor.";
            _haritaHatasi.Visible = true;
            _haritaHatasi.BringToFront();
            _haritaButonu.Enabled = false;
            GorunumSec(harita: false);
        }

        private void AracDetayiniAc(string kod)
        {
            if (!_tasitlar.TryGetValue(kod, out Tasit? t)) return;
            KartiKonumla();
            _detayKarti.Goster(t, IstasyonAdi(t), OrnekSure);
        }

        // ===================== VERİ =====================

        public void Yenile()
        {
            _yukleniyor = true;
            try
            {
                List<Istasyon> istasyonlar = _s.Db.IstasyonlariGetir();
                _istasyonAdlari = istasyonlar.ToDictionary(i => i.Id, i => i.Ad);
                List<Tasit> tumu = _s.Kiralama.TasitlariFiltrele(null, null, false);
                _tasitlar = tumu.ToDictionary(t => t.Kod, StringComparer.Ordinal);

                IstasyonlariDoldur(istasyonlar);
                _harita.VeriGonder(istasyonlar, tumu);
                DetayKartiniTazele();
                TabloyuDoldur();
            }
            catch (DbException ex)
            {
                Tema.Hata(FindForm(), "Araçlar yüklenemedi:\n" + ex.Message);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void DetayKartiniTazele()
        {
            if (_detayKarti.Tasit is not { } eski) return;
            if (_tasitlar.TryGetValue(eski.Kod, out Tasit? guncel) && guncel.IstasyonId is not null)
                _detayKarti.Goster(guncel, IstasyonAdi(guncel), OrnekSure);
            else
                _detayKarti.Kapat();
        }

        private void IstasyonlariDoldur(List<Istasyon> istasyonlar)
        {
            object? secili = (_istasyonSecimi.SelectedItem as SecimOgesi)?.Deger;
            _istasyonSecimi.Items.Clear();
            _istasyonSecimi.Items.Add(new SecimOgesi("Tüm istasyonlar", null));
            foreach (var i in istasyonlar)
                _istasyonSecimi.Items.Add(new SecimOgesi(i.Ad, i.Id));

            _istasyonSecimi.SelectedIndex = 0;
            for (int k = 0; k < _istasyonSecimi.Items.Count; k++)
                if (Equals(((SecimOgesi)_istasyonSecimi.Items[k]!).Deger, secili))
                    _istasyonSecimi.SelectedIndex = k;
        }

        private void TabloyuDoldur()
        {
            string? tip = (_turSecimi.SelectedItem as SecimOgesi)?.Deger as string;
            int? istasyonId = (_istasyonSecimi.SelectedItem as SecimOgesi)?.Deger as int?;

            List<Tasit> liste = _tasitlar.Values
                .Where(t => tip is null || t.Tip == tip)
                .Where(t => istasyonId is null || t.IstasyonId == istasyonId)
                .Where(t => !_sadeceMusait.Checked || t.MusaitMi)
                .OrderByDescending(t => t.MusaitMi).ThenBy(t => t.Kod)
                .ToList();

            _tablo.Rows.Clear();
            // List<Tasit> polimorfizmi: her taşıt kendi DakikaUcretiHesapla override'ını kullanır.
            foreach (var (t, tahmin) in KiralamaServisi.UcretTablosu(liste, OrnekSure))
            {
                int satir = _tablo.Rows.Add(
                    t.Kod,
                    Tema.TurAdi(t.Tip),
                    IstasyonAdi(t),
                    t.BataryaVarMi ? $"%{t.BataryaYuzdesi:0}" : "—",
                    Tema.DurumAdi(t.Durum),
                    KiralamaServisi.BirimDakikaUcreti(t).ToString(),
                    KiralamaServisi.AcilisUcreti(t).ToString(),
                    tahmin.ToString());
                var row = _tablo.Rows[satir];
                row.Tag = t;
                if (KiralamaServisi.KritikBatarya(t))
                    row.Cells["Batarya"].Style.ForeColor = Tema.Kirmizi;
                if (t.Durum != TasitDurumu.Musait)
                    row.DefaultCellStyle.ForeColor = Tema.MetinSoluk;
            }

            _sonucSayisi.Text = $"{_tasitlar.Count} araç • {_tasitlar.Values.Count(t => t.MusaitMi)} müsait • {_istasyonAdlari.Count} istasyon";
        }

        private string IstasyonAdi(Tasit t) =>
            t.IstasyonId is int id && _istasyonAdlari.TryGetValue(id, out var ad) ? ad : "Yolda";

        // ===================== KİRALAMA =====================

        /// <summary>
        /// Telefondan basılı QR ile gelen istek (UI iş parçacığında çağrılır). Aynı kiralama akışı çalışır;
        /// QR telefonda zaten okunduğu için yalnızca simüle QR adımı atlanır (iş kuralları ve Face ID aynı).
        /// </summary>
        public void TelefondanKirala(string aracKodu)
        {
            if (_kiralamaSuruyor) return;   // açık bir kiralama penceresi varken ikinci istek yok sayılır
            try
            {
                Tasit? tasit = _s.Db.TasitlariGetir().FirstOrDefault(t => t.Kod == aracKodu);
                if (tasit is null)
                {
                    Tema.Uyari(FindForm(), $"{aracKodu} kodlu araç bulunamadı.");
                    return;
                }
                Kirala(tasit, qrTelefondaOkundu: true);
            }
            catch (DbException ex)
            {
                Tema.Hata(FindForm(), "Veritabanı hatası:\n" + ex.Message);
            }
        }

        private bool _kiralamaSuruyor;

        private void Kirala(Tasit tasit, bool qrTelefondaOkundu = false)
        {
            if (_kiralamaSuruyor) return;
            _kiralamaSuruyor = true;
            try
            {
                KiralamaAkisi(tasit, qrTelefondaOkundu);
            }
            finally
            {
                _kiralamaSuruyor = false;
            }
        }

        private void KiralamaAkisi(Tasit tasit, bool qrTelefondaOkundu)
        {
            var sahip = FindForm();
            Kullanici? kullanici = _s.Oturum.AktifKullanici;
            if (kullanici is null)
            {
                Tema.Uyari(sahip, "Önce 'Üye & Bakiye' ekranından bir üye seçin.");
                return;
            }

            try
            {
                Tasit guncel = _s.Kiralama.KiralamaKontrol(kullanici, tasit);

                // Çift doğrulama — 1) aracın dinamik QR kodu (telefonda okunduysa atlanır), 2) Face ID
                if (!qrTelefondaOkundu && !SimuleQrDogrula(guncel, sahip)) return;

                using (var faceId = new FaceIdForm(FaceIdModu.Dogrulama, kullanici, _s.Yuz, guncel.Kod))
                {
                    if (faceId.ShowDialog(sahip) != DialogResult.OK)
                    {
                        Tema.Uyari(sahip, "Face ID doğrulaması tamamlanmadı. Kiralama iptal edildi.");
                        return;
                    }
                }

                Yolculuk yolculuk = _s.Kiralama.Kirala(kullanici, guncel);
                _detayKarti.Kapat();
                Tema.Bilgi(sahip,
                    $"🔓 {yolculuk.Tasit.Kod} kilidi açıldı.\n\n" +
                    $"Tarife: {KiralamaServisi.BirimDakikaUcreti(yolculuk.Tasit)} / dk" +
                    (KiralamaServisi.AcilisUcreti(yolculuk.Tasit).Tutar > 0
                        ? $" + {KiralamaServisi.AcilisUcreti(yolculuk.Tasit)} açılış" : "") +
                    "\nİyi sürüşler!");

                _s.VeriDegistiBildir();
                KiralamaBasladi?.Invoke(this, EventArgs.Empty);
            }
            catch (AracMusaitDegilException ex)
            {
                Tema.Uyari(sahip, ex);
                Yenile();
            }
            catch (InvalidOperationException ex)
            {
                Tema.Uyari(sahip, ex);
            }
            catch (DbException ex)
            {
                Tema.Hata(sahip, "Veritabanı hatası:\n" + ex.Message);
            }
        }

        /// <summary>Yedek akış: detay kartındaki dinamik QR, OpenCV ile çözülerek (veya simülasyonla) doğrulanır.</summary>
        private bool SimuleQrDogrula(Tasit guncel, Form? sahip)
        {
            bool kartta = _detayKarti.Tasit?.Kod == guncel.Kod && _detayKarti.GuncelQr is not null;
            DinamikQr qr = kartta ? _detayKarti.GuncelQr! : QrKodServisi.Uret(guncel.Kod, DateTime.Now);
            Bitmap qrGorseli = (kartta ? _detayKarti.QrGoruntusuKopyala() : null)
                               ?? QrKodServisi.Gorsel(qr.Icerik, Tema.Arkaplan, Color.White);
            using var qrTarama = new QrTaramaForm(guncel.Kod, qr, qrGorseli);
            if (qrTarama.ShowDialog(sahip) == DialogResult.OK) return true;
            Tema.Uyari(sahip, "QR kod doğrulaması tamamlanmadı. Kiralama iptal edildi.");
            return false;
        }
    }
}
