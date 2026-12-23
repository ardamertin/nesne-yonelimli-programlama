using System.Data.Common;
using SimitProjesi.Forms;
using SimitProjesi.Services;

namespace SimitProjesi
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            VeritabaniHazirlikSonucu hazirlik;
            try
            {
                // SQL Server / LocalDB varsa onu, yoksa sessizce uygulama yanındaki simit_local.db (SQLite) kullanılır.
                hazirlik = VeritabaniKurulumServisi.Hazirla();
            }
            catch (Exception ex) when (ex is DbException or IOException or InvalidOperationException
                                           or ArgumentException or UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Veritabanı hazırlanamadı.\n\n" + ex.Message,
                    "Simit • Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new AnaForm(new UygulamaServisleri(hazirlik)));
        }
    }
}
