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
    /// Kural: son <see cref="PencereBoyutu"/> karenin en az <see cref="GerekliEslesme"/> tanesi
    /// eşleşirse onay (art arda olması gerekmez).
    /// </summary>
    public sealed class YuzDogrulayici
    {
        /// <summary>LBPH mesafe eşiği: bu değer ve altı "aynı kişi" sayılır.</summary>
        public const double GuvenEsigi = 80.0;

        /// <summary>Kararın baktığı son kare sayısı (kayan pencere).</summary>
        public const int PencereBoyutu = 15;

        /// <summary>Penceredeki karelerden en az bu kadarı eşleşirse onay.</summary>
        public const int GerekliEslesme = 8;

        /// <summary>Bu kadar kare işlendiği hâlde onay çıkmazsa doğrulama reddedilir.</summary>
        public const int RedKareSayisi = 3 * PencereBoyutu;

        private readonly int _beklenenEtiket;
        private readonly Queue<bool> _pencere = new();

        public YuzDogrulayici(int beklenenEtiket)
        {
            if (beklenenEtiket <= 0)
                throw new ArgumentException("Beklenen etiket (kullanıcı Id) pozitif olmalıdır.", nameof(beklenenEtiket));
            _beklenenEtiket = beklenenEtiket;
        }

        /// <summary>Penceredeki (son <see cref="PencereBoyutu"/> karedeki) eşleşen kare sayısı.</summary>
        public int PenceredekiEslesme { get; private set; }

        /// <summary>Toplam işlenen kare sayısı.</summary>
        public int IslenenKare { get; private set; }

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

            bool eslesti = Eslesir(_beklenenEtiket, etiket, mesafe);
            _pencere.Enqueue(eslesti);
            if (eslesti) PenceredekiEslesme++;
            if (_pencere.Count > PencereBoyutu && _pencere.Dequeue())
                PenceredekiEslesme--;
            IslenenKare++;

            if (PenceredekiEslesme >= GerekliEslesme)
                Karar = YuzKarari.Onaylandi;
            else if (IslenenKare >= RedKareSayisi)
                Karar = YuzKarari.Reddedildi;
            return Karar;
        }

        public void Sifirla()
        {
            _pencere.Clear();
            PenceredekiEslesme = 0;
            IslenenKare = 0;
            Karar = YuzKarari.Bekleniyor;
        }
    }
}
