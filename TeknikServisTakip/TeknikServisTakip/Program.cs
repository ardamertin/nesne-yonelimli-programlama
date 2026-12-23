using System.Globalization;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Forms;

namespace TeknikServisTakip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Ücret ve tarih her bilgisayarda Türkçe biçimde görünsün (1250,50 - 23.12.2026)
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            ApplicationConfiguration.Initialize();

            try
            {
                Veritabani.TablolariOlustur();
                OrnekVeri.BossaEkle();
            }
            catch (Exception hata)
            {
                Mesaj.Hata("Veritabanı açılamadı, uygulama kapatılacak.", hata);
                return;
            }

            Application.Run(new FrmAna());
        }
    }
}
