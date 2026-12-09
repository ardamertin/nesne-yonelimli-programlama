namespace WindowsFormsApp6
{
    public class Otomobil : Arac
    {
        public int kapisayisi;
        public string yakıttürü;

        public Otomobil(string marka, string model, string renk, int uretimyili, int kapisayisi, string yakıttürü)
            : base(marka, model, renk, uretimyili)
        {
            this.kapisayisi = kapisayisi;
            this.yakıttürü = yakıttürü;
        }

        public string OtomobilBilgiGetir()
        {
            return AracBilgiGetir() + "\nKapı Sayısı : " + kapisayisi + "\nYakıt Türü : " + yakıttürü;
        }
    }
}
