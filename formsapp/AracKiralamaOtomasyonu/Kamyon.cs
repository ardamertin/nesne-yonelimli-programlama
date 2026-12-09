namespace AracKiralamaOtomasyonu
{
    public class Kamyon : Arac
    {
        public double yukKapasitesi;

        public Kamyon(string marka, string model, string renk, int uretimYili, decimal gunlukUcret, double yukKapasitesi)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.yukKapasitesi = yukKapasitesi;
        }

        public override string AracBilgiGetir()
        {
            return $"{base.AracBilgiGetir()} - Yük Kapasitesi: {yukKapasitesi} ton";
        }
    }
}
