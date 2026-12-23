namespace SimitProjesi.Models
{
    public class Bisiklet : Tasit
    {
        public static readonly Para DakikaUcreti = new(2.50m);

        public Bisiklet(string kod, TasitDurumu durum = TasitDurumu.Musait, int? istasyonId = null)
            : base(kod, 0, durum, istasyonId)
        {
        }

        public override string Tip => "Bisiklet";
        public override bool BataryaVarMi => false;
        public override Para TabanDakikaUcreti => DakikaUcreti;

        public override Para DakikaUcretiHesapla(Sure sure)
        {
            ArgumentNullException.ThrowIfNull(sure);
            return Tarife.Uygula(DakikaUcreti * sure);
        }

        public override double BataryaTuketimi(Sure sure) => 0;
    }
}
