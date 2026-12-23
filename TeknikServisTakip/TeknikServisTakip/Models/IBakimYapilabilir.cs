namespace TeknikServisTakip.Models
{
    // Bakımı yapılabilen her cihaz kendi bakım önerisini verir
    public interface IBakimYapilabilir
    {
        string BakimOnerisi();
    }
}
