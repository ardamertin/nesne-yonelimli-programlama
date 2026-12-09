using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace AracKiralamaOtomasyonu
{
    public partial class Form1 : Form
    {
        private readonly string baglantiCumlesi =
            @"Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            AraclariListele();
            KiralamalariListele();
            GunlukGelirHesapla();
        }

        // ================= ARAÇ EKLEME =================
        private void btnAracEkle_Click(object? sender, EventArgs e)
        {
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            string renk = txtRenk.Text.Trim();
            int uretimYili = (int)nudUretimYili.Value;
            int kapiSayisi = (int)nudKapiSayisi.Value;

            if (string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model))
            {
                MessageBox.Show("Marka ve model alanları boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (uretimYili < 1950 || uretimYili > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Geçersiz üretim yılı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtGunlukUcret.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal gunlukUcret) || gunlukUcret <= 0)
            {
                MessageBox.Show("Günlük ücret 0'dan büyük bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbYakitTuru.SelectedItem == null)
            {
                MessageBox.Show("Yakıt türü seçilmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbVitesTuru.SelectedItem == null)
            {
                MessageBox.Show("Vites türü seçilmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string yakitTuru = cmbYakitTuru.SelectedItem.ToString()!;
            string vitesTuru = cmbVitesTuru.SelectedItem.ToString()!;

            Otomobil otomobil = new Otomobil(marka, model, renk, uretimYili, gunlukUcret, kapiSayisi, yakitTuru, vitesTuru);

            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = @"INSERT INTO Araclar (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
                                  VALUES (@Marka, @Model, @Renk, @UretimYili, @GunlukUcret, @KapiSayisi, @YakitTuru, @VitesTuru, N'Müsait')";
                using SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@Marka", otomobil.marka);
                komut.Parameters.AddWithValue("@Model", otomobil.model);
                komut.Parameters.AddWithValue("@Renk", otomobil.renk);
                komut.Parameters.AddWithValue("@UretimYili", otomobil.uretimYili);
                komut.Parameters.AddWithValue("@GunlukUcret", otomobil.gunlukUcret);
                komut.Parameters.AddWithValue("@KapiSayisi", otomobil.kapiSayisi);
                komut.Parameters.AddWithValue("@YakitTuru", otomobil.yakitTuru);
                komut.Parameters.AddWithValue("@VitesTuru", otomobil.vitesTuru);

                baglanti.Open();
                komut.ExecuteNonQuery();

                MessageBox.Show("Araç başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                AraclariListele();
                GunlukGelirHesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= FİLTRE & ARAMA =================
        private void btnAra_Click(object? sender, EventArgs e)
        {
            AraclariListele();
        }

        private void chkSadeceMusait_CheckedChanged(object? sender, EventArgs e)
        {
            AraclariListele();
        }

        private void dgvAraclar_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvAraclar.CurrentRow != null && dgvAraclar.CurrentRow.Cells["AracId"].Value != null)
            {
                txtSecilenAracId.Text = dgvAraclar.CurrentRow.Cells["AracId"].Value!.ToString();
            }
        }

        // ================= KİRALAMA =================
        private void btnHesapla_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Önce listeden bir araç seçmelisiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gunSayisi = (int)nudGunSayisi.Value;
            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int aracId = int.Parse(txtSecilenAracId.Text);

            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = "SELECT Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru FROM Araclar WHERE AracId = @AracId";
                using SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@AracId", aracId);

                baglanti.Open();
                using SqlDataReader okuyucu = komut.ExecuteReader();

                if (!okuyucu.Read())
                {
                    MessageBox.Show("Seçilen araç bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Otomobil otomobil = new Otomobil(
                    okuyucu.GetString(0),
                    okuyucu.GetString(1),
                    okuyucu.GetString(2),
                    okuyucu.GetInt32(3),
                    okuyucu.GetDecimal(4),
                    okuyucu.GetInt32(5),
                    okuyucu.GetString(6),
                    okuyucu.GetString(7));

                decimal toplamUcret = otomobil.KiralamaUcretiHesapla(gunSayisi);
                lblToplamUcret.Text = "Toplam Ücret: " + toplamUcret.ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ücret hesaplanırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKirala_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Kiralama yapmadan önce listeden bir araç seçmelisiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string musteriAdSoyad = txtMusteri.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            int gunSayisi = (int)nudGunSayisi.Value;

            if (string.IsNullOrWhiteSpace(musteriAdSoyad))
            {
                MessageBox.Show("Müşteri adı soyadı boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int aracId = int.Parse(txtSecilenAracId.Text);

            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                baglanti.Open();

                string durumSorgusu = "SELECT Durum, GunlukUcret, YakitTuru FROM Araclar WHERE AracId = @AracId";
                using SqlCommand durumKomutu = new SqlCommand(durumSorgusu, baglanti);
                durumKomutu.Parameters.AddWithValue("@AracId", aracId);
                using SqlDataReader okuyucu = durumKomutu.ExecuteReader();

                if (!okuyucu.Read())
                {
                    MessageBox.Show("Seçilen araç bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string durum = okuyucu.GetString(0);
                decimal gunlukUcret = okuyucu.GetDecimal(1);
                string yakitTuru = okuyucu.GetString(2);
                okuyucu.Close();

                if (durum == "Kirada")
                {
                    MessageBox.Show("Bu araç şu anda kirada, tekrar kiralanamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Otomobil otomobil = new Otomobil("", "", "", DateTime.Now.Year, gunlukUcret, 0, yakitTuru, "");
                decimal toplamUcret = otomobil.KiralamaUcretiHesapla(gunSayisi);

                string ekleSorgusu = @"INSERT INTO Kiralamalar (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu)
                                        VALUES (@AracId, @MusteriAdSoyad, @Telefon, @BaslangicTarihi, @GunSayisi, @ToplamUcret, N'Teslim Edilmedi')";
                using SqlCommand ekleKomutu = new SqlCommand(ekleSorgusu, baglanti);
                ekleKomutu.Parameters.AddWithValue("@AracId", aracId);
                ekleKomutu.Parameters.AddWithValue("@MusteriAdSoyad", musteriAdSoyad);
                ekleKomutu.Parameters.AddWithValue("@Telefon", telefon);
                ekleKomutu.Parameters.AddWithValue("@BaslangicTarihi", dtpBaslangic.Value.Date);
                ekleKomutu.Parameters.AddWithValue("@GunSayisi", gunSayisi);
                ekleKomutu.Parameters.AddWithValue("@ToplamUcret", toplamUcret);
                ekleKomutu.ExecuteNonQuery();

                AracDurumGuncelle(aracId, "Kirada");

                MessageBox.Show("Kiralama işlemi tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KiralamaAlanlariniTemizle();
                AraclariListele();
                KiralamalariListele();
                GunlukGelirHesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAl_Click(object? sender, EventArgs e)
        {
            if (dgvKiralamalar.CurrentRow == null)
            {
                MessageBox.Show("Teslim almak için listeden bir kiralama seçmelisiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kiralamaId = Convert.ToInt32(dgvKiralamalar.CurrentRow.Cells["KiralamaId"].Value);
            int aracId = Convert.ToInt32(dgvKiralamalar.CurrentRow.Cells["AracId"].Value);

            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = "UPDATE Kiralamalar SET TeslimDurumu = N'Teslim Edildi' WHERE KiralamaId = @KiralamaId";
                using SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@KiralamaId", kiralamaId);

                baglanti.Open();
                komut.ExecuteNonQuery();

                AracDurumGuncelle(aracId, "Müsait");

                MessageBox.Show("Araç teslim alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AraclariListele();
                KiralamalariListele();
                GunlukGelirHesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= YARDIMCI METOTLAR =================
        private void AraclariListele()
        {
            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = "SELECT AracId, Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum FROM Araclar WHERE 1 = 1";

                string aramaMetni = txtArama.Text.Trim();
                if (!string.IsNullOrWhiteSpace(aramaMetni))
                {
                    sorgu += " AND (Marka LIKE @Arama OR Model LIKE @Arama)";
                }

                if (chkSadeceMusait.Checked)
                {
                    sorgu += " AND Durum = N'Müsait'";
                }

                sorgu += " ORDER BY AracId";

                using SqlCommand komut = new SqlCommand(sorgu, baglanti);
                if (!string.IsNullOrWhiteSpace(aramaMetni))
                {
                    komut.Parameters.AddWithValue("@Arama", "%" + aramaMetni + "%");
                }

                using SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                dgvAraclar.DataSource = tablo;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araçlar listelenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiralamalariListele()
        {
            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = @"SELECT k.KiralamaId, k.AracId, a.Marka, a.Model, k.MusteriAdSoyad, k.GunSayisi, k.ToplamUcret, k.TeslimDurumu
                                  FROM Kiralamalar k
                                  INNER JOIN Araclar a ON k.AracId = a.AracId
                                  ORDER BY k.KiralamaId DESC";
                using SqlCommand komut = new SqlCommand(sorgu, baglanti);
                using SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                dgvKiralamalar.DataSource = tablo;

                if (dgvKiralamalar.Columns.Contains("AracId"))
                {
                    dgvKiralamalar.Columns["AracId"]!.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralamalar listelenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            nudUretimYili.Value = 2024;
            txtGunlukUcret.Clear();
            nudKapiSayisi.Value = 4;
            cmbYakitTuru.SelectedIndex = -1;
            cmbVitesTuru.SelectedIndex = -1;
        }

        private void KiralamaAlanlariniTemizle()
        {
            txtSecilenAracId.Clear();
            txtMusteri.Clear();
            txtTelefon.Clear();
            dtpBaslangic.Value = DateTime.Now;
            nudGunSayisi.Value = 0;
            lblToplamUcret.Text = "Toplam Ücret: 0,00 ₺";
        }

        private void AracDurumGuncelle(int id, string durum)
        {
            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = "UPDATE Araclar SET Durum = @Durum WHERE AracId = @AracId";
                using SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@Durum", durum);
                komut.Parameters.AddWithValue("@AracId", id);

                baglanti.Open();
                komut.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç durumu güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GunlukGelirHesapla()
        {
            try
            {
                using SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = "SELECT ISNULL(SUM(GunlukUcret), 0) FROM Araclar WHERE Durum = N'Kirada'";
                using SqlCommand komut = new SqlCommand(sorgu, baglanti);

                baglanti.Open();
                decimal toplam = (decimal)komut.ExecuteScalar();

                lblGunlukGelir.Text = "Günlük Gelir: " + toplam.ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Günlük gelir hesaplanırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
