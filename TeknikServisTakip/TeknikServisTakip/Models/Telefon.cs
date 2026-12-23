namespace TeknikServisTakip.Models
{
    // Tabletler de işletim sistemi bilgisiyle bu türde kaydedilir
    public class Telefon : Cihaz, IBakimYapilabilir
    {
        private string isletimSistemi = "";

        public Telefon() : base()
        {
        }

        public Telefon(int id, string marka, string model, string seriNo, string isletimSistemi)
            : base(id, marka, model, seriNo)
        {
            IsletimSistemi = isletimSistemi;
        }

        public string IsletimSistemi
        {
            get { return isletimSistemi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telefon için işletim sistemi zorunludur.");
                isletimSistemi = value.Trim();
            }
        }

        public override CihazTuru Tur
        {
            get { return CihazTuru.Telefon; }
        }

        public override string EkBilgi
        {
            get { return IsletimSistemi; }
        }

        public override string BilgiGetir()
        {
            return "Telefon: " + base.BilgiGetir() + ", " + IsletimSistemi;
        }

        public string BakimOnerisi()
        {
            return "Pil sağlığı ve şarj soketi kontrol edilmeli.";
        }
    }
}
