using SimitProjesi.Models;

namespace SimitProjesi.Services
{
    /// <summary>Haritada yarı saydam kırmızı poligon olarak gösterilen "Park Edilmez / Yasaklı Bölge".</summary>
    public sealed class YasakliBolge
    {
        public YasakliBolge(string ad, string aciklama, params (double Enlem, double Boylam)[] noktalar)
        {
            if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Bölge adı boş olamaz.", nameof(ad));
            if (noktalar is null || noktalar.Length < 3) throw new ArgumentException("Poligon en az 3 nokta içermelidir.", nameof(noktalar));
            Ad = ad;
            Aciklama = aciklama;
            Noktalar = noktalar;
        }

        public string Ad { get; }
        public string Aciklama { get; }
        public IReadOnlyList<(double Enlem, double Boylam)> Noktalar { get; }

        /// <summary>Işın atma (ray casting) ile nokta-poligon içinde mi testi.</summary>
        public bool Icerir(double enlem, double boylam)
        {
            bool icinde = false;
            for (int i = 0, j = Noktalar.Count - 1; i < Noktalar.Count; j = i++)
            {
                var (yi, xi) = Noktalar[i];
                var (yj, xj) = Noktalar[j];
                if ((yi > enlem) != (yj > enlem) && boylam < (xj - xi) * (enlem - yi) / (yj - yi) + xi)
                    icinde = !icinde;
            }
            return icinde;
        }
    }

    /// <summary>Anlık sürüş konumu (harita simülasyonundan).</summary>
    public sealed record SurusKonumu(double Enlem, double Boylam, double HizKmh, double MesafeMetre);

    /// <summary>
    /// Geofencing: tarihi meydan içleri ve sahil yürüyüş yolları park edilmez / sürüş bitirilemez bölgelerdir.
    /// Bölgeler istasyonların hemen yanında tanımlıdır; istasyon noktalarının kendisi bölge dışındadır.
    /// </summary>
    public static class GeofenceServisi
    {
        public static IReadOnlyList<YasakliBolge> Bolgeler { get; } = new[]
        {
            new YasakliBolge("Taksim Meydanı (tarihi meydan içi)", "Cumhuriyet Anıtı çevresi • yaya meydanı",
                (41.03845, 28.98530), (41.03865, 28.98700), (41.03735, 28.98735), (41.03712, 28.98560)),
            new YasakliBolge("Kadıköy Sahil Yürüyüş Yolu", "Rıhtım – Moda sahil yaya yolu",
                (40.99000, 29.02250), (40.99020, 29.02400), (40.98700, 29.02550), (40.98620, 29.02420)),
            new YasakliBolge("Üsküdar Mihrimah Sultan Meydanı", "Tarihi cami avlusu ve meydan",
                (41.02680, 29.01400), (41.02720, 29.01580), (41.02620, 29.01630), (41.02600, 29.01460)),
            new YasakliBolge("Beşiktaş Sahil Yürüyüş Yolu", "Barbaros İskelesi – Çırağan sahil yaya yolu",
                (41.04180, 29.00800), (41.04220, 29.00950), (41.04050, 29.01080), (41.04000, 29.00940)),
            new YasakliBolge("Maltepe Sahil Parkı Yürüyüş Yolu", "Dragos – Maltepe sahil yaya yolu",
                (40.91880, 29.12900), (40.91900, 29.13300), (40.91750, 29.13450), (40.91700, 29.13000))
        };

        public static YasakliBolge? Bul(double enlem, double boylam) =>
            Bolgeler.FirstOrDefault(b => b.Icerir(enlem, boylam));

        /// <summary>İki nokta arası mesafe (metre, haversine).</summary>
        public static double MesafeMetre(double enlem1, double boylam1, double enlem2, double boylam2)
        {
            const double R = 6_371_000;
            double r(double d) => d * Math.PI / 180;
            double dEnlem = r(enlem2 - enlem1), dBoylam = r(boylam2 - boylam1);
            double a = Math.Sin(dEnlem / 2) * Math.Sin(dEnlem / 2) +
                       Math.Cos(r(enlem1)) * Math.Cos(r(enlem2)) * Math.Sin(dBoylam / 2) * Math.Sin(dBoylam / 2);
            return 2 * R * Math.Asin(Math.Sqrt(a));
        }

        public static Istasyon? EnYakinIstasyon(IEnumerable<Istasyon> istasyonlar, double enlem, double boylam) =>
            istasyonlar.OrderBy(i => MesafeMetre(enlem, boylam, (double)i.Enlem, (double)i.Boylam)).FirstOrDefault();

        /// <summary>Haritaya gönderilecek JSON dostu biçim.</summary>
        public static object HaritaVerisi() => Bolgeler.Select(b => new
        {
            ad = b.Ad,
            aciklama = b.Aciklama,
            noktalar = b.Noktalar.Select(n => new[] { n.Enlem, n.Boylam })
        }).ToArray();
    }
}
