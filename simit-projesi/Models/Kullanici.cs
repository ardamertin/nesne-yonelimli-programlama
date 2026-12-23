using System.Text.RegularExpressions;

namespace SimitProjesi.Models
{
    public class Kullanici
    {
        private static readonly Regex EmailDeseni = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex TelefonDeseni = new(@"^0?5\d{9}$", RegexOptions.Compiled);

        public int Id { get; set; }
        public string Ad { get; }
        public string Soyad { get; }
        public string Email { get; }
        public string? Telefon { get; }
        public Para Bakiye { get; private set; }
        public DateTime KayitTarihi { get; }

        public string AdSoyad => $"{Ad} {Soyad}";

        // Overload 1: zorunlu alanlar
        public Kullanici(string ad, string soyad, string email)
            : this(0, ad, soyad, email, null, 0m, DateTime.Now)
        {
        }

        // Overload 2: telefon ile
        public Kullanici(string ad, string soyad, string email, string telefon)
            : this(0, ad, soyad, email, telefon, 0m, DateTime.Now)
        {
        }

        // Overload 3: başlangıç bakiyesi ile
        public Kullanici(string ad, string soyad, string email, string telefon, decimal bakiye)
            : this(0, ad, soyad, email, telefon, bakiye, DateTime.Now)
        {
        }

        // Overload 4: veritabanından okunan tam kayıt
        public Kullanici(int id, string ad, string soyad, string email, string? telefon, decimal bakiye, DateTime kayitTarihi)
        {
            if (id < 0)
                throw new ArgumentException("Kullanıcı Id negatif olamaz.", nameof(id));
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Ad boş olamaz.", nameof(ad));
            if (string.IsNullOrWhiteSpace(soyad))
                throw new ArgumentException("Soyad boş olamaz.", nameof(soyad));
            if (string.IsNullOrWhiteSpace(email) || !EmailDeseni.IsMatch(email.Trim()))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.", nameof(email));
            if (!string.IsNullOrWhiteSpace(telefon) && !TelefonDeseni.IsMatch(telefon.Trim()))
                throw new ArgumentException("Telefon 05XXXXXXXXX formatında olmalıdır.", nameof(telefon));
            if (bakiye < 0)
                throw new ArgumentException("Bakiye negatif olamaz.", nameof(bakiye));

            Id = id;
            Ad = ad.Trim();
            Soyad = soyad.Trim();
            Email = email.Trim().ToLowerInvariant();
            Telefon = string.IsNullOrWhiteSpace(telefon) ? null : telefon.Trim();
            Bakiye = new Para(bakiye);
            KayitTarihi = kayitTarihi;
        }

        public void BakiyeYukle(Para miktar)
        {
            ArgumentNullException.ThrowIfNull(miktar);
            if (miktar.Tutar <= 0)
                throw new ArgumentException("Yüklenecek miktar pozitif olmalıdır.", nameof(miktar));
            Bakiye += miktar;
        }

        public void BakiyeDus(Para miktar)
        {
            ArgumentNullException.ThrowIfNull(miktar);
            if (miktar.Tutar < 0)
                throw new ArgumentException("Düşülecek miktar negatif olamaz.", nameof(miktar));
            if (miktar.Tutar > Bakiye.Tutar)
                throw new InvalidOperationException($"Yetersiz bakiye. Mevcut: {Bakiye}, Gerekli: {miktar}");
            Bakiye -= miktar;
        }

        public override string ToString() => $"{AdSoyad} <{Email}> - {Bakiye}";
    }
}
