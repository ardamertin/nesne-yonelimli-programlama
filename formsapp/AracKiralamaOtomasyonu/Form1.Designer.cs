namespace AracKiralamaOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private GroupBox grpAracEkleme;
        private Label lblMarka;
        private TextBox txtMarka;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblRenk;
        private TextBox txtRenk;
        private Label lblUretimYili;
        private NumericUpDown nudUretimYili;
        private Label lblGunlukUcret;
        private TextBox txtGunlukUcret;
        private Label lblKapiSayisi;
        private NumericUpDown nudKapiSayisi;
        private Label lblYakitTuru;
        private ComboBox cmbYakitTuru;
        private Label lblVitesTuru;
        private ComboBox cmbVitesTuru;
        private Button btnAracEkle;

        private GroupBox grpFiltreArama;
        private Label lblArama;
        private TextBox txtArama;
        private Button btnAra;
        private CheckBox chkSadeceMusait;
        private Label lblGunlukGelir;

        private GroupBox grpKiralama;
        private Label lblSecilenAracId;
        private TextBox txtSecilenAracId;
        private Label lblMusteri;
        private TextBox txtMusteri;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblGunSayisi;
        private NumericUpDown nudGunSayisi;
        private Label lblToplamUcret;
        private Button btnHesapla;
        private Button btnKirala;
        private Button btnTeslimAl;

        private DataGridView dgvAraclar;
        private DataGridView dgvKiralamalar;

        private void InitializeComponent()
        {
            this.grpAracEkleme = new GroupBox();
            this.lblMarka = new Label();
            this.txtMarka = new TextBox();
            this.lblModel = new Label();
            this.txtModel = new TextBox();
            this.lblRenk = new Label();
            this.txtRenk = new TextBox();
            this.lblUretimYili = new Label();
            this.nudUretimYili = new NumericUpDown();
            this.lblGunlukUcret = new Label();
            this.txtGunlukUcret = new TextBox();
            this.lblKapiSayisi = new Label();
            this.nudKapiSayisi = new NumericUpDown();
            this.lblYakitTuru = new Label();
            this.cmbYakitTuru = new ComboBox();
            this.lblVitesTuru = new Label();
            this.cmbVitesTuru = new ComboBox();
            this.btnAracEkle = new Button();

            this.grpFiltreArama = new GroupBox();
            this.lblArama = new Label();
            this.txtArama = new TextBox();
            this.btnAra = new Button();
            this.chkSadeceMusait = new CheckBox();
            this.lblGunlukGelir = new Label();

            this.grpKiralama = new GroupBox();
            this.lblSecilenAracId = new Label();
            this.txtSecilenAracId = new TextBox();
            this.lblMusteri = new Label();
            this.txtMusteri = new TextBox();
            this.lblTelefon = new Label();
            this.txtTelefon = new TextBox();
            this.lblBaslangic = new Label();
            this.dtpBaslangic = new DateTimePicker();
            this.lblGunSayisi = new Label();
            this.nudGunSayisi = new NumericUpDown();
            this.lblToplamUcret = new Label();
            this.btnHesapla = new Button();
            this.btnKirala = new Button();
            this.btnTeslimAl = new Button();

            this.dgvAraclar = new DataGridView();
            this.dgvKiralamalar = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).BeginInit();
            this.SuspendLayout();

            // ===================== grpAracEkleme =====================
            this.lblMarka.Location = new Point(20, 30);
            this.lblMarka.Size = new Size(90, 23);
            this.lblMarka.Text = "Marka:";

            this.txtMarka.Location = new Point(120, 27);
            this.txtMarka.Size = new Size(220, 23);

            this.lblModel.Location = new Point(20, 60);
            this.lblModel.Size = new Size(90, 23);
            this.lblModel.Text = "Model:";

            this.txtModel.Location = new Point(120, 57);
            this.txtModel.Size = new Size(220, 23);

            this.lblRenk.Location = new Point(20, 90);
            this.lblRenk.Size = new Size(90, 23);
            this.lblRenk.Text = "Renk:";

            this.txtRenk.Location = new Point(120, 87);
            this.txtRenk.Size = new Size(220, 23);

            this.lblUretimYili.Location = new Point(20, 120);
            this.lblUretimYili.Size = new Size(90, 23);
            this.lblUretimYili.Text = "Üretim Yılı:";

            this.nudUretimYili.Location = new Point(120, 117);
            this.nudUretimYili.Size = new Size(220, 23);
            this.nudUretimYili.Minimum = 1950;
            this.nudUretimYili.Maximum = 2100;
            this.nudUretimYili.Value = 2024;

            this.lblGunlukUcret.Location = new Point(20, 150);
            this.lblGunlukUcret.Size = new Size(90, 23);
            this.lblGunlukUcret.Text = "Günlük Ücret:";

            this.txtGunlukUcret.Location = new Point(120, 147);
            this.txtGunlukUcret.Size = new Size(220, 23);

            this.lblKapiSayisi.Location = new Point(20, 180);
            this.lblKapiSayisi.Size = new Size(90, 23);
            this.lblKapiSayisi.Text = "Kapı Sayısı:";

            this.nudKapiSayisi.Location = new Point(120, 177);
            this.nudKapiSayisi.Size = new Size(220, 23);
            this.nudKapiSayisi.Minimum = 2;
            this.nudKapiSayisi.Maximum = 6;
            this.nudKapiSayisi.Value = 4;

            this.lblYakitTuru.Location = new Point(20, 210);
            this.lblYakitTuru.Size = new Size(90, 23);
            this.lblYakitTuru.Text = "Yakıt Türü:";

            this.cmbYakitTuru.Location = new Point(120, 207);
            this.cmbYakitTuru.Size = new Size(220, 23);
            this.cmbYakitTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });

            this.lblVitesTuru.Location = new Point(20, 240);
            this.lblVitesTuru.Size = new Size(90, 23);
            this.lblVitesTuru.Text = "Vites Türü:";

            this.cmbVitesTuru.Location = new Point(120, 237);
            this.cmbVitesTuru.Size = new Size(220, 23);
            this.cmbVitesTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });

            this.btnAracEkle.Location = new Point(120, 275);
            this.btnAracEkle.Size = new Size(140, 32);
            this.btnAracEkle.Text = "Araç Ekle";
            this.btnAracEkle.Click += new EventHandler(this.btnAracEkle_Click);

            this.grpAracEkleme.Location = new Point(12, 12);
            this.grpAracEkleme.Size = new Size(380, 325);
            this.grpAracEkleme.Text = "Araç Ekleme";
            this.grpAracEkleme.Controls.Add(this.lblMarka);
            this.grpAracEkleme.Controls.Add(this.txtMarka);
            this.grpAracEkleme.Controls.Add(this.lblModel);
            this.grpAracEkleme.Controls.Add(this.txtModel);
            this.grpAracEkleme.Controls.Add(this.lblRenk);
            this.grpAracEkleme.Controls.Add(this.txtRenk);
            this.grpAracEkleme.Controls.Add(this.lblUretimYili);
            this.grpAracEkleme.Controls.Add(this.nudUretimYili);
            this.grpAracEkleme.Controls.Add(this.lblGunlukUcret);
            this.grpAracEkleme.Controls.Add(this.txtGunlukUcret);
            this.grpAracEkleme.Controls.Add(this.lblKapiSayisi);
            this.grpAracEkleme.Controls.Add(this.nudKapiSayisi);
            this.grpAracEkleme.Controls.Add(this.lblYakitTuru);
            this.grpAracEkleme.Controls.Add(this.cmbYakitTuru);
            this.grpAracEkleme.Controls.Add(this.lblVitesTuru);
            this.grpAracEkleme.Controls.Add(this.cmbVitesTuru);
            this.grpAracEkleme.Controls.Add(this.btnAracEkle);

            // ===================== grpFiltreArama =====================
            this.lblArama.Location = new Point(20, 30);
            this.lblArama.Size = new Size(70, 23);
            this.lblArama.Text = "Ara:";

            this.txtArama.Location = new Point(95, 27);
            this.txtArama.Size = new Size(200, 23);

            this.btnAra.Location = new Point(305, 26);
            this.btnAra.Size = new Size(80, 25);
            this.btnAra.Text = "Ara";
            this.btnAra.Click += new EventHandler(this.btnAra_Click);

            this.chkSadeceMusait.Location = new Point(20, 65);
            this.chkSadeceMusait.Size = new Size(170, 23);
            this.chkSadeceMusait.Text = "Sadece Müsait Olanlar";
            this.chkSadeceMusait.CheckedChanged += new EventHandler(this.chkSadeceMusait_CheckedChanged);

            this.lblGunlukGelir.Location = new Point(20, 95);
            this.lblGunlukGelir.Size = new Size(360, 23);
            this.lblGunlukGelir.Text = "Günlük Gelir: 0,00 ₺";
            this.lblGunlukGelir.Font = new Font(this.lblGunlukGelir.Font, FontStyle.Bold);

            this.grpFiltreArama.Location = new Point(404, 12);
            this.grpFiltreArama.Size = new Size(400, 135);
            this.grpFiltreArama.Text = "Filtre && Arama";
            this.grpFiltreArama.Controls.Add(this.lblArama);
            this.grpFiltreArama.Controls.Add(this.txtArama);
            this.grpFiltreArama.Controls.Add(this.btnAra);
            this.grpFiltreArama.Controls.Add(this.chkSadeceMusait);
            this.grpFiltreArama.Controls.Add(this.lblGunlukGelir);

            // ===================== grpKiralama =====================
            this.lblSecilenAracId.Location = new Point(20, 30);
            this.lblSecilenAracId.Size = new Size(110, 23);
            this.lblSecilenAracId.Text = "Seçilen Araç Id:";

            this.txtSecilenAracId.Location = new Point(140, 27);
            this.txtSecilenAracId.Size = new Size(100, 23);
            this.txtSecilenAracId.ReadOnly = true;

            this.lblMusteri.Location = new Point(20, 60);
            this.lblMusteri.Size = new Size(110, 23);
            this.lblMusteri.Text = "Müşteri Ad Soyad:";

            this.txtMusteri.Location = new Point(140, 57);
            this.txtMusteri.Size = new Size(240, 23);

            this.lblTelefon.Location = new Point(20, 90);
            this.lblTelefon.Size = new Size(110, 23);
            this.lblTelefon.Text = "Telefon:";

            this.txtTelefon.Location = new Point(140, 87);
            this.txtTelefon.Size = new Size(240, 23);

            this.lblBaslangic.Location = new Point(20, 120);
            this.lblBaslangic.Size = new Size(110, 23);
            this.lblBaslangic.Text = "Başlangıç Tarihi:";

            this.dtpBaslangic.Location = new Point(140, 117);
            this.dtpBaslangic.Size = new Size(240, 23);
            this.dtpBaslangic.Format = DateTimePickerFormat.Short;

            this.lblGunSayisi.Location = new Point(20, 150);
            this.lblGunSayisi.Size = new Size(110, 23);
            this.lblGunSayisi.Text = "Gün Sayısı:";

            this.nudGunSayisi.Location = new Point(140, 147);
            this.nudGunSayisi.Size = new Size(240, 23);
            this.nudGunSayisi.Minimum = 0;
            this.nudGunSayisi.Maximum = 365;

            this.lblToplamUcret.Location = new Point(20, 180);
            this.lblToplamUcret.Size = new Size(360, 23);
            this.lblToplamUcret.Text = "Toplam Ücret: 0,00 ₺";
            this.lblToplamUcret.Font = new Font(this.lblToplamUcret.Font, FontStyle.Bold);

            this.btnHesapla.Location = new Point(20, 215);
            this.btnHesapla.Size = new Size(110, 32);
            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.Click += new EventHandler(this.btnHesapla_Click);

            this.btnKirala.Location = new Point(140, 215);
            this.btnKirala.Size = new Size(110, 32);
            this.btnKirala.Text = "Kirala";
            this.btnKirala.Click += new EventHandler(this.btnKirala_Click);

            this.btnTeslimAl.Location = new Point(260, 215);
            this.btnTeslimAl.Size = new Size(120, 32);
            this.btnTeslimAl.Text = "Teslim Al";
            this.btnTeslimAl.Click += new EventHandler(this.btnTeslimAl_Click);

            this.grpKiralama.Location = new Point(404, 155);
            this.grpKiralama.Size = new Size(400, 265);
            this.grpKiralama.Text = "Kiralama Bölümü";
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

            // ===================== dgvAraclar =====================
            this.dgvAraclar.Location = new Point(12, 345);
            this.dgvAraclar.Size = new Size(792, 180);
            this.dgvAraclar.AllowUserToAddRows = false;
            this.dgvAraclar.AllowUserToDeleteRows = false;
            this.dgvAraclar.ReadOnly = true;
            this.dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAraclar.MultiSelect = false;
            this.dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAraclar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvAraclar.SelectionChanged += new EventHandler(this.dgvAraclar_SelectionChanged);

            // ===================== dgvKiralamalar =====================
            this.dgvKiralamalar.Location = new Point(12, 540);
            this.dgvKiralamalar.Size = new Size(792, 180);
            this.dgvKiralamalar.AllowUserToAddRows = false;
            this.dgvKiralamalar.AllowUserToDeleteRows = false;
            this.dgvKiralamalar.ReadOnly = true;
            this.dgvKiralamalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvKiralamalar.MultiSelect = false;
            this.dgvKiralamalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKiralamalar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // ===================== Form1 =====================
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(816, 735);
            this.Controls.Add(this.grpAracEkleme);
            this.Controls.Add(this.grpFiltreArama);
            this.Controls.Add(this.grpKiralama);
            this.Controls.Add(this.dgvAraclar);
            this.Controls.Add(this.dgvKiralamalar);
            this.Text = "Araç Kiralama Otomasyonu";
            this.MinimumSize = new Size(832, 774);
            this.Load += new EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
