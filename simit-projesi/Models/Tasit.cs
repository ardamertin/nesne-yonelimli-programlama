namespace SimitProjesi.Models
{
    public enum TasitDurumu
    {
        Musait,
        Kullanimda,
        Bakimda
    }

    /// <summary>Tüm taşıtların temel sınıfı.</summary>
    public abstract class Tasit
    {
        public const double MinimumKiralamaBataryasi = 15.0;

        private double _bataryaYuzdesi;

        public int Id { get; set; }
        public string Kod { get; }
        public TasitDurumu Durum { get; set; }
        public int? IstasyonId { get; set; }

        public abstract string Tip { get; }

        /// <summary>
        /// Kullanıcıya gösterilen tür adı — tek kaynak. <see cref="Tip"/> (DB değeri) değişmez,
        /// yalnızca gösterimde çevrilir: "ElektrikliBisiklet" → "E-Bisiklet".
        /// </summary>
        public static string GorunenAd(string tip) => tip switch
        {
            "Bisiklet" => "Bisiklet",
            "Scooter" => "Scooter",
            "ElektrikliBisiklet" => "E-Bisiklet",
            _ => tip
        };

        public string TurAdi => GorunenAd(Tip);
        public virtual bool BataryaVarMi => true;

        public double BataryaYuzdesi
        {
            get => _bataryaYuzdesi;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Batarya yüzdesi 0-100 arasında olmalıdır.", nameof(value));
                _bataryaYuzdesi = value;
            }
        }

        protected Tasit(string kod, double bataryaYuzdesi = 100, TasitDurumu durum = TasitDurumu.Musait, int? istasyonId = null)
        {
            if (string.IsNullOrWhiteSpace(kod))
                throw new ArgumentException("Taşıt kodu boş olamaz.", nameof(kod));
            Kod = kod.Trim();
            BataryaYuzdesi = bataryaYuzdesi;
            Durum = durum;
            IstasyonId = istasyonId;
        }

        /// <summary>Tarifesiz (Normal 1.0x) dakika ücreti. Varsayılan: 3,00 TL/dk.</summary>
        public virtual Para TabanDakikaUcreti => new(3.00m);

        /// <summary>Tarifesiz (Normal 1.0x) açılış ücreti. Varsayılan: 0 TL.</summary>
        public virtual Para TabanAcilisUcreti => Para.Sifir;

        /// <summary>Verilen süre için toplam ücreti hesaplar. Varsayılan: 3,00 TL/dk.</summary>
        public virtual Para DakikaUcretiHesapla(Sure sure)
        {
            ArgumentNullException.ThrowIfNull(sure);
            return Tarife.Uygula(TabanDakikaUcreti * sure);
        }

        /// <summary>Verilen sürede tüketilecek batarya yüzdesi. Varsayılan: %0,5/dk.</summary>
        public virtual double BataryaTuketimi(Sure sure)
        {
            ArgumentNullException.ThrowIfNull(sure);
            return 0.5 * sure.Dakika;
        }

        /// <summary>
        /// "Müsait" tanımının TEK kaynağı: durumu Müsait ve (bataryasızsa ya da) bataryası
        /// %15 kiralama eşiğinin üstünde, yani şu an kiralanabilir. Tüm sayaçlar bunu kullanır.
        /// </summary>
        public virtual bool MusaitMi =>
            Durum == TasitDurumu.Musait &&
            (!BataryaVarMi || BataryaYuzdesi >= MinimumKiralamaBataryasi);

        /// <summary>Yolculuk sonunda bataryayı düşer (0'ın altına inmez).</summary>
        public void BataryaDus(Sure sure)
        {
            if (!BataryaVarMi) return;
            BataryaYuzdesi = Math.Max(0, Math.Round(BataryaYuzdesi - BataryaTuketimi(sure), 2));
        }

        public override string ToString() =>
            BataryaVarMi ? $"{Kod} ({TurAdi}) - %{BataryaYuzdesi:0} - {Durum}" : $"{Kod} ({TurAdi}) - {Durum}";
    }
}
