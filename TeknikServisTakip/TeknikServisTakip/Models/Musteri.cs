namespace TeknikServisTakip.Models
{
    public class Musteri : Kisi
    {
        private string eposta = "";
        private string adres = "";

        public Musteri() : base()
        {
        }

        public Musteri(int id, string adSoyad, string telefon, string eposta, string adres)
            : base(id, adSoyad, telefon)
        {
            Eposta = eposta;
            Adres = adres;
        }

        // E-posta zorunlu değil ama yazıldıysa düzgün olmalı
        public string Eposta
        {
            get { return eposta; }
            set
            {
                string temiz = (value ?? "").Trim();
                if (temiz != "")
                {
                    int et = temiz.IndexOf('@');
                    int nokta = temiz.LastIndexOf('.');
                    bool gecerli = et > 0 && et == temiz.LastIndexOf('@')
                        && nokta > et + 1 && nokta < temiz.Length - 1
                        && !temiz.Contains(' ');
                    if (!gecerli)
                        throw new ArgumentException("E-posta geçersiz. Örnek: ad@example.com");
                }
                eposta = temiz;
            }
        }

        public string Adres
        {
            get { return adres; }
            set { adres = (value ?? "").Trim(); }
        }

        public override string BilgiGetir()
        {
            return "Müşteri: " + base.BilgiGetir();
        }

        // ComboBox içinde görünen yazı
        public override string ToString()
        {
            return AdSoyad + " (" + Telefon + ")";
        }
    }
}
