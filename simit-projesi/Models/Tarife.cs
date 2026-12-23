namespace SimitProjesi.Models
{
    public enum TarifeModu
    {
        Normal,
        YagmurluYogunSaat,
        GeceIndirimi
    }

    /// <summary>
    /// Dinamik fiyatlandırma. Tüm <see cref="Tasit.DakikaUcretiHesapla"/> override'ları sonucu
    /// <see cref="Carpan"/> ile çarpar (Normal 1.0x, Yağmurlu &amp; Yoğun Saat 1.5x, Gece İndirimi 0.8x).
    /// </summary>
    public static class Tarife
    {
        private static TarifeModu _mod = TarifeModu.Normal;

        public static TarifeModu Mod
        {
            get => _mod;
            set
            {
                if (_mod == value) return;
                _mod = value;
                Degisti?.Invoke(null, EventArgs.Empty);
            }
        }

        public static decimal Carpan => CarpanGetir(_mod);

        public static decimal CarpanGetir(TarifeModu mod) => mod switch
        {
            TarifeModu.YagmurluYogunSaat => 1.5m,
            TarifeModu.GeceIndirimi => 0.8m,
            _ => 1.0m
        };

        public static string Ad(TarifeModu mod) => mod switch
        {
            TarifeModu.YagmurluYogunSaat => "Yağmurlu & Yoğun Saat",
            TarifeModu.GeceIndirimi => "Gece İndirimi",
            _ => "Normal Tarife"
        };

        public static event EventHandler? Degisti;

        /// <summary>Taban ücrete aktif tarife çarpanını uygular.</summary>
        public static Para Uygula(Para tabanUcret)
        {
            ArgumentNullException.ThrowIfNull(tabanUcret);
            return tabanUcret * Carpan;
        }
    }
}
