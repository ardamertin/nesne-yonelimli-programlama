namespace SimitProjesi.Models
{
    public class Scooter : Tasit
    {
        public static readonly Para AcilisUcreti = new(5.00m);
        public static readonly Para DakikaUcreti = new(4.00m);
        public const double DakikaBasinaTuketim = 1.0;

        public Scooter(string kod, double bataryaYuzdesi = 100, TasitDurumu durum = TasitDurumu.Musait, int? istasyonId = null)
            : base(kod, bataryaYuzdesi, durum, istasyonId)
        {
        }

        public override string Tip => "Scooter";
        public override Para TabanDakikaUcreti => DakikaUcreti;
        public override Para TabanAcilisUcreti => AcilisUcreti;

        public override Para DakikaUcretiHesapla(Sure sure)
        {
            ArgumentNullException.ThrowIfNull(sure);
            return Tarife.Uygula(AcilisUcreti + DakikaUcreti * sure);
        }

        public override double BataryaTuketimi(Sure sure)
        {
            ArgumentNullException.ThrowIfNull(sure);
            return DakikaBasinaTuketim * sure.Dakika;
        }
    }
}
