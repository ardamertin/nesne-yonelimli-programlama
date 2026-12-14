namespace SimitProjesi.Models
{
    /// <summary>Kiralanmak istenen taşıt müsait olmadığında fırlatılır.</summary>
    public class AracMusaitDegilException : Exception
    {
        public string? TasitKodu { get; }
        public TasitDurumu? Durum { get; }

        public AracMusaitDegilException()
            : base("Seçilen araç şu anda müsait değil.")
        {
        }

        public AracMusaitDegilException(string message)
            : base(message)
        {
        }

        public AracMusaitDegilException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public AracMusaitDegilException(Tasit tasit)
            : base(MesajOlustur(tasit))
        {
            TasitKodu = tasit.Kod;
            Durum = tasit.Durum;
        }

        private static string MesajOlustur(Tasit tasit)
        {
            ArgumentNullException.ThrowIfNull(tasit);
            if (tasit.Durum != TasitDurumu.Musait)
                return $"{tasit.Kod} kodlu araç müsait değil (Durum: {tasit.Durum}).";
            return $"{tasit.Kod} kodlu aracın bataryası yetersiz (%{tasit.BataryaYuzdesi:0}). " +
                   $"En az %{Tasit.MinimumKiralamaBataryasi:0} gereklidir.";
        }
    }
}
