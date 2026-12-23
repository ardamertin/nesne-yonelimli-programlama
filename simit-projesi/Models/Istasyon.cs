namespace SimitProjesi.Models
{
    public class Istasyon
    {
        public int Id { get; set; }
        public string Ad { get; }
        public string? Adres { get; }
        public decimal Enlem { get; }
        public decimal Boylam { get; }
        public int Kapasite { get; }
        public List<Tasit> Tasitlar { get; } = new();

        public Istasyon(string ad, decimal enlem, decimal boylam, int kapasite)
            : this(0, ad, null, enlem, boylam, kapasite)
        {
        }

        public Istasyon(int id, string ad, string? adres, decimal enlem, decimal boylam, int kapasite)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("İstasyon adı boş olamaz.", nameof(ad));
            if (enlem < -90 || enlem > 90)
                throw new ArgumentException("Enlem -90 ile 90 arasında olmalıdır.", nameof(enlem));
            if (boylam < -180 || boylam > 180)
                throw new ArgumentException("Boylam -180 ile 180 arasında olmalıdır.", nameof(boylam));
            if (kapasite <= 0)
                throw new ArgumentException("Kapasite pozitif olmalıdır.", nameof(kapasite));

            Id = id;
            Ad = ad.Trim();
            Adres = adres;
            Enlem = enlem;
            Boylam = boylam;
            Kapasite = kapasite;
        }

        public bool DoluMu => Tasitlar.Count >= Kapasite;
        public int MusaitTasitSayisi => Tasitlar.Count(t => t.MusaitMi);

        public override string ToString() => $"{Ad} ({MusaitTasitSayisi}/{Kapasite})";
    }
}
