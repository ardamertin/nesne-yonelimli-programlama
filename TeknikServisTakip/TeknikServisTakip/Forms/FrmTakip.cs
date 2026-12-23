using Microsoft.Data.Sqlite;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmTakip : Form
    {
        private readonly IsEmriDeposu isEmriDeposu = new IsEmriDeposu();
        private List<IsEmri> isEmirleri = new List<IsEmri>();

        public FrmTakip()
        {
            InitializeComponent();
        }

        private void FrmTakip_Load(object sender, EventArgs e)
        {
            cmbDurumFiltre.Items.Add("Tümü");
            foreach (IsEmriDurumu durum in Enum.GetValues<IsEmriDurumu>())
            {
                cmbDurumFiltre.Items.Add(DurumMetni.Getir(durum));
                cmbYeniDurum.Items.Add(DurumMetni.Getir(durum));
            }

            Yenile();
            cmbDurumFiltre.SelectedIndex = 0;
        }

        private void Yenile()
        {
            try
            {
                isEmirleri = isEmriDeposu.Listele();
            }
            catch (SqliteException hata)
            {
                Mesaj.Hata("İş emirleri okunamadı.", hata);
            }

            ToplamlariGoster();
            Filtrele();
        }

        private void ToplamlariGoster()
        {
            lblToplam.Text = "Toplam: " + isEmirleri.Count;
            lblBekliyor.Text = "Bekliyor: " + DurumSay(IsEmriDurumu.Bekliyor);
            lblInceleniyor.Text = "İnceleniyor: " + DurumSay(IsEmriDurumu.Inceleniyor);
            lblParcaBekliyor.Text = "Parça Bekliyor: " + DurumSay(IsEmriDurumu.ParcaBekliyor);
            lblTamamlandi.Text = "Tamamlandı: " + DurumSay(IsEmriDurumu.Tamamlandi);
        }

        private int DurumSay(IsEmriDurumu durum)
        {
            int sayac = 0;
            foreach (IsEmri isEmri in isEmirleri)
            {
                if (isEmri.Durum == durum)
                    sayac++;
            }
            return sayac;
        }

        private void Filtrele()
        {
            string aranan = txtAra.Text.Trim();
            dgvIsEmirleri.Rows.Clear();

            foreach (IsEmri isEmri in isEmirleri)
            {
                // 0. sıradaki "Tümü" olduğu için enum değeri bir geriden gelir
                bool durumUygun = cmbDurumFiltre.SelectedIndex <= 0
                    || (int)isEmri.Durum == cmbDurumFiltre.SelectedIndex - 1;

                bool aramaUygun =
                    isEmri.Musteri.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                    || isEmri.Cihaz.SeriNo.Contains(aranan, StringComparison.OrdinalIgnoreCase);

                if (durumUygun && aramaUygun)
                {
                    int satir = dgvIsEmirleri.Rows.Add(isEmri.Id, isEmri.Musteri.AdSoyad,
                        isEmri.Cihaz.Marka + " " + isEmri.Cihaz.Model, isEmri.Cihaz.SeriNo,
                        isEmri.ArizaAciklamasi, isEmri.Personel.AdSoyad, isEmri.TeslimTarihi,
                        isEmri.Ucret, DurumMetni.Getir(isEmri.Durum), isEmri.YapilanIslem);
                    dgvIsEmirleri.Rows[satir].Tag = isEmri;
                }
            }

            lblKayitSayisi.Text = dgvIsEmirleri.Rows.Count + " kayıt listeleniyor";
            dgvIsEmirleri.ClearSelection();
            SeciliyiGoster();
        }

        private IsEmri SeciliIsEmri()
        {
            if (dgvIsEmirleri.SelectedRows.Count == 0)
                return null;
            return dgvIsEmirleri.SelectedRows[0].Tag as IsEmri;
        }

        private void SeciliyiGoster()
        {
            IsEmri isEmri = SeciliIsEmri();
            if (isEmri == null)
            {
                lblDetay.Text = "Listeden bir iş emri seçin.";
                cmbYeniDurum.SelectedIndex = -1;
                txtYapilanIslem.Clear();
                return;
            }

            lblDetay.Text = isEmri.Cihaz.BilgiGetir();
            if (isEmri.Cihaz is IBakimYapilabilir bakim)
                lblDetay.Text += "\nBakım önerisi: " + bakim.BakimOnerisi();

            cmbYeniDurum.SelectedIndex = (int)isEmri.Durum;
            txtYapilanIslem.Text = isEmri.YapilanIslem;
        }

        private void cmbDurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void dgvIsEmirleri_SelectionChanged(object sender, EventArgs e)
        {
            SeciliyiGoster();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            IsEmri isEmri = SeciliIsEmri();
            if (isEmri == null)
            {
                Mesaj.Uyari("Önce listeden bir iş emri seçin.");
                return;
            }

            try
            {
                isEmri.DurumGuncelle((IsEmriDurumu)cmbYeniDurum.SelectedIndex, txtYapilanIslem.Text);
                isEmriDeposu.DurumKaydet(isEmri);

                Yenile();
                Mesaj.Bilgi("İş emri güncellendi.");
            }
            catch (InvalidOperationException hata)
            {
                Mesaj.Uyari(hata.Message);
            }
            catch (SqliteException hata)
            {
                Mesaj.Hata("İş emri güncellenemedi.", hata);
                Yenile();
            }
        }
    }
}
