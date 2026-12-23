namespace TeknikServisTakip.Forms
{
    partial class FrmTakip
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblToplam = new Label();
            lblBekliyor = new Label();
            lblInceleniyor = new Label();
            lblParcaBekliyor = new Label();
            lblTamamlandi = new Label();
            lblDurumFiltre = new Label();
            cmbDurumFiltre = new ComboBox();
            lblAra = new Label();
            txtAra = new TextBox();
            lblKayitSayisi = new Label();
            dgvIsEmirleri = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colCihaz = new DataGridViewTextBoxColumn();
            colSeriNo = new DataGridViewTextBoxColumn();
            colAriza = new DataGridViewTextBoxColumn();
            colPersonel = new DataGridViewTextBoxColumn();
            colTarih = new DataGridViewTextBoxColumn();
            colUcret = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colYapilanIslem = new DataGridViewTextBoxColumn();
            grpGuncelle = new GroupBox();
            lblDetay = new Label();
            lblYeniDurum = new Label();
            cmbYeniDurum = new ComboBox();
            lblYapilanIslem = new Label();
            txtYapilanIslem = new TextBox();
            btnGuncelle = new Button();
            grpGuncelle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIsEmirleri).BeginInit();
            SuspendLayout();
            // 
            // lblToplam
            // 
            lblToplam.Location = new Point(12, 12);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(186, 52);
            lblToplam.TabIndex = 0;
            lblToplam.BackColor = Color.Gainsboro;
            lblToplam.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblToplam.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBekliyor
            // 
            lblBekliyor.Location = new Point(209, 12);
            lblBekliyor.Name = "lblBekliyor";
            lblBekliyor.Size = new Size(186, 52);
            lblBekliyor.TabIndex = 1;
            lblBekliyor.BackColor = Color.LightYellow;
            lblBekliyor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBekliyor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInceleniyor
            // 
            lblInceleniyor.Location = new Point(407, 12);
            lblInceleniyor.Name = "lblInceleniyor";
            lblInceleniyor.Size = new Size(186, 52);
            lblInceleniyor.TabIndex = 2;
            lblInceleniyor.BackColor = Color.LightBlue;
            lblInceleniyor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInceleniyor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblParcaBekliyor
            // 
            lblParcaBekliyor.Location = new Point(604, 12);
            lblParcaBekliyor.Name = "lblParcaBekliyor";
            lblParcaBekliyor.Size = new Size(186, 52);
            lblParcaBekliyor.TabIndex = 3;
            lblParcaBekliyor.BackColor = Color.PeachPuff;
            lblParcaBekliyor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblParcaBekliyor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTamamlandi
            // 
            lblTamamlandi.Location = new Point(802, 12);
            lblTamamlandi.Name = "lblTamamlandi";
            lblTamamlandi.Size = new Size(186, 52);
            lblTamamlandi.TabIndex = 4;
            lblTamamlandi.BackColor = Color.LightGreen;
            lblTamamlandi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTamamlandi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDurumFiltre
            // 
            lblDurumFiltre.AutoSize = true;
            lblDurumFiltre.Location = new Point(12, 83);
            lblDurumFiltre.Name = "lblDurumFiltre";
            lblDurumFiltre.TabIndex = 5;
            lblDurumFiltre.Text = "Durum:";
            // 
            // cmbDurumFiltre
            // 
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.Location = new Point(65, 80);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(170, 23);
            cmbDurumFiltre.TabIndex = 6;
            cmbDurumFiltre.SelectedIndexChanged += cmbDurumFiltre_SelectedIndexChanged;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(265, 83);
            lblAra.Name = "lblAra";
            lblAra.TabIndex = 7;
            lblAra.Text = "Müşteri adı veya seri no:";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(415, 80);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(250, 23);
            txtAra.TabIndex = 8;
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // lblKayitSayisi
            // 
            lblKayitSayisi.Location = new Point(802, 83);
            lblKayitSayisi.Name = "lblKayitSayisi";
            lblKayitSayisi.Size = new Size(186, 19);
            lblKayitSayisi.TabIndex = 9;
            lblKayitSayisi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvIsEmirleri
            // 
            dgvIsEmirleri.AllowUserToAddRows = false;
            dgvIsEmirleri.AllowUserToDeleteRows = false;
            dgvIsEmirleri.AllowUserToResizeRows = false;
            dgvIsEmirleri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIsEmirleri.BackgroundColor = SystemColors.Window;
            dgvIsEmirleri.MultiSelect = false;
            dgvIsEmirleri.ReadOnly = true;
            dgvIsEmirleri.RowHeadersVisible = false;
            dgvIsEmirleri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIsEmirleri.Columns.AddRange(new DataGridViewColumn[] { colId, colMusteri, colCihaz, colSeriNo, colAriza, colPersonel, colTarih, colUcret, colDurum, colYapilanIslem });
            dgvIsEmirleri.Location = new Point(12, 114);
            dgvIsEmirleri.Name = "dgvIsEmirleri";
            dgvIsEmirleri.Size = new Size(976, 300);
            dgvIsEmirleri.TabIndex = 10;
            dgvIsEmirleri.SelectionChanged += dgvIsEmirleri_SelectionChanged;
            // 
            // colId
            // 
            colId.FillWeight = 30F;
            colId.HeaderText = "No";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colMusteri
            // 
            colMusteri.FillWeight = 85F;
            colMusteri.HeaderText = "Müşteri";
            colMusteri.Name = "colMusteri";
            colMusteri.ReadOnly = true;
            // 
            // colCihaz
            // 
            colCihaz.FillWeight = 115F;
            colCihaz.HeaderText = "Cihaz";
            colCihaz.Name = "colCihaz";
            colCihaz.ReadOnly = true;
            // 
            // colSeriNo
            // 
            colSeriNo.FillWeight = 75F;
            colSeriNo.HeaderText = "Seri No";
            colSeriNo.Name = "colSeriNo";
            colSeriNo.ReadOnly = true;
            // 
            // colAriza
            // 
            colAriza.FillWeight = 170F;
            colAriza.HeaderText = "Arıza";
            colAriza.Name = "colAriza";
            colAriza.ReadOnly = true;
            // 
            // colPersonel
            // 
            colPersonel.FillWeight = 80F;
            colPersonel.HeaderText = "Personel";
            colPersonel.Name = "colPersonel";
            colPersonel.ReadOnly = true;
            // 
            // colTarih
            // 
            colTarih.DefaultCellStyle.Format = "dd.MM.yyyy";
            colTarih.FillWeight = 75F;
            colTarih.HeaderText = "Teslim Tarihi";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colUcret
            // 
            colUcret.DefaultCellStyle.Format = "N2";
            colUcret.FillWeight = 65F;
            colUcret.HeaderText = "Ücret (TL)";
            colUcret.Name = "colUcret";
            colUcret.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.FillWeight = 85F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // colYapilanIslem
            // 
            colYapilanIslem.FillWeight = 130F;
            colYapilanIslem.HeaderText = "Yapılan İşlem";
            colYapilanIslem.Name = "colYapilanIslem";
            colYapilanIslem.ReadOnly = true;
            // 
            // grpGuncelle
            // 
            grpGuncelle.Controls.Add(lblDetay);
            grpGuncelle.Controls.Add(lblYeniDurum);
            grpGuncelle.Controls.Add(cmbYeniDurum);
            grpGuncelle.Controls.Add(lblYapilanIslem);
            grpGuncelle.Controls.Add(txtYapilanIslem);
            grpGuncelle.Controls.Add(btnGuncelle);
            grpGuncelle.Location = new Point(12, 424);
            grpGuncelle.Name = "grpGuncelle";
            grpGuncelle.Size = new Size(976, 185);
            grpGuncelle.TabIndex = 11;
            grpGuncelle.TabStop = false;
            grpGuncelle.Text = "Seçili İş Emri";
            // 
            // lblDetay
            // 
            lblDetay.Location = new Point(16, 26);
            lblDetay.Name = "lblDetay";
            lblDetay.Size = new Size(944, 40);
            lblDetay.TabIndex = 0;
            // 
            // lblYeniDurum
            // 
            lblYeniDurum.AutoSize = true;
            lblYeniDurum.Location = new Point(16, 79);
            lblYeniDurum.Name = "lblYeniDurum";
            lblYeniDurum.TabIndex = 1;
            lblYeniDurum.Text = "Yeni durum:";
            // 
            // cmbYeniDurum
            // 
            cmbYeniDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYeniDurum.Location = new Point(115, 76);
            cmbYeniDurum.Name = "cmbYeniDurum";
            cmbYeniDurum.Size = new Size(200, 23);
            cmbYeniDurum.TabIndex = 2;
            // 
            // lblYapilanIslem
            // 
            lblYapilanIslem.AutoSize = true;
            lblYapilanIslem.Location = new Point(16, 113);
            lblYapilanIslem.Name = "lblYapilanIslem";
            lblYapilanIslem.TabIndex = 3;
            lblYapilanIslem.Text = "Yapılan işlem:";
            // 
            // txtYapilanIslem
            // 
            txtYapilanIslem.Location = new Point(115, 110);
            txtYapilanIslem.Name = "txtYapilanIslem";
            txtYapilanIslem.Size = new Size(690, 60);
            txtYapilanIslem.TabIndex = 4;
            txtYapilanIslem.Multiline = true;
            txtYapilanIslem.ScrollBars = ScrollBars.Vertical;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(820, 110);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(140, 60);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // FrmTakip
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 621);
            Controls.Add(lblToplam);
            Controls.Add(lblBekliyor);
            Controls.Add(lblInceleniyor);
            Controls.Add(lblParcaBekliyor);
            Controls.Add(lblTamamlandi);
            Controls.Add(lblDurumFiltre);
            Controls.Add(cmbDurumFiltre);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(lblKayitSayisi);
            Controls.Add(dgvIsEmirleri);
            Controls.Add(grpGuncelle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmTakip";
            StartPosition = FormStartPosition.CenterParent;
            Text = "İş Emri Takip";
            Load += FrmTakip_Load;
            grpGuncelle.ResumeLayout(false);
            grpGuncelle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIsEmirleri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblToplam;
        private Label lblBekliyor;
        private Label lblInceleniyor;
        private Label lblParcaBekliyor;
        private Label lblTamamlandi;
        private Label lblDurumFiltre;
        private ComboBox cmbDurumFiltre;
        private Label lblAra;
        private TextBox txtAra;
        private Label lblKayitSayisi;
        private DataGridView dgvIsEmirleri;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colCihaz;
        private DataGridViewTextBoxColumn colSeriNo;
        private DataGridViewTextBoxColumn colAriza;
        private DataGridViewTextBoxColumn colPersonel;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colUcret;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colYapilanIslem;
        private GroupBox grpGuncelle;
        private Label lblDetay;
        private Label lblYeniDurum;
        private ComboBox cmbYeniDurum;
        private Label lblYapilanIslem;
        private TextBox txtYapilanIslem;
        private Button btnGuncelle;
    }
}
