namespace SimitProjesi.Models
{
    /// <summary>Dakika cinsinden süre değer nesnesi.</summary>
    public sealed class Sure : IEquatable<Sure>
    {
        public int Dakika { get; }

        public Sure(int dakika)
        {
            if (dakika < 0)
                throw new ArgumentException("Süre negatif olamaz.", nameof(dakika));
            Dakika = dakika;
        }

        /// <summary>İki zaman arasındaki süreyi yukarı yuvarlayarak (en az 1 dk) hesaplar.</summary>
        public static Sure Arasinda(DateTime baslangic, DateTime bitis)
        {
            if (bitis < baslangic)
                throw new ArgumentException("Bitiş zamanı başlangıçtan önce olamaz.", nameof(bitis));
            int dk = (int)Math.Ceiling((bitis - baslangic).TotalMinutes);
            return new Sure(Math.Max(1, dk));
        }

        public static Sure operator +(Sure a, Sure b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            return new Sure(a.Dakika + b.Dakika);
        }

        public static Sure operator -(Sure a, Sure b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            if (b.Dakika > a.Dakika)
                throw new ArgumentException("Çıkarma sonucu süre negatif olamaz.");
            return new Sure(a.Dakika - b.Dakika);
        }

        public static bool operator <(Sure a, Sure b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            return a.Dakika < b.Dakika;
        }

        public static bool operator >(Sure a, Sure b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            return a.Dakika > b.Dakika;
        }

        public static bool operator ==(Sure? a, Sure? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Dakika == b.Dakika;
        }

        public static bool operator !=(Sure? a, Sure? b) => !(a == b);

        public bool Equals(Sure? other) => this == other;
        public override bool Equals(object? obj) => obj is Sure s && Equals(s);
        public override int GetHashCode() => Dakika.GetHashCode();

        public override string ToString()
        {
            int saat = Dakika / 60, dk = Dakika % 60;
            return saat > 0 ? $"{saat} sa {dk} dk" : $"{dk} dk";
        }
    }
}
