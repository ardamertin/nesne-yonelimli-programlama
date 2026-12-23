namespace TeknikServisTakip.Models
{
    public class Personel : Kisi
    {
        private string personelNo = "";
        private string uzmanlik = "";

        public Personel() : base()
        {
        }

        public Personel(int id, string adSoyad, string telefon, string personelNo, string uzmanlik)
            : base(id, adSoyad, telefon)
        {
            PersonelNo = personelNo;
            Uzmanlik = uzmanlik;
        }

        public string PersonelNo
        {
            get { return personelNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Personel numarası boş bırakılamaz.");
                personelNo = value.Trim();
            }
        }

        public string Uzmanlik
        {
            get { return uzmanlik; }
            set { uzmanlik = (value ?? "").Trim(); }
        }

        public override string BilgiGetir()
        {
            return "Personel " + PersonelNo + ": " + base.BilgiGetir() + " - " + Uzmanlik;
        }

        public override string ToString()
        {
            return AdSoyad + " (" + Uzmanlik + ")";
        }
    }
}
