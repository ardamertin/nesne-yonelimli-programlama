namespace TeknikServisTakip.Models
{
    public class Bilgisayar : Cihaz, IBakimYapilabilir
    {
        private int ram;
        private string islemci = "";

        public Bilgisayar() : base()
        {
        }

        public Bilgisayar(int id, string marka, string model, string seriNo, int ram, string islemci)
            : base(id, marka, model, seriNo)
        {
            Ram = ram;
            Islemci = islemci;
        }

        // GB cinsinden
        public int Ram
        {
            get { return ram; }
            set
            {
                if (value <= 0 || value > 1024)
                    throw new ArgumentException("Bilgisayar için RAM zorunludur ve 1-1024 GB arasında olmalıdır.");
                ram = value;
            }
        }

        public string Islemci
        {
            get { return islemci; }
            set { islemci = (value ?? "").Trim(); }
        }

        public override CihazTuru Tur
        {
            get { return CihazTuru.Bilgisayar; }
        }

        public override string EkBilgi
        {
            get { return Ram + ";" + Islemci; }
        }

        public override string BilgiGetir()
        {
            string bilgi = "Bilgisayar: " + base.BilgiGetir() + ", " + Ram + " GB RAM";
            if (Islemci != "")
                bilgi += ", " + Islemci;
            return bilgi;
        }

        public string BakimOnerisi()
        {
            if (Ram < 8)
                return "Fan temizliği yapılmalı, RAM yükseltmesi önerilmeli.";
            return "Fan temizliği yapılmalı, termal macun kontrol edilmeli.";
        }
    }
}
