using System.Data;
using SimitProjesi.Data;
using SimitProjesi.Models;

namespace SimitProjesi.Services
{
    public sealed record OzetIstatistik(int ToplamArac, int MusaitArac, int AktifSurus, int KritikBatarya);

    /// <summary>Bakım ve raporlama işlemleri.</summary>
    public sealed class RaporServisi
    {
        private readonly VeriTabani _db;

        public RaporServisi(VeriTabani db) => _db = db;

        public OzetIstatistik Ozet()
        {
            List<Tasit> tasitlar = _db.TasitlariGetir();
            return new OzetIstatistik(
                tasitlar.Count,
                tasitlar.Count(t => t.MusaitMi),
                tasitlar.Count(t => t.Durum == TasitDurumu.Kullanimda),
                tasitlar.Count(KiralamaServisi.KritikBatarya));
        }

        /// <summary>Kritik bataryalı araçlar en üstte olacak şekilde tüm araçlar.</summary>
        public List<Tasit> BakimListesi() =>
            _db.TasitlariGetir()
               .OrderByDescending(KiralamaServisi.KritikBatarya)
               .ThenBy(t => t.BataryaVarMi ? t.BataryaYuzdesi : 101)
               .ThenBy(t => t.Kod)
               .ToList();

        public void SarjEt(Tasit tasit)
        {
            if (!tasit.BataryaVarMi)
                throw new InvalidOperationException($"{tasit.Kod} bir bisiklet; bataryası yok.");
            if (tasit.Durum == TasitDurumu.Kullanimda)
                throw new AracMusaitDegilException(tasit);
            if (!_db.TasitBakimGuncelle(tasit.Id, TasitDurumu.Musait, 100))
                throw new AracMusaitDegilException($"{tasit.Kod} şu anda güncellenemiyor.");
        }

        public TasitDurumu BakimDurumuDegistir(Tasit tasit)
        {
            if (tasit.Durum == TasitDurumu.Kullanimda)
                throw new AracMusaitDegilException(tasit);
            var yeni = tasit.Durum == TasitDurumu.Bakimda ? TasitDurumu.Musait : TasitDurumu.Bakimda;
            if (!_db.TasitBakimGuncelle(tasit.Id, yeni, null))
                throw new AracMusaitDegilException($"{tasit.Kod} şu anda güncellenemiyor.");
            return yeni;
        }

        /// <summary>Tüm yolculuklar; "Tür" sütunu yalnızca gösterim için çevrilir (DB değeri değişmez).</summary>
        public DataTable YolculukGecmisi()
        {
            DataTable tablo = _db.TumYolculuklariGetir();
            if (tablo.Columns.Contains("Tür"))
                foreach (DataRow satir in tablo.Rows)
                    if (satir["Tür"] is string tip)
                        satir["Tür"] = Tasit.GorunenAd(tip);
            return tablo;
        }

        // ---------- Filo Yönetimi ----------

        public const double SahaSarjEsigi = 25;

        /// <summary>Saha şarj ekibinin toplayacağı araçlar: batarya &lt; %25 ve kullanımda değil.</summary>
        public List<Tasit> SahaSarjAdaylari() =>
            _db.TasitlariGetir()
               .Where(t => t.BataryaVarMi && t.BataryaYuzdesi < SahaSarjEsigi && t.Durum != TasitDurumu.Kullanimda)
               .OrderBy(t => t.BataryaYuzdesi)
               .ToList();

        /// <summary>Tek tıkla saha şarj operasyonu: adayları %100 şarj edip müsait yapar.</summary>
        public List<string> SahaSarjEkibiGonder() => _db.SahaSarjUygula(SahaSarjEsigi);

        public List<IstasyonGelirOzeti> IstasyonGelirleri() => _db.IstasyonGelirRaporu();

        public DataTable IstasyonDoluluk() => _db.IstasyonDolulukRaporu();

        public Dictionary<int, string> IstasyonAdlari() =>
            _db.IstasyonlariGetir().ToDictionary(i => i.Id, i => i.Ad);
    }
}
