using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today;
            AraclariListele();
            KiralamalariListele();
            GunlukGelirHesapla();
        }

        // ----------------------------------------------------------------
        // Listeleme metotları
        // ----------------------------------------------------------------

        private void AraclariListele(string aramaMetni = null, bool sadeceMusait = false)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    string sorgu = "SELECT AracId, Marka, Model, Renk, UretimYili, GunlukUcret, " +
                                   "KapiSayisi, YakitTuru, VitesTuru, Durum FROM Araclar WHERE 1 = 1";

                    if (!string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        sorgu += " AND (Marka LIKE @arama OR Model LIKE @arama)";
                    }

                    if (sadeceMusait)
                    {
                        sorgu += " AND Durum = N'Müsait'";
                    }

                    sorgu += " ORDER BY AracId";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        if (!string.IsNullOrWhiteSpace(aramaMetni))
                        {
                            komut.Parameters.AddWithValue("@arama", "%" + aramaMetni.Trim() + "%");
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvAraclar.DataSource = tablo;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Araçlar listelenirken veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araçlar listelenirken beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiralamalariListele()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    string sorgu = "SELECT k.KiralamaId, k.AracId, a.Marka, a.Model, k.MusteriAdSoyad, " +
                                   "k.Telefon, k.BaslangicTarihi, k.GunSayisi, k.ToplamUcret, k.TeslimDurumu " +
                                   "FROM Kiralamalar k " +
                                   "INNER JOIN Araclar a ON a.AracId = k.AracId " +
                                   "ORDER BY k.KiralamaId DESC";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvKiralamalar.DataSource = tablo;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Kiralamalar listelenirken veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralamalar listelenirken beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------------------------------------------
        // Alan temizleme metotları
        // ----------------------------------------------------------------

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            txtGunlukUcret.Clear();
            nudUretimYili.Value = 2024;
            nudKapiSayisi.Value = 4;
            cmbYakitTuru.SelectedIndex = -1;
            cmbVitesTuru.SelectedIndex = -1;
            txtMarka.Focus();
        }

        private void KiralamaAlanlariniTemizle()
        {
            txtSecilenAracId.Clear();
            txtMusteri.Clear();
            txtTelefon.Clear();
            dtpBaslangic.Value = DateTime.Today;
            nudGunSayisi.Value = 1;
            lblToplamUcret.Text = "Toplam Ücret: 0,00 TL";
        }

        // ----------------------------------------------------------------
        // Durum / gelir hesaplama metotları
        // ----------------------------------------------------------------

        private void AracDurumGuncelle(int aracId, string durum)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    string sorgu = "UPDATE Araclar SET Durum = @durum WHERE AracId = @aracId";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@durum", durum);
                        komut.Parameters.AddWithValue("@aracId", aracId);

                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Araç durumu güncellenirken veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç durumu güncellenirken beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GunlukGelirHesapla()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    string sorgu = "SELECT ISNULL(SUM(GunlukUcret), 0) FROM Araclar WHERE Durum = N'Kirada'";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        baglanti.Open();
                        object sonuc = komut.ExecuteScalar();
                        decimal gelir = sonuc == null || sonuc == DBNull.Value ? 0 : Convert.ToDecimal(sonuc);
                        lblGunlukGelir.Text = "Günlük Gelir: " + gelir.ToString("N2") + " TL";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Günlük gelir hesaplanırken veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Günlük gelir hesaplanırken beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal KiralamaUcretiHesapla(decimal gunlukUcret, string yakitTuru, int gunSayisi)
        {
            decimal tutar = gunlukUcret * gunSayisi;

            if (yakitTuru == "Elektrik")
            {
                tutar -= tutar * 0.05m;
            }

            if (gunSayisi >= 7)
            {
                tutar -= tutar * 0.10m;
            }

            return tutar;
        }

        // ----------------------------------------------------------------
        // Araç Ekleme
        // ----------------------------------------------------------------

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarka.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Marka ve model alanları boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int uretimYili = (int)nudUretimYili.Value;
            if (uretimYili < 1950 || uretimYili > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Geçersiz üretim yılı girdiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtGunlukUcret.Text, out decimal gunlukUcret) || gunlukUcret <= 0)
            {
                MessageBox.Show("Günlük ücret sıfırdan büyük bir sayı olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbYakitTuru.SelectedIndex == -1 || cmbVitesTuru.SelectedIndex == -1)
            {
                MessageBox.Show("Yakıt türü ve vites türü seçilmelidir.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    string sorgu = "INSERT INTO Araclar (Marka, Model, Renk, UretimYili, GunlukUcret, " +
                                   "KapiSayisi, YakitTuru, VitesTuru, Durum) VALUES " +
                                   "(@marka, @model, @renk, @uretimYili, @gunlukUcret, @kapiSayisi, " +
                                   "@yakitTuru, @vitesTuru, N'Müsait')";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@marka", txtMarka.Text.Trim());
                        komut.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                        komut.Parameters.AddWithValue("@renk", txtRenk.Text.Trim());
                        komut.Parameters.AddWithValue("@uretimYili", uretimYili);
                        komut.Parameters.AddWithValue("@gunlukUcret", gunlukUcret);
                        komut.Parameters.AddWithValue("@kapiSayisi", (int)nudKapiSayisi.Value);
                        komut.Parameters.AddWithValue("@yakitTuru", cmbYakitTuru.Text);
                        komut.Parameters.AddWithValue("@vitesTuru", cmbVitesTuru.Text);

                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AlanlariTemizle();
                AraclariListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Araç eklenirken veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------------------------------------------
        // Filtre & Arama / Silme
        // ----------------------------------------------------------------

        private void btnAra_Click(object sender, EventArgs e)
        {
            AraclariListele(txtArama.Text, chkSadeceMusait.Checked);
        }

        private void chkSadeceMusait_CheckedChanged(object sender, EventArgs e)
        {
            AraclariListele(txtArama.Text, chkSadeceMusait.Checked);
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (dgvAraclar.CurrentRow == null)
            {
                MessageBox.Show("Silinecek bir araç seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int aracId = Convert.ToInt32(dgvAraclar.CurrentRow.Cells["AracId"].Value);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();

                    string gecmisSorgu = "SELECT COUNT(*) FROM Kiralamalar WHERE AracId = @aracId";
                    using (SqlCommand gecmisKomut = new SqlCommand(gecmisSorgu, baglanti))
                    {
                        gecmisKomut.Parameters.AddWithValue("@aracId", aracId);
                        int kiralamaSayisi = (int)gecmisKomut.ExecuteScalar();

                        if (kiralamaSayisi > 0)
                        {
                            MessageBox.Show("Bu aracın kiralama geçmişi bulunduğu için silinemez.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string silSorgu = "DELETE FROM Araclar WHERE AracId = @aracId";
                    using (SqlCommand silKomut = new SqlCommand(silSorgu, baglanti))
                    {
                        silKomut.Parameters.AddWithValue("@aracId", aracId);
                        silKomut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç başarıyla silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AraclariListele();
                GunlukGelirHesapla();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Araç silinirken veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç silinirken beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            txtSecilenAracId.Text = dgvAraclar.Rows[e.RowIndex].Cells["AracId"].Value.ToString();
        }

        // ----------------------------------------------------------------
        // Kiralama
        // ----------------------------------------------------------------

        private bool SecilenAracBilgisiGetir(int aracId, out decimal gunlukUcret, out string yakitTuru, out string durum)
        {
            gunlukUcret = 0;
            yakitTuru = null;
            durum = null;

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "SELECT GunlukUcret, YakitTuru, Durum FROM Araclar WHERE AracId = @aracId";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@aracId", aracId);

                    baglanti.Open();
                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            gunlukUcret = okuyucu.GetDecimal(0);
                            yakitTuru = okuyucu.GetString(1);
                            durum = okuyucu.GetString(2);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Hesaplama yapmak için bir araç seçmelisiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gunSayisi = (int)nudGunSayisi.Value;
            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı sıfırdan büyük olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int aracId = Convert.ToInt32(txtSecilenAracId.Text);

                if (!SecilenAracBilgisiGetir(aracId, out decimal gunlukUcret, out string yakitTuru, out string durum))
                {
                    MessageBox.Show("Seçilen araç bulunamadı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal toplamUcret = KiralamaUcretiHesapla(gunlukUcret, yakitTuru, gunSayisi);
                lblToplamUcret.Text = "Toplam Ücret: " + toplamUcret.ToString("N2") + " TL";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ücret hesaplanırken veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ücret hesaplanırken beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Kiralama yapmak için bir araç seçmelisiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMusteri.Text))
            {
                MessageBox.Show("Müşteri adı soyadı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gunSayisi = (int)nudGunSayisi.Value;
            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı sıfırdan büyük olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int aracId = Convert.ToInt32(txtSecilenAracId.Text);

                if (!SecilenAracBilgisiGetir(aracId, out decimal gunlukUcret, out string yakitTuru, out string durum))
                {
                    MessageBox.Show("Seçilen araç bulunamadı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (durum == "Kirada")
                {
                    MessageBox.Show("Bu araç şu anda kirada olduğu için tekrar kiralanamaz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal toplamUcret = KiralamaUcretiHesapla(gunlukUcret, yakitTuru, gunSayisi);

                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    string sorgu = "INSERT INTO Kiralamalar (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, " +
                                   "GunSayisi, ToplamUcret, TeslimDurumu) VALUES " +
                                   "(@aracId, @musteri, @telefon, @baslangic, @gunSayisi, @toplamUcret, N'Devam Ediyor')";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@aracId", aracId);
                        komut.Parameters.AddWithValue("@musteri", txtMusteri.Text.Trim());
                        komut.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@baslangic", dtpBaslangic.Value.Date);
                        komut.Parameters.AddWithValue("@gunSayisi", gunSayisi);
                        komut.Parameters.AddWithValue("@toplamUcret", toplamUcret);

                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                }

                AracDurumGuncelle(aracId, "Kirada");

                MessageBox.Show("Kiralama işlemi başarıyla tamamlandı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele();
                KiralamalariListele();
                GunlukGelirHesapla();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Kiralama işlemi sırasında veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama işlemi sırasında beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (dgvKiralamalar.CurrentRow == null)
            {
                MessageBox.Show("Teslim alınacak bir kiralama kaydı seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string teslimDurumu = dgvKiralamalar.CurrentRow.Cells["TeslimDurumu"].Value.ToString();
            if (teslimDurumu == "Teslim Edildi")
            {
                MessageBox.Show("Bu kiralama kaydı zaten teslim edilmiştir.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kiralamaId = Convert.ToInt32(dgvKiralamalar.CurrentRow.Cells["KiralamaId"].Value);
            int aracId = Convert.ToInt32(dgvKiralamalar.CurrentRow.Cells["AracId"].Value);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    string sorgu = "UPDATE Kiralamalar SET TeslimDurumu = N'Teslim Edildi' WHERE KiralamaId = @kiralamaId";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kiralamaId", kiralamaId);

                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                }

                AracDurumGuncelle(aracId, "Müsait");

                MessageBox.Show("Araç teslim alındı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AraclariListele();
                KiralamalariListele();
                GunlukGelirHesapla();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Teslim alma işlemi sırasında veritabanı hatası oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma işlemi sırasında beklenmeyen bir hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
