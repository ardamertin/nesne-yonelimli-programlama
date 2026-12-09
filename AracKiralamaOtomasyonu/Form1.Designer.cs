namespace AracKiralamaOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.GroupBox grpAracEkleme;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblRenk;
        private System.Windows.Forms.Label lblUretimYili;
        private System.Windows.Forms.Label lblGunlukUcret;
        private System.Windows.Forms.Label lblKapiSayisi;
        private System.Windows.Forms.Label lblYakitTuru;
        private System.Windows.Forms.Label lblVitesTuru;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.TextBox txtRenk;
        private System.Windows.Forms.TextBox txtGunlukUcret;
        private System.Windows.Forms.NumericUpDown nudUretimYili;
        private System.Windows.Forms.NumericUpDown nudKapiSayisi;
        private System.Windows.Forms.ComboBox cmbYakitTuru;
        private System.Windows.Forms.ComboBox cmbVitesTuru;
        private System.Windows.Forms.Button btnAracEkle;

        private System.Windows.Forms.GroupBox grpFiltreArama;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.CheckBox chkSadeceMusait;
        private System.Windows.Forms.Label lblGunlukGelir;
        private System.Windows.Forms.Button btnAracSil;

        private System.Windows.Forms.GroupBox grpKiralama;
        private System.Windows.Forms.Label lblSecilenAracId;
        private System.Windows.Forms.TextBox txtSecilenAracId;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.TextBox txtMusteri;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblGunSayisi;
        private System.Windows.Forms.NumericUpDown nudGunSayisi;
        private System.Windows.Forms.Label lblToplamUcret;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Button btnKirala;
        private System.Windows.Forms.Button btnTeslimAl;

        private System.Windows.Forms.Label lblAraclarBaslik;
        private System.Windows.Forms.Label lblKiralamalarBaslik;
        private System.Windows.Forms.DataGridView dgvAraclar;
        private System.Windows.Forms.DataGridView dgvKiralamalar;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpAracEkleme = new System.Windows.Forms.GroupBox();
            this.lblMarka = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblRenk = new System.Windows.Forms.Label();
            this.lblUretimYili = new System.Windows.Forms.Label();
            this.lblGunlukUcret = new System.Windows.Forms.Label();
            this.lblKapiSayisi = new System.Windows.Forms.Label();
            this.lblYakitTuru = new System.Windows.Forms.Label();
            this.lblVitesTuru = new System.Windows.Forms.Label();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.txtRenk = new System.Windows.Forms.TextBox();
            this.txtGunlukUcret = new System.Windows.Forms.TextBox();
            this.nudUretimYili = new System.Windows.Forms.NumericUpDown();
            this.nudKapiSayisi = new System.Windows.Forms.NumericUpDown();
            this.cmbYakitTuru = new System.Windows.Forms.ComboBox();
            this.cmbVitesTuru = new System.Windows.Forms.ComboBox();
            this.btnAracEkle = new System.Windows.Forms.Button();

            this.grpFiltreArama = new System.Windows.Forms.GroupBox();
            this.lblArama = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.chkSadeceMusait = new System.Windows.Forms.CheckBox();
            this.lblGunlukGelir = new System.Windows.Forms.Label();
            this.btnAracSil = new System.Windows.Forms.Button();

            this.grpKiralama = new System.Windows.Forms.GroupBox();
            this.lblSecilenAracId = new System.Windows.Forms.Label();
            this.txtSecilenAracId = new System.Windows.Forms.TextBox();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.txtMusteri = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblGunSayisi = new System.Windows.Forms.Label();
            this.nudGunSayisi = new System.Windows.Forms.NumericUpDown();
            this.lblToplamUcret = new System.Windows.Forms.Label();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.btnKirala = new System.Windows.Forms.Button();
            this.btnTeslimAl = new System.Windows.Forms.Button();

            this.lblAraclarBaslik = new System.Windows.Forms.Label();
            this.lblKiralamalarBaslik = new System.Windows.Forms.Label();
            this.dgvAraclar = new System.Windows.Forms.DataGridView();
            this.dgvKiralamalar = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).BeginInit();
            this.grpAracEkleme.SuspendLayout();
            this.grpFiltreArama.SuspendLayout();
            this.grpKiralama.SuspendLayout();
            this.SuspendLayout();

            //
            // grpAracEkleme
            //
            this.grpAracEkleme.Text = "Araç Ekleme";
            this.grpAracEkleme.Location = new System.Drawing.Point(12, 12);
            this.grpAracEkleme.Size = new System.Drawing.Size(530, 225);
            this.grpAracEkleme.Controls.Add(this.lblMarka);
            this.grpAracEkleme.Controls.Add(this.txtMarka);
            this.grpAracEkleme.Controls.Add(this.lblGunlukUcret);
            this.grpAracEkleme.Controls.Add(this.txtGunlukUcret);
            this.grpAracEkleme.Controls.Add(this.lblModel);
            this.grpAracEkleme.Controls.Add(this.txtModel);
            this.grpAracEkleme.Controls.Add(this.lblKapiSayisi);
            this.grpAracEkleme.Controls.Add(this.nudKapiSayisi);
            this.grpAracEkleme.Controls.Add(this.lblRenk);
            this.grpAracEkleme.Controls.Add(this.txtRenk);
            this.grpAracEkleme.Controls.Add(this.lblYakitTuru);
            this.grpAracEkleme.Controls.Add(this.cmbYakitTuru);
            this.grpAracEkleme.Controls.Add(this.lblUretimYili);
            this.grpAracEkleme.Controls.Add(this.nudUretimYili);
            this.grpAracEkleme.Controls.Add(this.lblVitesTuru);
            this.grpAracEkleme.Controls.Add(this.cmbVitesTuru);
            this.grpAracEkleme.Controls.Add(this.btnAracEkle);

            // lblMarka / txtMarka
            this.lblMarka.Text = "Marka:";
            this.lblMarka.Location = new System.Drawing.Point(16, 28);
            this.lblMarka.Size = new System.Drawing.Size(100, 23);
            this.txtMarka.Location = new System.Drawing.Point(132, 25);
            this.txtMarka.Size = new System.Drawing.Size(160, 23);

            // lblGunlukUcret / txtGunlukUcret
            this.lblGunlukUcret.Text = "Günlük Ücret:";
            this.lblGunlukUcret.Location = new System.Drawing.Point(310, 28);
            this.lblGunlukUcret.Size = new System.Drawing.Size(100, 23);
            this.txtGunlukUcret.Location = new System.Drawing.Point(416, 25);
            this.txtGunlukUcret.Size = new System.Drawing.Size(90, 23);

            // lblModel / txtModel
            this.lblModel.Text = "Model:";
            this.lblModel.Location = new System.Drawing.Point(16, 64);
            this.lblModel.Size = new System.Drawing.Size(100, 23);
            this.txtModel.Location = new System.Drawing.Point(132, 61);
            this.txtModel.Size = new System.Drawing.Size(160, 23);

            // lblKapiSayisi / nudKapiSayisi
            this.lblKapiSayisi.Text = "Kapı Sayısı:";
            this.lblKapiSayisi.Location = new System.Drawing.Point(310, 64);
            this.lblKapiSayisi.Size = new System.Drawing.Size(100, 23);
            this.nudKapiSayisi.Location = new System.Drawing.Point(416, 61);
            this.nudKapiSayisi.Size = new System.Drawing.Size(90, 23);
            this.nudKapiSayisi.Minimum = 2;
            this.nudKapiSayisi.Maximum = 6;
            this.nudKapiSayisi.Value = 4;

            // lblRenk / txtRenk
            this.lblRenk.Text = "Renk:";
            this.lblRenk.Location = new System.Drawing.Point(16, 100);
            this.lblRenk.Size = new System.Drawing.Size(100, 23);
            this.txtRenk.Location = new System.Drawing.Point(132, 97);
            this.txtRenk.Size = new System.Drawing.Size(160, 23);

            // lblYakitTuru / cmbYakitTuru
            this.lblYakitTuru.Text = "Yakıt Türü:";
            this.lblYakitTuru.Location = new System.Drawing.Point(310, 100);
            this.lblYakitTuru.Size = new System.Drawing.Size(100, 23);
            this.cmbYakitTuru.Location = new System.Drawing.Point(416, 97);
            this.cmbYakitTuru.Size = new System.Drawing.Size(90, 23);
            this.cmbYakitTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "LPG", "Elektrik", "Hibrit" });

            // lblUretimYili / nudUretimYili
            this.lblUretimYili.Text = "Üretim Yılı:";
            this.lblUretimYili.Location = new System.Drawing.Point(16, 136);
            this.lblUretimYili.Size = new System.Drawing.Size(100, 23);
            this.nudUretimYili.Location = new System.Drawing.Point(132, 133);
            this.nudUretimYili.Size = new System.Drawing.Size(160, 23);
            this.nudUretimYili.Minimum = 1950;
            this.nudUretimYili.Maximum = 2100;
            this.nudUretimYili.Value = 2024;

            // lblVitesTuru / cmbVitesTuru
            this.lblVitesTuru.Text = "Vites Türü:";
            this.lblVitesTuru.Location = new System.Drawing.Point(310, 136);
            this.lblVitesTuru.Size = new System.Drawing.Size(100, 23);
            this.cmbVitesTuru.Location = new System.Drawing.Point(416, 133);
            this.cmbVitesTuru.Size = new System.Drawing.Size(90, 23);
            this.cmbVitesTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });

            // btnAracEkle
            this.btnAracEkle.Text = "Araç Ekle";
            this.btnAracEkle.Location = new System.Drawing.Point(16, 172);
            this.btnAracEkle.Size = new System.Drawing.Size(180, 34);
            this.btnAracEkle.Click += new System.EventHandler(this.btnAracEkle_Click);

            //
            // grpFiltreArama
            //
            this.grpFiltreArama.Text = "Filtre && Arama";
            this.grpFiltreArama.Location = new System.Drawing.Point(12, 245);
            this.grpFiltreArama.Size = new System.Drawing.Size(530, 140);
            this.grpFiltreArama.Controls.Add(this.lblArama);
            this.grpFiltreArama.Controls.Add(this.txtArama);
            this.grpFiltreArama.Controls.Add(this.btnAra);
            this.grpFiltreArama.Controls.Add(this.chkSadeceMusait);
            this.grpFiltreArama.Controls.Add(this.lblGunlukGelir);
            this.grpFiltreArama.Controls.Add(this.btnAracSil);

            this.lblArama.Text = "Ara (Marka/Model):";
            this.lblArama.Location = new System.Drawing.Point(16, 28);
            this.lblArama.Size = new System.Drawing.Size(130, 23);
            this.txtArama.Location = new System.Drawing.Point(16, 50);
            this.txtArama.Size = new System.Drawing.Size(220, 23);
            this.btnAra.Text = "Ara";
            this.btnAra.Location = new System.Drawing.Point(246, 49);
            this.btnAra.Size = new System.Drawing.Size(80, 25);
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);

            this.chkSadeceMusait.Text = "Sadece Müsait Olanlar";
            this.chkSadeceMusait.Location = new System.Drawing.Point(16, 85);
            this.chkSadeceMusait.Size = new System.Drawing.Size(200, 23);
            this.chkSadeceMusait.CheckedChanged += new System.EventHandler(this.chkSadeceMusait_CheckedChanged);

            this.lblGunlukGelir.Text = "Günlük Gelir: 0,00 TL";
            this.lblGunlukGelir.Location = new System.Drawing.Point(340, 28);
            this.lblGunlukGelir.Size = new System.Drawing.Size(170, 40);

            this.btnAracSil.Text = "Seçileni Sil";
            this.btnAracSil.Location = new System.Drawing.Point(340, 85);
            this.btnAracSil.Size = new System.Drawing.Size(150, 30);
            this.btnAracSil.Click += new System.EventHandler(this.btnAracSil_Click);

            //
            // grpKiralama
            //
            this.grpKiralama.Text = "Kiralama";
            this.grpKiralama.Location = new System.Drawing.Point(560, 12);
            this.grpKiralama.Size = new System.Drawing.Size(448, 373);
            this.grpKiralama.Controls.Add(this.lblSecilenAracId);
            this.grpKiralama.Controls.Add(this.txtSecilenAracId);
            this.grpKiralama.Controls.Add(this.lblMusteri);
            this.grpKiralama.Controls.Add(this.txtMusteri);
            this.grpKiralama.Controls.Add(this.lblTelefon);
            this.grpKiralama.Controls.Add(this.txtTelefon);
            this.grpKiralama.Controls.Add(this.lblBaslangic);
            this.grpKiralama.Controls.Add(this.dtpBaslangic);
            this.grpKiralama.Controls.Add(this.lblGunSayisi);
            this.grpKiralama.Controls.Add(this.nudGunSayisi);
            this.grpKiralama.Controls.Add(this.lblToplamUcret);
            this.grpKiralama.Controls.Add(this.btnHesapla);
            this.grpKiralama.Controls.Add(this.btnKirala);
            this.grpKiralama.Controls.Add(this.btnTeslimAl);

            this.lblSecilenAracId.Text = "Seçilen Araç Id:";
            this.lblSecilenAracId.Location = new System.Drawing.Point(16, 28);
            this.lblSecilenAracId.Size = new System.Drawing.Size(120, 23);
            this.txtSecilenAracId.Location = new System.Drawing.Point(150, 25);
            this.txtSecilenAracId.Size = new System.Drawing.Size(120, 23);
            this.txtSecilenAracId.ReadOnly = true;

            this.lblMusteri.Text = "Müşteri Adı Soyadı:";
            this.lblMusteri.Location = new System.Drawing.Point(16, 64);
            this.lblMusteri.Size = new System.Drawing.Size(130, 23);
            this.txtMusteri.Location = new System.Drawing.Point(150, 61);
            this.txtMusteri.Size = new System.Drawing.Size(280, 23);

            this.lblTelefon.Text = "Telefon:";
            this.lblTelefon.Location = new System.Drawing.Point(16, 100);
            this.lblTelefon.Size = new System.Drawing.Size(130, 23);
            this.txtTelefon.Location = new System.Drawing.Point(150, 97);
            this.txtTelefon.Size = new System.Drawing.Size(200, 23);

            this.lblBaslangic.Text = "Başlangıç Tarihi:";
            this.lblBaslangic.Location = new System.Drawing.Point(16, 136);
            this.lblBaslangic.Size = new System.Drawing.Size(130, 23);
            this.dtpBaslangic.Location = new System.Drawing.Point(150, 133);
            this.dtpBaslangic.Size = new System.Drawing.Size(200, 23);
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblGunSayisi.Text = "Gün Sayısı:";
            this.lblGunSayisi.Location = new System.Drawing.Point(16, 172);
            this.lblGunSayisi.Size = new System.Drawing.Size(130, 23);
            this.nudGunSayisi.Location = new System.Drawing.Point(150, 169);
            this.nudGunSayisi.Size = new System.Drawing.Size(100, 23);
            this.nudGunSayisi.Minimum = 1;
            this.nudGunSayisi.Maximum = 365;
            this.nudGunSayisi.Value = 1;

            this.lblToplamUcret.Text = "Toplam Ücret: 0,00 TL";
            this.lblToplamUcret.Location = new System.Drawing.Point(16, 208);
            this.lblToplamUcret.Size = new System.Drawing.Size(400, 25);
            this.lblToplamUcret.Font = new System.Drawing.Font(this.lblToplamUcret.Font, System.Drawing.FontStyle.Bold);

            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.Location = new System.Drawing.Point(16, 244);
            this.btnHesapla.Size = new System.Drawing.Size(120, 34);
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);

            this.btnKirala.Text = "Kirala";
            this.btnKirala.Location = new System.Drawing.Point(150, 244);
            this.btnKirala.Size = new System.Drawing.Size(120, 34);
            this.btnKirala.Click += new System.EventHandler(this.btnKirala_Click);

            this.btnTeslimAl.Text = "Teslim Al";
            this.btnTeslimAl.Location = new System.Drawing.Point(284, 244);
            this.btnTeslimAl.Size = new System.Drawing.Size(120, 34);
            this.btnTeslimAl.Click += new System.EventHandler(this.btnTeslimAl_Click);

            //
            // lblAraclarBaslik / dgvAraclar
            //
            this.lblAraclarBaslik.Text = "Araçlar";
            this.lblAraclarBaslik.Location = new System.Drawing.Point(12, 395);
            this.lblAraclarBaslik.Size = new System.Drawing.Size(200, 20);
            this.lblAraclarBaslik.Font = new System.Drawing.Font(this.lblAraclarBaslik.Font, System.Drawing.FontStyle.Bold);

            this.dgvAraclar.Location = new System.Drawing.Point(12, 418);
            this.dgvAraclar.Size = new System.Drawing.Size(996, 170);
            this.dgvAraclar.AllowUserToAddRows = false;
            this.dgvAraclar.AllowUserToDeleteRows = false;
            this.dgvAraclar.ReadOnly = true;
            this.dgvAraclar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAraclar.MultiSelect = false;
            this.dgvAraclar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAraclar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAraclar_CellClick);

            //
            // lblKiralamalarBaslik / dgvKiralamalar
            //
            this.lblKiralamalarBaslik.Text = "Kiralamalar";
            this.lblKiralamalarBaslik.Location = new System.Drawing.Point(12, 595);
            this.lblKiralamalarBaslik.Size = new System.Drawing.Size(200, 20);
            this.lblKiralamalarBaslik.Font = new System.Drawing.Font(this.lblKiralamalarBaslik.Font, System.Drawing.FontStyle.Bold);

            this.dgvKiralamalar.Location = new System.Drawing.Point(12, 618);
            this.dgvKiralamalar.Size = new System.Drawing.Size(996, 170);
            this.dgvKiralamalar.AllowUserToAddRows = false;
            this.dgvKiralamalar.AllowUserToDeleteRows = false;
            this.dgvKiralamalar.ReadOnly = true;
            this.dgvKiralamalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKiralamalar.MultiSelect = false;
            this.dgvKiralamalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 800);
            this.Text = "Araç Kiralama Otomasyonu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(1036, 839);

            this.Controls.Add(this.grpAracEkleme);
            this.Controls.Add(this.grpFiltreArama);
            this.Controls.Add(this.grpKiralama);
            this.Controls.Add(this.lblAraclarBaslik);
            this.Controls.Add(this.dgvAraclar);
            this.Controls.Add(this.lblKiralamalarBaslik);
            this.Controls.Add(this.dgvKiralamalar);

            this.Load += new System.EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).EndInit();
            this.grpAracEkleme.ResumeLayout(false);
            this.grpAracEkleme.PerformLayout();
            this.grpFiltreArama.ResumeLayout(false);
            this.grpFiltreArama.PerformLayout();
            this.grpKiralama.ResumeLayout(false);
            this.grpKiralama.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
