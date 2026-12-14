namespace SimitProjesi.Data
{
    /// <summary>Veritabanında bitiş zamanı boş olan (devam eden) yolculuk satırı.</summary>
    public sealed record AktifYolculukKaydi(int YolculukId, int TasitId, int BaslangicIstasyonId, DateTime BaslangicZamani);
}
