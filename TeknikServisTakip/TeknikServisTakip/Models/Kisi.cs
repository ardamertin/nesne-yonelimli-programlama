using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    // Musteri ve Personel sınıflarının ortak temel sınıfı
    public class Kisi
    {
        private int id;
        private string adSoyad = "";
        private string telefon = "";

        public Kisi()
        {
            Debug.WriteLine(GetType().Name + " nesnesi oluşturuldu.");
        }

        public Kisi(int id, string adSoyad, string telefon) : this()
        {
            Id = id;
            AdSoyad = adSoyad;
            Telefon = telefon;
        }

        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Id negatif olamaz.");
                id = value;
            }
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad soyad boş bırakılamaz.");

                string temiz = value.Trim();
                if (temiz.Length < 3 || temiz.Any(char.IsDigit))
                    throw new ArgumentException("Ad soyad en az 3 karakter olmalı ve rakam içermemelidir.");

                adSoyad = temiz;
            }
        }

        public string Telefon
        {
            get { return telefon; }
            set { telefon = TelefonuDuzenle(value); }
        }

        // Numarayı 0XXXXXXXXXX biçimine çevirir, uymuyorsa hata verir.
        private static string TelefonuDuzenle(string deger)
        {
            if (string.IsNullOrWhiteSpace(deger))
                throw new ArgumentException("Telefon boş bırakılamaz.");

            string numara = deger.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            if (numara.StartsWith("+90"))
                numara = "0" + numara.Substring(3);
            else if (numara.Length == 10 && numara[0] != '0')
                numara = "0" + numara;

            bool hepsiRakam = numara.All(char.IsAsciiDigit);
            if (!hepsiRakam || numara.Length != 11 || numara[0] != '0' || numara[1] == '0')
                throw new ArgumentException("Telefon geçersiz. Örnek: 0500 123 45 67");

            // 05555555555 gibi tek rakamın tekrarı olan numaralar anlamsızdır
            if (numara.Substring(1).Distinct().Count() == 1)
                throw new ArgumentException("Telefon aynı rakamın tekrarından oluşamaz.");

            return numara;
        }

        public virtual string BilgiGetir()
        {
            return AdSoyad + " - " + Telefon;
        }
    }
}
