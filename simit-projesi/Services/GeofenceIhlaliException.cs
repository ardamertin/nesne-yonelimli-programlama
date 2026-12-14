namespace SimitProjesi.Services
{
    /// <summary>Yasaklı / park edilmez bölgede sürüş bitirilmeye çalışıldığında fırlatılır.</summary>
    public sealed class GeofenceIhlaliException : InvalidOperationException
    {
        public GeofenceIhlaliException(YasakliBolge bolge)
            : base($"⛔ \"{bolge.Ad}\" park edilmez / yasaklı bölgedir.\nSürüşü bitirmek için aracı bölge dışına çıkarın.")
        {
            Bolge = bolge;
        }

        public YasakliBolge Bolge { get; }
    }
}
