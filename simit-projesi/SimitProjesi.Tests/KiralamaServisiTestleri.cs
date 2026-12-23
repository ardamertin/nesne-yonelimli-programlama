using System.Data;
using SimitProjesi.Models;
using SimitProjesi.Services;

namespace SimitProjesi.Tests
{
    /// <summary>Servis katmanı testleri — geçici SQLite dosyası (LocalDB'ye dokunmaz).</summary>
    public class KiralamaServisiTestleri : TarifeSifirlayan
    {
        private readonly GeciciSqliteVeritabani _vt = new();

        protected override void Temizle() => _vt.Dispose();

        [Fact]
        public void YasakliBolgedeBirakma_GeofenceIhlaliException_YolculukDevamEder()
        {
            var servis = new KiralamaServisi(_vt.Db);
            Kullanici uye = _vt.IlkKullanici();
            Istasyon kadikoy = _vt.Istasyon("Kadıköy İskele");
            servis.Kirala(uye, _vt.Tasit("SMT-S001"));

            var yasakli = new SurusKonumu(40.98835, 29.02405, 18, 350);   // Kadıköy Sahil Yürüyüş Yolu
            var ex = Assert.Throws<GeofenceIhlaliException>(() => servis.YolculukBitir(uye, kadikoy, yasakli));

            Assert.Contains("Kadıköy Sahil", ex.Message);
            Assert.NotNull(servis.AktifYolculukGetir(uye));                      // sürüş bitmedi
            Assert.Equal(TasitDurumu.Kullanimda, _vt.Tasit("SMT-S001").Durum);  // DB'de hâlâ kullanımda
        }

        [Fact]
        public void SerbestBolgedeBirakma_TahsilEdilenTutarDakikaUcretiyleAyni()
        {
            var servis = new KiralamaServisi(_vt.Db);
            Kullanici uye = _vt.IlkKullanici();
            decimal oncekiBakiye = uye.Bakiye.Tutar;
            Istasyon kadikoy = _vt.Istasyon("Kadıköy İskele");
            Tarife.Mod = TarifeModu.YagmurluYogunSaat;
            servis.Kirala(uye, _vt.Tasit("SMT-E001"));

            var serbest = new SurusKonumu((double)kadikoy.Enlem, (double)kadikoy.Boylam, 0, 0);
            Assert.Null(GeofenceServisi.Bul(serbest.Enlem, serbest.Boylam));
            BirakmaSonucu sonuc = servis.YolculukBitir(uye, kadikoy, serbest);

            Assert.Equal(new Sure(1), sonuc.Sure);
            Assert.Equal(9.38m, sonuc.Ucret.Tutar);                              // (3 + 3,25) × 1,5 = 9,375 → 9,38
            Assert.Equal(oncekiBakiye - 9.38m, uye.Bakiye.Tutar);
            Assert.Null(servis.AktifYolculukGetir(uye));
        }

        [Fact]
        public void DusukBataryaliAraci_KiralamaKontrol_AracMusaitDegilException()
        {
            var servis = new KiralamaServisi(_vt.Db);
            Tasit e004 = _vt.Tasit("SMT-E004");                                  // %8,5 batarya, Durum = Musait
            Assert.Equal(TasitDurumu.Musait, e004.Durum);

            Assert.Throws<AracMusaitDegilException>(() => servis.KiralamaKontrol(_vt.IlkKullanici(), e004));
        }

        [Fact]
        public void MusaitSayisi_TumRaporlardaAyni_KritikBataryaHaric()
        {
            var rapor = new RaporServisi(_vt.Db);
            List<Tasit> tasitlar = _vt.Db.TasitlariGetir();
            int beklenen = tasitlar.Count(t => t.MusaitMi);

            Assert.Equal(17, tasitlar.Count(t => t.Durum == TasitDurumu.Musait)); // eski (yanlış) sayım
            Assert.Equal(15, beklenen);                                          // E004 %8,5 ve S003 %12 hariç
            Assert.Equal(beklenen, rapor.Ozet().MusaitArac);
            Assert.Equal(beklenen, rapor.IstasyonDoluluk().AsEnumerable().Sum(r => r.Field<int>("Müsait")));
            Assert.Equal(beklenen, rapor.IstasyonGelirleri().Sum(g => g.MusaitArac));
        }

        [Fact]
        public void YolculukGecmisi_TurSutunuEBisikletGosterir()
        {
            var servis = new KiralamaServisi(_vt.Db);
            Kullanici uye = _vt.IlkKullanici();
            Istasyon kadikoy = _vt.Istasyon("Kadıköy İskele");
            servis.Kirala(uye, _vt.Tasit("SMT-E001"));
            servis.YolculukBitir(uye, kadikoy);

            DataTable gecmis = new RaporServisi(_vt.Db).YolculukGecmisi();

            Assert.Contains(gecmis.AsEnumerable(), r => (string)r["Tür"] == "E-Bisiklet");
            Assert.DoesNotContain(gecmis.AsEnumerable(), r => (string)r["Tür"] == "ElektrikliBisiklet");
        }
    }
}
