using System;

namespace AracKiralamaOtomasyonu
{
    public class Kamyon : Arac
    {
        public double YukKapasitesi { get; set; }

        public Kamyon(string marka, string model, string renk, int uretimYili, decimal gunlukUcret,
            double yukKapasitesi)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.YukKapasitesi = yukKapasitesi;
        }

        public override string AracBilgiGetir()
        {
            return base.AracBilgiGetir() + $" - Yük Kapasitesi: {YukKapasitesi} ton";
        }
    }
}
