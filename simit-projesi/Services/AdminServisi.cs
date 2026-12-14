using System.Security.Cryptography;
using System.Text;

namespace SimitProjesi.Services
{
    /// <summary>Filo Yönetimi (admin) paneli girişi. Şifre düz metin tutulmaz; SHA-256 özeti karşılaştırılır.</summary>
    public sealed class AdminServisi
    {
        // SHA-256("admin123")
        private static readonly byte[] SifreOzeti = Convert.FromHexString("240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9");

        public bool GirisYapildi { get; private set; }

        public bool GirisYap(string? sifre)
        {
            byte[] ozet = SHA256.HashData(Encoding.UTF8.GetBytes(sifre ?? string.Empty));
            GirisYapildi = CryptographicOperations.FixedTimeEquals(ozet, SifreOzeti);
            return GirisYapildi;
        }

        public void CikisYap() => GirisYapildi = false;
    }
}
