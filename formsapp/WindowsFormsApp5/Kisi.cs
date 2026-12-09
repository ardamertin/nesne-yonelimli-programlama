namespace WindowsFormsApp5
{
    public class Kisi
    {
        public string ad;
        public string soyad;

        public virtual string BilgiGetir()
        {
            return "Ad: " + ad + "\nSoyad: " + soyad;
        }
    }
}
