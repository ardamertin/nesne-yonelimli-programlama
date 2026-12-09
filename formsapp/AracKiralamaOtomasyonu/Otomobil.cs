namespace AracKiralamaOtomasyonu
{
    public class Otomobil : Arac
    {
        public int kapiSayisi;
        public string yakitTuru;
        public string vitesTuru;

        public Otomobil(string marka, string model, string renk, int uretimYili, decimal gunlukUcret,
            int kapiSayisi, string yakitTuru, string vitesTuru)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.kapiSayisi = kapiSayisi;
            this.yakitTuru = yakitTuru;
            this.vitesTuru = vitesTuru;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            decimal toplam = gunlukUcret * gun;

            if (yakitTuru == "Elektrik")
            {
                toplam -= toplam * 0.05m;
            }

            if (gun >= 7)
            {
                toplam -= toplam * 0.10m;
            }

            return toplam;
        }

        public override string AracBilgiGetir()
        {
            return $"{base.AracBilgiGetir()} - {kapiSayisi} Kapı - {yakitTuru} - {vitesTuru}";
        }
    }
}
