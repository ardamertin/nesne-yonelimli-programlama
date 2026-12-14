using System.Data;
using System.Data.Common;
using SimitProjesi.Forms.Kontroller;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Forms.Sayfalar
{
    /// <summary>Bakım tablosu (kritik batarya kırmızı satır), yolculuk geçmişi ve istasyon doluluk raporu.</summary>
    internal sealed class BakimRaporSayfasi : UserControl, ISayfa
    {
        private enum Gorunum { Bakim, Gecmis, Doluluk }

        private readonly UygulamaServisleri _s;
        private readonly DataGridView _tablo = new() { Dock = DockStyle.Fill };
        private readonly FlowLayoutPanel _bakimAraclari = new() { AutoSize = true, BackColor = Tema.Arkaplan, WrapContents = false, Margin = Padding.Empty };
        private readonly Label _ozet = Tema.Etiket("", Tema.Kucuk, Tema.MetinSoluk);
        private readonly Dictionary<Gorunum, Button> _sekmeler = new();
        private Gorunum _gorunum = Gorunum.Bakim;

        public BakimRaporSayfasi(UygulamaServisleri servisler)
        {
            _s = servisler;
            BackColor = Tema.Arkaplan;
            Dock = DockStyle.Fill;

            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Tema.Arkaplan };
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Sekmeler
            var sekmeCubugu = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan, WrapContents = false };
            SekmeEkle(sekmeCubugu, Gorunum.Bakim, "⚙  Bakım Tablosu");
            SekmeEkle(sekmeCubugu, Gorunum.Gecmis, "≡  Yolculuk Geçmişi");
            SekmeEkle(sekmeCubugu, Gorunum.Doluluk, "◉  İstasyon Doluluk");
            duzen.Controls.Add(sekmeCubugu, 0, 0);

            // Araç çubuğu
            var aracCubugu = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan, WrapContents = false };
            var sarj = Tema.AnaButon("⚡  Şarj Et (%100)", 170, 36);
            sarj.Margin = new Padding(0, 4, 10, 0);
            sarj.Click += (_, _) => SeciliAracaUygula(t => { _s.Rapor.SarjEt(t); return $"{t.Kod} şarj edildi ve müsait duruma alındı."; });
            var bakim = Tema.IkincilButon("Bakıma Al / Servise Ver", 200, 36);
            bakim.Margin = new Padding(0, 4, 18, 0);
            bakim.Click += (_, _) => SeciliAracaUygula(t => $"{t.Kod} yeni durum: {Tema.DurumAdi(_s.Rapor.BakimDurumuDegistir(t))}.");
            var lejant = Tema.Etiket("■", Tema.AltBaslik, Tema.Kirmizi);
            lejant.Margin = new Padding(0, 9, 2, 0);
            var lejantMetni = Tema.Etiket($"Batarya < %{Tasit.MinimumKiralamaBataryasi:0} (kiralanamaz)", Tema.Kucuk, Tema.MetinSoluk);
            lejantMetni.Margin = new Padding(0, 13, 18, 0);
            _bakimAraclari.Controls.AddRange(new Control[] { sarj, bakim, lejant, lejantMetni });
            aracCubugu.Controls.Add(_bakimAraclari);
            _ozet.Margin = new Padding(0, 13, 0, 0);
            aracCubugu.Controls.Add(_ozet);
            duzen.Controls.Add(aracCubugu, 0, 1);

            // Tablo
            var kart = new KartPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(12) };
            Tema.GridStil(_tablo);
            _tablo.DataBindingComplete += (_, _) => BagliTabloBicimle();
            kart.Icerik.Controls.Add(_tablo);
            duzen.Controls.Add(kart, 0, 2);

            Controls.Add(duzen);
            SekmeleriBoya();
        }

        public string Baslik => "Bakım & Raporlar";
        public string Aciklama => "Kritik bataryalı araçlar, yolculuk geçmişi ve istasyon doluluğu.";

        private void SekmeEkle(FlowLayoutPanel cubuk, Gorunum g, string metin)
        {
            var b = Tema.IkincilButon(metin, 200, 40);
            b.Margin = new Padding(0, 4, 10, 0);
            b.Click += (_, _) =>
            {
                _gorunum = g;
                SekmeleriBoya();
                Yenile();
            };
            _sekmeler[g] = b;
            cubuk.Controls.Add(b);
        }

        private void SekmeleriBoya()
        {
            foreach (var (g, b) in _sekmeler)
            {
                bool aktif = g == _gorunum;
                b.BackColor = aktif ? Tema.Mor : Tema.Kart;
                b.ForeColor = aktif ? Color.White : Tema.MetinSoluk;
                b.FlatAppearance.BorderColor = aktif ? Tema.Mor : Tema.Cizgi;
                b.FlatAppearance.MouseOverBackColor = aktif ? Tema.MorAcik : Tema.KartAcik;
            }
            _bakimAraclari.Visible = _gorunum == Gorunum.Bakim;
        }

        public void Yenile()
        {
            try
            {
                switch (_gorunum)
                {
                    case Gorunum.Bakim: BakimTablosu(); break;
                    case Gorunum.Gecmis: TabloBagla(_s.Rapor.YolculukGecmisi(), "yolculuk kaydı"); break;
                    case Gorunum.Doluluk: TabloBagla(_s.Rapor.IstasyonDoluluk(), "istasyon"); break;
                }
            }
            catch (DbException ex)
            {
                Tema.Hata(FindForm(), "Rapor yüklenemedi:\n" + ex.Message);
            }
        }

        private void TabloyuSifirla()
        {
            _tablo.DataSource = null;
            _tablo.Rows.Clear();
            _tablo.Columns.Clear();
        }

        private void BakimTablosu()
        {
            TabloyuSifirla();
            _tablo.Columns.Add("Kod", "KOD");
            _tablo.Columns.Add("Tur", "TÜR");
            _tablo.Columns.Add("Istasyon", "İSTASYON");
            _tablo.Columns.Add("Batarya", "BATARYA");
            _tablo.Columns.Add("Durum", "DURUM");
            _tablo.Columns.Add("Not", "BAKIM NOTU");
            _tablo.Columns["Not"]!.FillWeight = 160;

            var istasyonlar = _s.Rapor.IstasyonAdlari();
            List<Tasit> liste = _s.Rapor.BakimListesi();
            foreach (Tasit t in liste)
            {
                bool kritik = KiralamaServisi.KritikBatarya(t);
                string not = kritik ? "ŞARJ GEREKLİ — kiralamaya kapalı"
                    : t.Durum == TasitDurumu.Bakimda ? "Serviste"
                    : t.BataryaVarMi && t.BataryaYuzdesi < 50 ? "Yakında şarj"
                    : "Sorun yok";

                int i = _tablo.Rows.Add(
                    t.Kod,
                    Tema.TurAdi(t.Tip),
                    t.IstasyonId is int id && istasyonlar.TryGetValue(id, out var ad) ? ad : "Yolda",
                    t.BataryaVarMi ? $"%{t.BataryaYuzdesi:0.#}" : "—",
                    Tema.DurumAdi(t.Durum),
                    not);
                var satir = _tablo.Rows[i];
                satir.Tag = t;

                if (kritik)
                {
                    satir.DefaultCellStyle.BackColor = Tema.Kirmizi;        // #FF2A5F
                    satir.DefaultCellStyle.ForeColor = Color.White;
                    satir.DefaultCellStyle.SelectionBackColor = Tema.KirmiziKoyu;
                    satir.DefaultCellStyle.SelectionForeColor = Color.White;
                    satir.DefaultCellStyle.Font = Tema.Kalin;
                }
                else if (t.Durum == TasitDurumu.Bakimda)
                {
                    satir.DefaultCellStyle.ForeColor = Tema.MorAcik;
                }
            }

            int kritikSayisi = liste.Count(KiralamaServisi.KritikBatarya);
            _ozet.Text = $"{liste.Count} araç • {kritikSayisi} kritik batarya • {liste.Count(t => t.Durum == TasitDurumu.Bakimda)} bakımda";
            _ozet.ForeColor = kritikSayisi > 0 ? Tema.Kirmizi : Tema.MetinSoluk;
        }

        private void TabloBagla(DataTable tablo, string birim)
        {
            TabloyuSifirla();
            _tablo.DataSource = tablo;
            _ozet.Text = $"{tablo.Rows.Count} {birim}";
            _ozet.ForeColor = Tema.MetinSoluk;
        }

        private void BagliTabloBicimle()
        {
            if (_tablo.DataSource is null) return;
            Tema.SutunlariBicimlendir(_tablo);
            foreach (DataGridViewColumn c in _tablo.Columns)
                c.HeaderText = c.HeaderText.ToUpper(new System.Globalization.CultureInfo("tr-TR"));

            if (_gorunum != Gorunum.Doluluk || !_tablo.Columns.Contains("Doluluk %")) return;
            foreach (DataGridViewRow r in _tablo.Rows)
            {
                if (r.Cells["Doluluk %"].Value is not decimal oran) continue;
                var hucre = r.Cells["Doluluk %"];
                hucre.Style.Font = Tema.Kalin;
                hucre.Style.ForeColor = oran >= 80 ? Tema.Mor : oran <= 30 ? Tema.Kirmizi : Tema.Camgobegi;
            }
        }

        private void SeciliAracaUygula(Func<Tasit, string> islem)
        {
            var sahip = FindForm();
            if (_tablo.CurrentRow?.Tag is not Tasit t)
            {
                Tema.Uyari(sahip, "Tablodan bir araç seçin.");
                return;
            }
            try
            {
                Tema.Bilgi(sahip, islem(t));
                _s.VeriDegistiBildir();
            }
            catch (Exception ex) when (ex is AracMusaitDegilException or InvalidOperationException or ArgumentException)
            {
                Tema.Uyari(sahip, ex);
            }
            catch (DbException ex)
            {
                Tema.Hata(sahip, "Güncellenemedi:\n" + ex.Message);
            }
        }
    }
}
