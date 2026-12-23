using System.Globalization;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmIsEmri : Form
    {
        private readonly MusteriDeposu musteriDeposu = new MusteriDeposu();
        private readonly PersonelDeposu personelDeposu = new PersonelDeposu();
        private readonly CihazDeposu cihazDeposu = new CihazDeposu();
        private readonly IsEmriDeposu isEmriDeposu = new IsEmriDeposu();

        public FrmIsEmri()
        {
            InitializeComponent();
        }

        private void FrmIsEmri_Load(object sender, EventArgs e)
        {
            foreach (CihazTuru tur in Enum.GetValues<CihazTuru>())
                cmbCihazTuru.Items.Add(tur);

            foreach (IsEmriDurumu durum in Enum.GetValues<IsEmriDurumu>())
                cmbDurum.Items.Add(DurumMetni.Getir(durum));

            try
            {
                foreach (Musteri musteri in musteriDeposu.Listele())
                    cmbMusteri.Items.Add(musteri);

                foreach (Personel personel in personelDeposu.Listele())
                    cmbPersonel.Items.Add(personel);
            }
            catch (SqliteException hata)
            {
                Mesaj.Hata("Müşteri ve personel bilgileri okunamadı.", hata);
            }

            Temizle();
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            CihazlariDoldur();
        }

        // İlk seçenek yeni cihaz, altındakiler müşterinin kayıtlı cihazları
        private void CihazlariDoldur()
        {
            cmbCihaz.Items.Clear();
            cmbCihaz.Items.Add("Yeni cihaz");

            Musteri musteri = cmbMusteri.SelectedItem as Musteri;
            if (musteri != null)
            {
                try
                {
                    foreach (Cihaz cihaz in cihazDeposu.MusterininCihazlari(musteri.Id))
                        cmbCihaz.Items.Add(cihaz);
                }
                catch (SqliteException hata)
                {
                    Mesaj.Hata("Müşterinin cihazları okunamadı.", hata);
                }
            }
            cmbCihaz.SelectedIndex = 0;
        }

        private void cmbCihaz_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cihaz cihaz = cmbCihaz.SelectedItem as Cihaz;
            bool yeniCihaz = cihaz == null;

            cmbCihazTuru.SelectedIndex = -1;
            txtMarka.Clear();
            txtModel.Clear();
            txtSeriNo.Clear();

            if (!yeniCihaz)
            {
                cmbCihazTuru.SelectedItem = cihaz.Tur;
                txtMarka.Text = cihaz.Marka;
                txtModel.Text = cihaz.Model;
                txtSeriNo.Text = cihaz.SeriNo;

                if (cihaz is Bilgisayar bilgisayar)
                {
                    txtRam.Text = bilgisayar.Ram.ToString();
                    txtIslemci.Text = bilgisayar.Islemci;
                }
                else if (cihaz is Telefon telefon)
                {
                    txtIsletimSistemi.Text = telefon.IsletimSistemi;
                }
            }

            // Kayıtlı cihazın bilgileri bu ekrandan değiştirilmez
            cmbCihazTuru.Enabled = yeniCihaz;
            txtMarka.Enabled = yeniCihaz;
            txtModel.Enabled = yeniCihaz;
            txtSeriNo.Enabled = yeniCihaz;
            TureGoreAlanlariAc();
        }

        private void cmbCihazTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtRam.Clear();
            txtIslemci.Clear();
            txtIsletimSistemi.Clear();
            TureGoreAlanlariAc();
        }

        private void TureGoreAlanlariAc()
        {
            bool yeniCihaz = !(cmbCihaz.SelectedItem is Cihaz);
            bool bilgisayar = cmbCihazTuru.SelectedItem is CihazTuru.Bilgisayar;
            bool telefon = cmbCihazTuru.SelectedItem is CihazTuru.Telefon;

            txtRam.Enabled = yeniCihaz && bilgisayar;
            txtIslemci.Enabled = yeniCihaz && bilgisayar;
            txtIsletimSistemi.Enabled = yeniCihaz && telefon;
        }

        // Kayıtlı cihaz seçildiyse onu, seçilmediyse türüne göre yeni nesneyi döndürür
        private Cihaz CihaziAl()
        {
            if (cmbCihaz.SelectedItem is Cihaz kayitliCihaz)
                return kayitliCihaz;

            if ((CihazTuru)cmbCihazTuru.SelectedItem == CihazTuru.Telefon)
                return new Telefon(0, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtIsletimSistemi.Text);

            int ram;
            if (!int.TryParse(txtRam.Text, out ram))
                throw new ArgumentException("Bilgisayar için RAM zorunludur ve tam sayı olmalıdır. Örnek: 16");

            return new Bilgisayar(0, txtMarka.Text, txtModel.Text, txtSeriNo.Text, ram, txtIslemci.Text);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedItem == null || cmbCihazTuru.SelectedItem == null
                || cmbPersonel.SelectedItem == null)
            {
                Mesaj.Uyari("Müşteri, cihaz ve personel seçilmelidir.");
                return;
            }

            // Binlik ayırıcı kabul edilmez; yoksa "12.50" yazan kişi 1250 TL kaydetmiş olur
            decimal ucret;
            NumberStyles bicim = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            if (!decimal.TryParse(txtUcret.Text.Trim(), bicim, CultureInfo.CurrentCulture, out ucret))
            {
                Mesaj.Uyari("Tahmini ücret sayı olmalıdır. Örnek: 1250 veya 1250,50");
                return;
            }

            try
            {
                IsEmri isEmri = new IsEmri((Musteri)cmbMusteri.SelectedItem, CihaziAl(),
                    (Personel)cmbPersonel.SelectedItem, txtAriza.Text, dtpTeslimTarihi.Value.Date, ucret);
                isEmri.DurumGuncelle((IsEmriDurumu)cmbDurum.SelectedIndex, txtYapilanIslem.Text);

                isEmriDeposu.Ekle(isEmri);

                Temizle();
                Mesaj.Bilgi(isEmri.Id + " numaralı iş emri kaydedildi.");
            }
            catch (ArgumentException hata)
            {
                Mesaj.Uyari(hata.Message);
            }
            catch (InvalidOperationException hata)
            {
                Mesaj.Uyari(hata.Message);
            }
            catch (SqliteException hata)
            {
                Mesaj.Hata("İş emri kaydedilemedi.", hata);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            cmbMusteri.SelectedIndex = -1;
            cmbPersonel.SelectedIndex = -1;
            CihazlariDoldur();

            txtAriza.Clear();
            txtUcret.Clear();
            txtYapilanIslem.Clear();
            dtpTeslimTarihi.Value = DateTime.Today;
            cmbDurum.SelectedIndex = (int)IsEmriDurumu.Bekliyor;
            cmbMusteri.Focus();
        }
    }
}
