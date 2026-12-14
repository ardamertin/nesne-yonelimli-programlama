using SimitProjesi.Data;
using SimitProjesi.Models;

namespace SimitProjesi.Services
{
    public sealed record BirakmaSonucu(string AracKodu, Sure Sure, Para Ucret, string OdemeYontemi, double? KalanBatarya, int OdemeId);

    /// <summary>Kiralama iş kuralları: filtreleme, polimorfik ücretlendirme, başlatma ve bırakma.</summary>
    public sealed class KiralamaServisi
    {
        /// <summary>Kiralama için bakiyenin karşılaması gereken asgari süre.</summary>
        public static readonly Sure OnOdemeSuresi = new(5);
        public static readonly Sure UzunSurusEsigi = new(30);

        private readonly VeriTabani _db;
        private readonly Dictionary<int, Yolculuk> _aktifYolculuklar = new();

        public KiralamaServisi(VeriTabani db) => _db = db;

        // ---------- Polimorfik ücretlendirme ----------

        /// <summary>Her taşıt kendi override'ı ile ücretini hesaplar (List&lt;Tasit&gt; polimorfizmi).</summary>
        public static List<(Tasit Tasit, Para Ucret)> UcretTablosu(List<Tasit> tasitlar, Sure sure)
        {
            var sonuc = new List<(Tasit, Para)>(tasitlar.Count);
            foreach (Tasit t in tasitlar)
                sonuc.Add((t, t.DakikaUcretiHesapla(sure)));
            return sonuc;
        }

        /// <summary>
        /// Ekranda gösterilen dakika ücreti: taban ücret × aktif tarife çarpanı, tek seferde
        /// yuvarlanır (Para: decimal, 2 hane, AwayFromZero). Örn. 3,25 × 1,5 = 4,875 → 4,88.
        /// Tahsil edilen tutar bundan bağımsızdır: <see cref="Tasit.DakikaUcretiHesapla"/>.
        /// </summary>
        public static Para BirimDakikaUcreti(Tasit t) => Tarife.Uygula(t.TabanDakikaUcreti);

        /// <summary>Ekranda gösterilen açılış ücreti: taban açılış × aktif tarife çarpanı.</summary>
        public static Para AcilisUcreti(Tasit t) => Tarife.Uygula(t.TabanAcilisUcreti);

        public static Para OnOdemeTutari(Tasit t) => t.DakikaUcretiHesapla(OnOdemeSuresi);

        public static bool KritikBatarya(Tasit t) =>
            t.BataryaVarMi && t.BataryaYuzdesi < Tasit.MinimumKiralamaBataryasi;

        // ---------- Listeleme ----------

        public List<Tasit> TasitlariFiltrele(string? tip, int? istasyonId, bool sadeceMusait)
        {
            IEnumerable<Tasit> sorgu = _db.TasitlariGetir();
            if (!string.IsNullOrEmpty(tip)) sorgu = sorgu.Where(t => t.Tip == tip);
            if (istasyonId.HasValue) sorgu = sorgu.Where(t => t.IstasyonId == istasyonId);
            if (sadeceMusait) sorgu = sorgu.Where(t => t.MusaitMi);
            return sorgu.OrderByDescending(t => t.MusaitMi).ThenBy(t => t.Kod).ToList();
        }

        // ---------- Aktif yolculuk ----------

        public Yolculuk? AktifYolculukGetir(Kullanici kullanici)
        {
            ArgumentNullException.ThrowIfNull(kullanici);
            if (_aktifYolculuklar.TryGetValue(kullanici.Id, out var mevcut))
                return mevcut;

            var kayit = _db.AktifYolculukGetir(kullanici.Id);
            if (kayit is null) return null;

            Tasit tasit = _db.TasitGetir(kayit.TasitId)
                          ?? throw new InvalidOperationException("Aktif yolculuğun aracı bulunamadı.");
            Istasyon istasyon = _db.IstasyonGetir(kayit.BaslangicIstasyonId)
                                ?? throw new InvalidOperationException("Aktif yolculuğun istasyonu bulunamadı.");

            var yolculuk = Yolculuk.GeriYukle(kayit.YolculukId, kullanici, tasit, istasyon, kayit.BaslangicZamani);
            _aktifYolculuklar[kullanici.Id] = yolculuk;
            return yolculuk;
        }

