namespace WindowsFormsApp5
{
    public class Ogrenci : Kisi
    {
        public string ogrenciNo;

        public override string BilgiGetir()
        {
            return base.BilgiGetir() + "\nOgrenci No: " + ogrenciNo;
        }
    }
}
