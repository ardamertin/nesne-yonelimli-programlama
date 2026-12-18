using System.Data.Common;
using SimitProjesi.Data;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Sayfalar
{
    /// <summary>
    /// Şifreli Filo Yönetimi (admin) paneli: saha şarj ekibi operasyonu, dinamik tarife modu ve
    /// istasyon bazlı gelir / kullanım yoğunluğu özet kartları.
    /// </summary>
    internal sealed class FiloYonetimiSayfasi : UserControl, ISayfa
    {
        private readonly UygulamaServisleri _s;
        private readonly AdminServisi _admin;
        private readonly Dictionary<TarifeModu, Button> _tarifeButonlari = new();
        private readonly Label _tarifeDurumu = Tema.Etiket("", Tema.Buyuk, Tema.Camgobegi);
        private readonly Label _tarifeOrnek = Tema.Etiket("", Tema.Normal, Tema.MetinSoluk);
        private readonly Label _sarjSayisi = Tema.Etiket("", Tema.Buyuk, Tema.Kirmizi);
        private readonly Label _sarjListesi = Tema.Etiket("", Tema.Kucuk, Tema.MetinSoluk);
        private readonly Label _sarjSonuc = Tema.Etiket("", Tema.KucukKalin, Tema.Camgobegi);
        private readonly Button _sarjButonu = Tema.AnaButon("⚡  Saha Şarj Ekibi Gönder", 300, 46);
        private readonly FlowLayoutPanel _istasyonKartlari = new()
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Tema.Arkaplan,
            WrapContents = true
        };

        private readonly TelefonSunucusu? _telefon;

        public FiloYonetimiSayfasi(UygulamaServisleri servisler, AdminServisi admin, TelefonSunucusu? telefon = null)
        {
            _s = servisler;
            _admin = admin;
            _telefon = telefon;
            BackColor = Tema.Arkaplan;
            Dock = DockStyle.Fill;

            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, BackColor = Tema.Arkaplan };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 250));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            duzen.Controls.Add(TarifeKarti(), 0, 0);
            duzen.Controls.Add(SarjKarti(), 1, 0);

            var baslik = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan };
            var baslikMetni = Tema.Etiket("İSTASYON BAZLI GELİR & KULLANIM YOĞUNLUĞU", Tema.KucukKalin, Tema.Camgobegi);
            baslikMetni.Location = new Point(0, 10);
            var cikis = Tema.IkincilButon("🔓  Yönetici Çıkışı", 170, 30);
            cikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cikis.Click += (_, _) =>
            {
                _admin.CikisYap();
                CikisYapildi?.Invoke(this, EventArgs.Empty);
            };
            var qrOlustur = Tema.IkincilButon("▣  QR'ları Oluştur", 170, 30);
            qrOlustur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            qrOlustur.Click += (_, _) => QrlariOlustur();
            baslik.Controls.Add(baslikMetni);
            baslik.Controls.Add(cikis);
            baslik.Controls.Add(qrOlustur);
            baslik.Resize += (_, _) =>
            {
                cikis.Location = new Point(baslik.Width - cikis.Width - 14, 0);
                qrOlustur.Location = new Point(cikis.Left - qrOlustur.Width - 10, 0);
            };
            duzen.Controls.Add(baslik, 0, 1);
            duzen.SetColumnSpan(baslik, 2);

            duzen.Controls.Add(_istasyonKartlari, 0, 2);
            duzen.SetColumnSpan(_istasyonKartlari, 2);
            Controls.Add(duzen);
        }

        public string Baslik => "Filo Yönetimi";
        public string Aciklama => "Yönetici paneli: saha şarj operasyonu, dinamik tarife ve istasyon gelir analizi.";

        public event EventHandler? CikisYapildi;

        // ===================== KARTLAR =====================

        private Control TarifeKarti()
        {
            var kart = new KartPanel("DİNAMİK TARİFE MODU") { Dock = DockStyle.Fill, CerceveRengi = Tema.Mor };
            kart.BaslikEtiketi!.ForeColor = Tema.Camgobegi;
            var akis = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Tema.Kart };
            akis.Controls.Add(_tarifeDurumu);

            var butonlar = new FlowLayoutPanel { AutoSize = true, WrapContents = false, BackColor = Tema.Kart, Margin = new Padding(0, 8, 0, 8) };
            foreach (TarifeModu mod in Enum.GetValues<TarifeModu>())
            {
                string ikon = mod switch { TarifeModu.YagmurluYogunSaat => "☔", TarifeModu.GeceIndirimi => "☾", _ => "●" };
                var b = Tema.IkincilButon($"{ikon}  {Tarife.Ad(mod)}\n{Tarife.CarpanGetir(mod):0.0}x", 196, 56);
                b.Margin = new Padding(0, 0, 8, 0);
                b.Click += (_, _) => TarifeSec(mod);
                _tarifeButonlari[mod] = b;
                butonlar.Controls.Add(b);
            }
            akis.Controls.Add(butonlar);
            akis.Controls.Add(Tema.Etiket("Seçilen mod tüm haritadaki ve kartlardaki dakika ücretlerine anında uygulanır.",
                Tema.Kucuk, Tema.MetinSoluk));
            _tarifeOrnek.Margin = new Padding(0, 8, 0, 0);
            akis.Controls.Add(_tarifeOrnek);
            kart.Icerik.Controls.Add(akis);
            return kart;
        }

        private Control SarjKarti()
        {
            var kart = new KartPanel("SAHA ŞARJ EKİBİ") { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 14) };
            kart.BaslikEtiketi!.ForeColor = Tema.Camgobegi;
            var akis = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Tema.Kart };
            akis.Controls.Add(_sarjSayisi);
            _sarjListesi.MaximumSize = new Size(420, 0);
            akis.Controls.Add(_sarjListesi);
            _sarjButonu.Margin = new Padding(0, 12, 0, 6);
            _sarjButonu.Click += (_, _) => SahaSarj();
            akis.Controls.Add(_sarjButonu);
            _sarjSonuc.MaximumSize = new Size(420, 0);
            akis.Controls.Add(_sarjSonuc);
            kart.Icerik.Controls.Add(akis);
            return kart;
        }

        private static Control IstasyonKarti(IstasyonGelirOzeti o, Para toplamGelir)
        {
            var kart = new KartPanel(o.Ad) { Size = new Size(286, 214), Margin = new Padding(0, 0, 14, 14) };
            var akis = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Tema.Kart };
            akis.Controls.Add(Tema.Etiket("GELİR", Tema.KucukKalin, Tema.MetinSoluk));
            akis.Controls.Add(Tema.Etiket(o.Gelir.ToString(), Tema.Buyuk, Tema.Camgobegi));
            double pay = toplamGelir.Tutar > 0 ? (double)(o.Gelir.Tutar / toplamGelir.Tutar) * 100 : 0;
            akis.Controls.Add(Tema.Etiket($"Toplam gelirin %{pay:0}'i  •  {o.YolculukSayisi} yolculuk  •  {o.ToplamDakika} dk",
                Tema.Kucuk, Tema.MetinSoluk));

            var dolulukBaslik = Tema.Etiket($"Doluluk  {o.AracSayisi}/{o.Kapasite} araç  •  {o.MusaitArac} müsait",
                Tema.KucukKalin, o.DolulukYuzdesi >= 80 ? Tema.Mor : o.DolulukYuzdesi <= 30 ? Tema.Kirmizi : Tema.Metin);
            dolulukBaslik.Margin = new Padding(0, 12, 0, 4);
            akis.Controls.Add(dolulukBaslik);
            akis.Controls.Add(new BataryaCubugu { Width = 240, Height = 10, KritikEsik = 0, Deger = o.DolulukYuzdesi });

            string yogunluk = o.YolculukSayisi switch
            {
                0 => "○ Kullanım yok",
                < 3 => "◔ Düşük yoğunluk",
                < 8 => "◑ Orta yoğunluk",
                _ => "● Yüksek yoğunluk"
            };
            var y = Tema.Etiket(yogunluk, Tema.KucukKalin, o.YolculukSayisi >= 8 ? Tema.Mor : Tema.Camgobegi);
            y.Margin = new Padding(0, 8, 0, 0);
            akis.Controls.Add(y);
            kart.Icerik.Controls.Add(akis);
            return kart;
        }

        // ===================== VERİ =====================

        public void Yenile()
        {
            if (!_admin.GirisYapildi) return;
            TarifeGoster();
            try
            {
                List<Tasit> adaylar = _s.Rapor.SahaSarjAdaylari();
                _sarjSayisi.Text = adaylar.Count == 0 ? "✓ Tüm filo şarjlı" : $"{adaylar.Count} araç şarj bekliyor";
                _sarjSayisi.ForeColor = adaylar.Count == 0 ? Tema.Camgobegi : Tema.Kirmizi;
                _sarjListesi.Text = adaylar.Count == 0
                    ? $"Bataryası %{RaporServisi.SahaSarjEsigi:0}'in altında araç yok."
                    : $"Batarya < %{RaporServisi.SahaSarjEsigi:0}: " + string.Join(", ", adaylar.Select(t => $"{t.Kod} (%{t.BataryaYuzdesi:0})"));
                _sarjButonu.Enabled = adaylar.Count > 0;
                _sarjButonu.BackColor = adaylar.Count > 0 ? Tema.Mor : Tema.Cizgi;

                List<IstasyonGelirOzeti> gelirler = _s.Rapor.IstasyonGelirleri();
                var toplam = new Para(gelirler.Sum(g => g.Gelir.Tutar));
                _istasyonKartlari.SuspendLayout();
                while (_istasyonKartlari.Controls.Count > 0) _istasyonKartlari.Controls[0].Dispose();
                _istasyonKartlari.Controls.Add(ToplamKarti(gelirler, toplam));
                foreach (var g in gelirler.OrderByDescending(g => g.Gelir.Tutar))
                    _istasyonKartlari.Controls.Add(IstasyonKarti(g, toplam));
                _istasyonKartlari.ResumeLayout();
            }
            catch (DbException ex)
            {
                Tema.Hata(FindForm(), "Filo verisi yüklenemedi:\n" + ex.Message);
            }
        }

        private static Control ToplamKarti(List<IstasyonGelirOzeti> gelirler, Para toplam)
        {
            var kart = new KartPanel("TÜM İSTASYONLAR") { Size = new Size(286, 214), Margin = new Padding(0, 0, 14, 14), CerceveRengi = Tema.Mor };
            kart.BaslikEtiketi!.ForeColor = Tema.Camgobegi;
            var akis = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Tema.Kart };
            akis.Controls.Add(Tema.Etiket("TOPLAM GELİR", Tema.KucukKalin, Tema.MetinSoluk));
            akis.Controls.Add(Tema.Etiket(toplam.ToString(), Tema.Buyuk, Tema.Mor));
            akis.Controls.Add(Tema.Etiket($"{gelirler.Sum(g => g.YolculukSayisi)} yolculuk  •  {gelirler.Sum(g => g.ToplamDakika)} dk",
                Tema.Kucuk, Tema.MetinSoluk));
            var enYogun = gelirler.OrderByDescending(g => g.YolculukSayisi).FirstOrDefault();
            if (enYogun is { YolculukSayisi: > 0 })
            {
                var e = Tema.Etiket($"★ En yoğun: {enYogun.Ad}", Tema.KucukKalin, Tema.Camgobegi);
                e.Margin = new Padding(0, 14, 0, 0);
                akis.Controls.Add(e);
            }
            int arac = gelirler.Sum(g => g.AracSayisi), kapasite = gelirler.Sum(g => g.Kapasite);
            var d = Tema.Etiket($"Filo doluluğu: {arac}/{kapasite} park yeri", Tema.Kucuk, Tema.MetinSoluk);
            d.Margin = new Padding(0, 6, 0, 0);
            akis.Controls.Add(d);
            kart.Icerik.Controls.Add(akis);
            return kart;
        }

        private void TarifeGoster()
        {
            _tarifeDurumu.Text = $"{Tarife.Ad(Tarife.Mod)}  •  {Tarife.Carpan:0.0}x";
            _tarifeDurumu.ForeColor = Tarife.Carpan > 1 ? Tema.Mor : Tema.Camgobegi;
            foreach (var (mod, b) in _tarifeButonlari)
            {
                bool aktif = mod == Tarife.Mod;
                b.BackColor = aktif ? Tema.Mor : Tema.Kart;
                b.ForeColor = aktif ? Color.White : Tema.Camgobegi;
                b.FlatAppearance.BorderColor = aktif ? Tema.MorAcik : Tema.Cizgi;
            }
            // Polimorfik örnek: her taşıt türü kendi override'ı + tarife çarpanı ile.
            var ornekler = new Tasit[] { new Scooter("ÖRNEK-S"), new ElektrikliBisiklet("ÖRNEK-E"), new Bisiklet("ÖRNEK-B") };
            _tarifeOrnek.Text = "Güncel dakika ücretleri:  " + string.Join("   •   ",
                ornekler.Select(t => $"{Tema.TurAdi(t.Tip)} {KiralamaServisi.BirimDakikaUcreti(t)}"));
        }

        private void TarifeSec(TarifeModu mod)
        {
            if (mod == Tarife.Mod) return;
            Tarife.Mod = mod;   // Tarife.Degisti → AnaForm tüm ekranları ve haritayı tazeler.
            TarifeGoster();
        }

        /// <summary>Basılı QR paketi: her araç için PNG + tek yazdırılabilir HTML → Belgelerim\SimitQR.</summary>
        private void QrlariOlustur()
        {
            var sahip = FindForm();
            string? ip = TelefonSunucusu.YerelIpBul();
            if (ip is null)
            {
                Tema.Uyari(sahip, "Bilgisayarın yerel IP adresi bulunamadı.\n\nWi-Fi'ye bağlanıp tekrar deneyin. " +
                                  "QR'lar oluşturulmadı; simüle QR akışı (detay kartı) çalışmaya devam eder.");
                return;
            }
            try
            {
                QrPaketiSonucu sonuc = QrPaketiServisi.Olustur(_s.Db.TasitlariGetir(), ip, QrPaketiServisi.VarsayilanKlasor());
                string sunucu = _telefon is { Calisiyor: true }
                    ? $"Telefon sunucusu çalışıyor (port {QrKodServisi.TelefonPortu})."
                    : "⚠ Telefon sunucusu şu an çalışmıyor; QR'lar okutulduğunda sayfa açılmaz.";
                Tema.Bilgi(sahip, $"▣ {sonuc.PngYollari.Count} araç için QR oluşturuldu.\n\n" +
                                  $"Adres: http://{ip}:{QrKodServisi.TelefonPortu}\nKlasör: {sonuc.Klasor}\n" +
                                  $"Yazdırmak için: {QrPaketiServisi.HtmlDosyaAdi}\n\n{sunucu}\n" +
                                  "Telefon bilgisayarla aynı Wi-Fi'de olmalı. IP değişirse yeniden üretin.");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sonuc.Klasor) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or DbException or System.ComponentModel.Win32Exception)
            {
                Tema.Hata(sahip, "QR'lar oluşturulamadı:\n" + ex.Message);
            }
        }

        private void SahaSarj()
        {
            var sahip = FindForm();
            try
            {
                List<string> kodlar = _s.Rapor.SahaSarjEkibiGonder();
                _sarjSonuc.Text = kodlar.Count == 0
                    ? "Şarj edilecek araç bulunamadı."
                    : $"✓ Saha ekibi {kodlar.Count} aracı topladı ve %100 şarj etti: {string.Join(", ", kodlar)}  ({DateTime.Now:HH:mm})";
                _s.VeriDegistiBildir();
                if (kodlar.Count > 0)
                    Tema.Bilgi(sahip, $"⚡ Saha şarj ekibi operasyonu tamamlandı.\n\n{kodlar.Count} araç %100 şarj edildi ve kiralamaya açıldı:\n{string.Join(", ", kodlar)}");
            }
            catch (DbException ex)
            {
                Tema.Hata(sahip, "Şarj operasyonu kaydedilemedi:\n" + ex.Message);
            }
        }
    }
}
