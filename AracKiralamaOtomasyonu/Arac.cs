using System;

namespace AracKiralamaOtomasyonu
{
    public class Arac
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public string Renk { get; set; }
        public int UretimYili { get; set; }
        public decimal GunlukUcret { get; set; }

        public Arac(string marka, string model, string renk, int uretimYili, decimal gunlukUcret)
        {
            this.Marka = marka;
            this.Model = model;
            this.Renk = renk;
            this.UretimYili = uretimYili;
            this.GunlukUcret = gunlukUcret;
        }

        public virtual string AracBilgiGetir()
        {
            return $"{Marka} {Model} ({UretimYili}) - {Renk} - Günlük Ücret: {GunlukUcret} TL";
        }
    }
}
