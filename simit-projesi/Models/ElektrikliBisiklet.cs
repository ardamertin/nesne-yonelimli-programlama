namespace SimitProjesi.Models
{
    public class ElektrikliBisiklet : Bisiklet
    {
        public static readonly Para AcilisUcreti = new(3.00m);
        public static new readonly Para DakikaUcreti = new(3.25m);
        public const double DakikaBasinaTuketim = 0.6;

        public ElektrikliBisiklet(string kod, double bataryaYuzdesi = 100, TasitDurumu durum = TasitDurumu.Musait, int? istasyonId = null)
            : base(kod, durum, istasyonId)
        {
            BataryaYuzdesi = bataryaYuzdesi;
        }

        public override string Tip => "ElektrikliBisiklet";
        public override bool BataryaVarMi => true;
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
