namespace WindowsFormsApp6
{
    public class Arac
    {
        public string marka, model, renk;
        public int uretimyili;

        public Arac(string marka, string model, string renk, int uretimyili)
        {
            this.marka = marka;
            this.model = model;
            this.renk = renk;
            this.uretimyili = uretimyili;
        }

        public string AracBilgiGetir()
        {
            return "Marka : " + marka + "\nModel : " + model + "\nRenk : " + renk + "\nÜretim Yılı : " + uretimyili;
        }
    }
}