        // ---------- Kiralama ----------

        /// <summary>
        /// Kiralama ön kontrolü. Aracın güncel halini döner.
        /// Aktif yolculuk veya yetersiz bakiye → InvalidOperationException, müsait değil → AracMusaitDegilException.
        /// </summary>
        public Tasit KiralamaKontrol(Kullanici kullanici, Tasit tasit)
        {
            ArgumentNullException.ThrowIfNull(kullanici);
            ArgumentNullException.ThrowIfNull(tasit);

            var aktif = AktifYolculukGetir(kullanici);
            if (aktif is not null)
                throw new InvalidOperationException(
                    $"Zaten aktif bir yolculuğunuz var ({aktif.Tasit.Kod}). Yeni araç kiralamadan önce mevcut aracı bırakın.");

            Tasit guncel = _db.TasitGetir(tasit.Id) ?? throw new AracMusaitDegilException($"{tasit.Kod} kodlu araç bulunamadı.");
            if (!guncel.MusaitMi)
                throw new AracMusaitDegilException(guncel);

            Para gerekli = OnOdemeTutari(guncel);
            if (kullanici.Bakiye.Tutar < gerekli.Tutar)
                throw new InvalidOperationException(
                    $"Yetersiz bakiye. {guncel.TurAdi} için en az {OnOdemeSuresi} karşılığı {gerekli} gerekir; bakiyeniz {kullanici.Bakiye}.");

            return guncel;
        }

        public Yolculuk Kirala(Kullanici kullanici, Tasit tasit)
        {
            Tasit guncel = KiralamaKontrol(kullanici, tasit);
            Istasyon istasyon = (guncel.IstasyonId is int id ? _db.IstasyonGetir(id) : null)
                                ?? throw new AracMusaitDegilException($"{guncel.Kod} kodlu araç bir istasyonda değil.");

            var yolculuk = new Yolculuk(kullanici, guncel, istasyon);
            try
            {
                _db.YolculukBaslat(yolculuk);
            }
            catch
            {
                yolculuk.Dispose();
                throw;
            }

            _aktifYolculuklar[kullanici.Id] = yolculuk;
            return yolculuk;
        }

        // ---------- Bırakma ----------

        public BirakmaSonucu YolculukBitir(Kullanici kullanici, Istasyon bitisIstasyonu) =>
            YolculukBitir(kullanici, bitisIstasyonu, null);

        /// <summary>
        /// Geofence kuralı: aracın anlık konumu yasaklı bölgedeyse sürüş bitirilemez
        /// (<see cref="GeofenceIhlaliException"/>).
        /// </summary>
        public BirakmaSonucu YolculukBitir(Kullanici kullanici, Istasyon bitisIstasyonu, SurusKonumu? anlikKonum)
        {
            ArgumentNullException.ThrowIfNull(bitisIstasyonu);
            if (anlikKonum is not null && GeofenceServisi.Bul(anlikKonum.Enlem, anlikKonum.Boylam) is { } bolge)
                throw new GeofenceIhlaliException(bolge);
            Yolculuk yolculuk = AktifYolculukGetir(kullanici)
                                ?? throw new InvalidOperationException("Bitirilecek aktif yolculuk yok.");

            // using → Dispose ile log yazılır; hata olsa da önbellekten çıkarılır ve DB'den yeniden yüklenir.
            using (yolculuk)
            {
                _aktifYolculuklar.Remove(kullanici.Id);

                Para ucret = yolculuk.Bitir(bitisIstasyonu);
                string yontem = kullanici.Bakiye.Tutar >= ucret.Tutar ? "Bakiye" : "KrediKarti";
                int odemeId = _db.YolculukBitir(yolculuk, yontem);
                if (yontem == "Bakiye")
                    kullanici.BakiyeDus(ucret);

                return new BirakmaSonucu(
                    yolculuk.Tasit.Kod,
                    yolculuk.Sure!,
                    ucret,
                    yontem,
                    yolculuk.Tasit.BataryaVarMi ? yolculuk.Tasit.BataryaYuzdesi : null,
                    odemeId);
            }
        }
    }
}
