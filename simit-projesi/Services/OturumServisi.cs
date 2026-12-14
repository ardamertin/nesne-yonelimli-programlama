using SimitProjesi.Data;
using SimitProjesi.Models;

namespace SimitProjesi.Services
{
    /// <summary>Uygulamada seçili (giriş yapmış) üyeyi tutar.</summary>
    public sealed class OturumServisi
    {
        private readonly VeriTabani _db;

        public OturumServisi(VeriTabani db) => _db = db;

        public Kullanici? AktifKullanici { get; private set; }

        public event EventHandler? Degisti;

        public void Sec(Kullanici? kullanici)
        {
            AktifKullanici = kullanici;
            Degisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Aktif üyeyi veritabanından tazeler (bakiye değişimleri için).</summary>
        public void Yenile()
        {
            if (AktifKullanici is null) return;
            AktifKullanici = _db.KullaniciGetir(AktifKullanici.Id);
            Degisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Hiç üye seçilmemişse ilk üyeyi seçer.</summary>
        public void VarsayilaniSec()
        {
            if (AktifKullanici is not null) return;
            Sec(_db.KullanicilariGetir().FirstOrDefault());
        }
    }
}
