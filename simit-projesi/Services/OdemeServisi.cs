using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using SimitProjesi.Data;
using SimitProjesi.Models;

namespace SimitProjesi.Services
{
    /// <summary>Üyelik ve cüzdan işlemleri.</summary>
    public sealed class OdemeServisi
    {
        public static readonly Para TekSeferlikUstLimit = new(2000m);

        private readonly VeriTabani _db;

        public OdemeServisi(VeriTabani db) => _db = db;

        public List<Kullanici> Uyeler() => _db.KullanicilariGetir();

        public Kullanici UyeKaydet(string ad, string soyad, string email, string? telefon)
        {
            // Overload constructor seçimi + ArgumentException doğrulamaları Kullanici sınıfında.
            Kullanici yeni = string.IsNullOrWhiteSpace(telefon)
                ? new Kullanici(ad, soyad, email)
                : new Kullanici(ad, soyad, email, telefon);

            if (_db.KullaniciGetirEmail(yeni.Email) is not null)
                throw new ArgumentException("Bu e-posta adresiyle kayıtlı bir üye zaten var.", nameof(email));

            try
            {
                _db.KullaniciEkle(yeni);
            }
            catch (DbException ex) when (ex is SqlException { Number: 2627 or 2601 } or SqliteException { SqliteErrorCode: 19 })
            {
                throw new ArgumentException("Bu e-posta adresiyle kayıtlı bir üye zaten var.", nameof(email), ex);
            }
            return yeni;
        }

        public void BakiyeYukle(Kullanici kullanici, Para miktar)
        {
            ArgumentNullException.ThrowIfNull(kullanici);
            ArgumentNullException.ThrowIfNull(miktar);
            if (miktar.Tutar <= 0)
                throw new ArgumentException("Yüklenecek tutar pozitif olmalıdır.", nameof(miktar));
            if (miktar.Tutar > TekSeferlikUstLimit.Tutar)
                throw new ArgumentException($"Tek seferde en fazla {TekSeferlikUstLimit} yüklenebilir.", nameof(miktar));

            if (!_db.BakiyeArtir(kullanici.Id, miktar))
                throw new InvalidOperationException("Üye bulunamadı.");
            kullanici.BakiyeYukle(miktar);
        }

        public DataTable OdemeGecmisi(int kullaniciId) => _db.OdemeleriGetir(kullaniciId);
    }
}
