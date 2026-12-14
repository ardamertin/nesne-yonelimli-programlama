using SimitProjesi.Data;

namespace SimitProjesi.Services
{
    /// <summary>Formların kullandığı servislerin tek erişim noktası.</summary>
    public sealed class UygulamaServisleri
    {
        public UygulamaServisleri(VeritabaniHazirlikSonucu hazirlik)
        {
            ArgumentNullException.ThrowIfNull(hazirlik);
            Hazirlik = hazirlik;
            Db = hazirlik.Db;
            Oturum = new OturumServisi(Db);
            Kiralama = new KiralamaServisi(Db);
            Odeme = new OdemeServisi(Db);
            Rapor = new RaporServisi(Db);
        }

        public VeritabaniHazirlikSonucu Hazirlik { get; }
        public VeriTabani Db { get; }
        public OturumServisi Oturum { get; }
        public KiralamaServisi Kiralama { get; }
        public OdemeServisi Odeme { get; }
        public RaporServisi Rapor { get; }

        /// <summary>Üyelerin yüz kaydı (yalnızca %LOCALAPPDATA%\SimitProjesi\YuzVerisi).</summary>
        public YuzDeposu Yuz { get; } = new();

        /// <summary>Veri değiştiğinde (kiralama, bırakma, bakiye...) tüm ekranların tazelenmesi için.</summary>
        public event EventHandler? VeriDegisti;

        public void VeriDegistiBildir() => VeriDegisti?.Invoke(this, EventArgs.Empty);
    }
}
