using Microsoft.Data.Sqlite;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmMusteri : Form
    {
        private readonly MusteriDeposu musteriDeposu = new MusteriDeposu();
        private readonly CihazDeposu cihazDeposu = new CihazDeposu();

        public FrmMusteri()
        {
            InitializeComponent();
        }

        private void FrmMusteri_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvMusteriler.Rows.Clear();
                foreach (Musteri musteri in musteriDeposu.Listele())
                {
                    dgvMusteriler.Rows.Add(musteri.Id, musteri.AdSoyad, musteri.Telefon,
                        musteri.Eposta, musteri.Adres);
                }
            }
            catch (SqliteException hata)
            {
                Mesaj.Hata("Müşteriler listelenemedi.", hata);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                Musteri musteri = new Musteri(0, txtAdSoyad.Text, txtTelefon.Text,
                    txtEposta.Text, txtAdres.Text);
                musteriDeposu.Ekle(musteri);

                Temizle();
                Listele();
                Mesaj.Bilgi("Müşteri kaydedildi.");
            }
            catch (ArgumentException hata)
            {
                Mesaj.Uyari(hata.Message);
            }
            catch (SqliteException hata)
            {
                Mesaj.Hata("Müşteri kaydedilemedi.", hata);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            txtAdSoyad.Focus();
        }

        private void dgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            lstCihazlar.Items.Clear();
            if (dgvMusteriler.SelectedRows.Count == 0)
                return;

            try
            {
                int musteriId = Convert.ToInt32(dgvMusteriler.SelectedRows[0].Cells["colId"].Value);
                List<Cihaz> cihazlar = cihazDeposu.MusterininCihazlari(musteriId);

                // Polimorfizm: her nesne kendi sınıfındaki BilgiGetir metodunu çalıştırır
                foreach (Cihaz cihaz in cihazlar)
                    lstCihazlar.Items.Add(cihaz.BilgiGetir());

                if (cihazlar.Count == 0)
                    lstCihazlar.Items.Add("Bu müşterinin kayıtlı cihazı yok.");
            }
            catch (SqliteException hata)
            {
                Mesaj.Hata("Cihazlar listelenemedi.", hata);
            }
        }
    }
}
