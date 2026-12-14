namespace SimitProjesi.Services
{
    public enum YuzKarari
    {
        Bekleniyor,
        Onaylandi,
        Reddedildi
    }

    /// <summary>
    /// Face ID eşleşme kararı (kamera ve OpenCV gerektirmez; birim testi yapılabilir).
    /// LBPH tanıyıcısı her kare için bir etiket ve bir "güven" değeri döndürür. Bu değer bir
    /// mesafedir: KÜÇÜK değer = kayıtlı yüze DAHA BENZER. Eşik yalnızca burada tanımlanır.
    /// </summary>
    public sealed class YuzDogrulayici
    {
        /// <summary>LBPH mesafe eşiği: bu değer ve altı "aynı kişi" sayılır.</summary>
        public const double GuvenEsigi = 70.0;

        /// <summary>Onay için gereken art arda eşleşen kare sayısı.</summary>
        public const int GerekliArdisikEslesme = 8;

        /// <summary>Bu kadar eşleşmeyen kare görülünce doğrulama reddedilir.</summary>
        public const int RedSiniri = 15;

        private readonly int _beklenenEtiket;

        public YuzDogrulayici(int beklenenEtiket)
        {
            if (beklenenEtiket <= 0)
                throw new ArgumentException("Beklenen etiket (kullanıcı Id) pozitif olmalıdır.", nameof(beklenenEtiket));
            _beklenenEtiket = beklenenEtiket;
        }

        public int ArdisikEslesme { get; private set; }
        public int EslesmeyenKare { get; private set; }
        public YuzKarari Karar { get; private set; } = YuzKarari.Bekleniyor;

        /// <summary>Tek bir karenin tahmini eşik altında ve doğru kişiye mi ait?</summary>
        public static bool Eslesir(int beklenenEtiket, int etiket, double mesafe) =>
            etiket == beklenenEtiket &&
            double.IsFinite(mesafe) &&
            mesafe >= 0 &&
            mesafe <= GuvenEsigi;

        /// <summary>Tek yüz içeren bir karenin tahminini işler ve güncel kararı döndürür.</summary>
        public YuzKarari KareIsle(int etiket, double mesafe)
        {
            if (Karar != YuzKarari.Bekleniyor) return Karar;

            if (Eslesir(_beklenenEtiket, etiket, mesafe))
            {
                ArdisikEslesme++;
                if (ArdisikEslesme >= GerekliArdisikEslesme)
                    Karar = YuzKarari.Onaylandi;
            }
            else
            {
                ArdisikEslesme = 0;
                EslesmeyenKare++;
                if (EslesmeyenKare >= RedSiniri)
                    Karar = YuzKarari.Reddedildi;
            }
            return Karar;
        }

        public void Sifirla()
        {
            ArdisikEslesme = 0;
            EslesmeyenKare = 0;
            Karar = YuzKarari.Bekleniyor;
        }
    }
}
