using System;

namespace AracKiralamaOtomasyonu
{
    public class Otomobil : Arac
    {
        public int KapiSayisi { get; set; }
        public string YakitTuru { get; set; }
        public string VitesTuru { get; set; }

        public Otomobil(string marka, string model, string renk, int uretimYili, decimal gunlukUcret,
            int kapiSayisi, string yakitTuru, string vitesTuru)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.KapiSayisi = kapiSayisi;
            this.YakitTuru = yakitTuru;
            this.VitesTuru = vitesTuru;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            decimal tutar = GunlukUcret * gun;

            if (YakitTuru == "Elektrik")
            {
                tutar -= tutar * 0.05m;
            }

            if (gun >= 7)
            {
                tutar -= tutar * 0.10m;
            }

            return tutar;
        }

        public override string AracBilgiGetir()
        {
            return base.AracBilgiGetir() + $" - Kapı: {KapiSayisi} - Yakıt: {YakitTuru} - Vites: {VitesTuru}";
        }
    }
}
