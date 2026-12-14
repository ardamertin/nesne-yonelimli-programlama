using System.Globalization;

namespace SimitProjesi.Models
{
    /// <summary>Türk Lirası cinsinden para değer nesnesi (2 ondalık).</summary>
    public sealed class Para : IEquatable<Para>
    {
        public static readonly Para Sifir = new(0m);

        public decimal Tutar { get; }

        public Para(decimal tutar)
        {
            Tutar = Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
        }

        public static Para operator +(Para a, Para b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            return new Para(a.Tutar + b.Tutar);
        }

        public static Para operator -(Para a, Para b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            return new Para(a.Tutar - b.Tutar);
        }

        public static Para operator *(Para a, decimal carpan)
        {
            ArgumentNullException.ThrowIfNull(a);
            return new Para(a.Tutar * carpan);
        }

        public static Para operator *(decimal carpan, Para a) => a * carpan;

        /// <summary>Dakika ücreti × süre.</summary>
        public static Para operator *(Para dakikaUcreti, Sure sure)
        {
            ArgumentNullException.ThrowIfNull(dakikaUcreti);
            ArgumentNullException.ThrowIfNull(sure);
            return new Para(dakikaUcreti.Tutar * sure.Dakika);
        }

        public static bool operator ==(Para? a, Para? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Tutar == b.Tutar;
        }

        public static bool operator !=(Para? a, Para? b) => !(a == b);

        public bool Equals(Para? other) => this == other;
        public override bool Equals(object? obj) => obj is Para p && Equals(p);
        public override int GetHashCode() => Tutar.GetHashCode();

        public override string ToString() =>
            Tutar.ToString("N2", CultureInfo.GetCultureInfo("tr-TR")) + " TL";
    }
}
