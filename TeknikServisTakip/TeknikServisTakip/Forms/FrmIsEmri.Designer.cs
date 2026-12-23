namespace TeknikServisTakip.Forms
{
    partial class FrmIsEmri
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
            grpSecim = new GroupBox();
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            lblPersonel = new Label();
            cmbPersonel = new ComboBox();
            grpCihaz = new GroupBox();
            lblCihaz = new Label();
            cmbCihaz = new ComboBox();
            lblCihazTuru = new Label();
            cmbCihazTuru = new ComboBox();
            lblSeriNo = new Label();
            txtSeriNo = new TextBox();
            lblMarka = new Label();
            txtMarka = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblRam = new Label();
            txtRam = new TextBox();
            lblIslemci = new Label();
            txtIslemci = new TextBox();
            lblIsletimSistemi = new Label();
            txtIsletimSistemi = new TextBox();
            lblTabletNotu = new Label();
            grpIsEmri = new GroupBox();
            lblAriza = new Label();
            txtAriza = new TextBox();
            lblTeslimTarihi = new Label();
            dtpTeslimTarihi = new DateTimePicker();
            lblUcret = new Label();
            txtUcret = new TextBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            lblYapilanIslem = new Label();
            txtYapilanIslem = new TextBox();
            btnKaydet = new Button();
            btnTemizle = new Button();
            grpSecim.SuspendLayout();
            grpCihaz.SuspendLayout();
            grpIsEmri.SuspendLayout();
            SuspendLayout();
            // 
            // grpSecim
            // 
            grpSecim.Controls.Add(lblMusteri);
            grpSecim.Controls.Add(cmbMusteri);
            grpSecim.Controls.Add(lblPersonel);
            grpSecim.Controls.Add(cmbPersonel);
            grpSecim.Location = new Point(12, 12);
            grpSecim.Name = "grpSecim";
            grpSecim.Size = new Size(680, 68);
            grpSecim.TabIndex = 0;
            grpSecim.TabStop = false;
            grpSecim.Text = "Müşteri ve Personel";
            // 
            // lblMusteri
            // 
            lblMusteri.AutoSize = true;
            lblMusteri.Location = new Point(16, 31);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.TabIndex = 0;
            lblMusteri.Text = "Müşteri:";
            // 
            // cmbMusteri
            // 
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.Location = new Point(110, 28);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(215, 23);
            cmbMusteri.TabIndex = 1;
            cmbMusteri.SelectedIndexChanged += cmbMusteri_SelectedIndexChanged;
            // 
            // lblPersonel
            // 
            lblPersonel.AutoSize = true;
            lblPersonel.Location = new Point(350, 31);
            lblPersonel.Name = "lblPersonel";
            lblPersonel.TabIndex = 2;
            lblPersonel.Text = "Personel:";
            // 
            // cmbPersonel
            // 
            cmbPersonel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonel.Location = new Point(450, 28);
            cmbPersonel.Name = "cmbPersonel";
            cmbPersonel.Size = new Size(215, 23);
            cmbPersonel.TabIndex = 3;
            // 
            // grpCihaz
            // 
            grpCihaz.Controls.Add(lblCihaz);
            grpCihaz.Controls.Add(cmbCihaz);
            grpCihaz.Controls.Add(lblCihazTuru);
            grpCihaz.Controls.Add(cmbCihazTuru);
            grpCihaz.Controls.Add(lblSeriNo);
            grpCihaz.Controls.Add(txtSeriNo);
            grpCihaz.Controls.Add(lblMarka);
            grpCihaz.Controls.Add(txtMarka);
            grpCihaz.Controls.Add(lblModel);
            grpCihaz.Controls.Add(txtModel);
            grpCihaz.Controls.Add(lblRam);
            grpCihaz.Controls.Add(txtRam);
            grpCihaz.Controls.Add(lblIslemci);
            grpCihaz.Controls.Add(txtIslemci);
            grpCihaz.Controls.Add(lblIsletimSistemi);
            grpCihaz.Controls.Add(txtIsletimSistemi);
            grpCihaz.Controls.Add(lblTabletNotu);
            grpCihaz.Location = new Point(12, 90);
            grpCihaz.Name = "grpCihaz";
            grpCihaz.Size = new Size(680, 196);
            grpCihaz.TabIndex = 1;
            grpCihaz.TabStop = false;
            grpCihaz.Text = "Cihaz";
            // 
            // lblCihaz
            // 
            lblCihaz.AutoSize = true;
            lblCihaz.Location = new Point(16, 31);
            lblCihaz.Name = "lblCihaz";
            lblCihaz.TabIndex = 0;
            lblCihaz.Text = "Cihaz:";
            // 
            // cmbCihaz
            // 
            cmbCihaz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCihaz.Location = new Point(110, 28);
            cmbCihaz.Name = "cmbCihaz";
            cmbCihaz.Size = new Size(555, 23);
            cmbCihaz.TabIndex = 1;
            cmbCihaz.SelectedIndexChanged += cmbCihaz_SelectedIndexChanged;
            // 
            // lblCihazTuru
            // 
            lblCihazTuru.AutoSize = true;
            lblCihazTuru.Location = new Point(16, 65);
            lblCihazTuru.Name = "lblCihazTuru";
            lblCihazTuru.TabIndex = 2;
            lblCihazTuru.Text = "Cihaz türü:";
            // 
            // cmbCihazTuru
            // 
            cmbCihazTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCihazTuru.Location = new Point(110, 62);
            cmbCihazTuru.Name = "cmbCihazTuru";
            cmbCihazTuru.Size = new Size(215, 23);
            cmbCihazTuru.TabIndex = 3;
            cmbCihazTuru.SelectedIndexChanged += cmbCihazTuru_SelectedIndexChanged;
            // 
            // lblSeriNo
            // 
            lblSeriNo.AutoSize = true;
            lblSeriNo.Location = new Point(350, 65);
            lblSeriNo.Name = "lblSeriNo";
            lblSeriNo.TabIndex = 4;
            lblSeriNo.Text = "Seri no:";
            // 
            // txtSeriNo
            // 
            txtSeriNo.Location = new Point(450, 62);
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(215, 23);
            txtSeriNo.TabIndex = 5;
            txtSeriNo.MaxLength = 30;
            // 
            // lblMarka
            // 
            lblMarka.AutoSize = true;
            lblMarka.Location = new Point(16, 99);
            lblMarka.Name = "lblMarka";
            lblMarka.TabIndex = 6;
            lblMarka.Text = "Marka:";
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(110, 96);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(215, 23);
            txtMarka.TabIndex = 7;
            txtMarka.MaxLength = 50;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(350, 99);
            lblModel.Name = "lblModel";
            lblModel.TabIndex = 8;
            lblModel.Text = "Model:";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(450, 96);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(215, 23);
            txtModel.TabIndex = 9;
            txtModel.MaxLength = 50;
            // 
            // lblRam
            // 
            lblRam.AutoSize = true;
            lblRam.Location = new Point(16, 133);
            lblRam.Name = "lblRam";
            lblRam.TabIndex = 10;
            lblRam.Text = "RAM (GB):";
            // 
            // txtRam
            // 
            txtRam.Location = new Point(110, 130);
            txtRam.Name = "txtRam";
            txtRam.Size = new Size(215, 23);
            txtRam.TabIndex = 11;
            // 
            // lblIslemci
            // 
            lblIslemci.AutoSize = true;
            lblIslemci.Location = new Point(350, 133);
            lblIslemci.Name = "lblIslemci";
            lblIslemci.TabIndex = 12;
            lblIslemci.Text = "İşlemci:";
            // 
            // txtIslemci
            // 
            txtIslemci.Location = new Point(450, 130);
            txtIslemci.Name = "txtIslemci";
            txtIslemci.Size = new Size(215, 23);
            txtIslemci.TabIndex = 13;
            txtIslemci.MaxLength = 50;
            // 
            // lblIsletimSistemi
            // 
            lblIsletimSistemi.AutoSize = true;
            lblIsletimSistemi.Location = new Point(16, 167);
            lblIsletimSistemi.Name = "lblIsletimSistemi";
            lblIsletimSistemi.TabIndex = 14;
            lblIsletimSistemi.Text = "İşletim sistemi:";
            // 
            // txtIsletimSistemi
            // 
            txtIsletimSistemi.Location = new Point(110, 164);
            txtIsletimSistemi.Name = "txtIsletimSistemi";
            txtIsletimSistemi.Size = new Size(215, 23);
            txtIsletimSistemi.TabIndex = 15;
            txtIsletimSistemi.MaxLength = 50;
            // 
            // lblTabletNotu
            // 
            lblTabletNotu.AutoSize = true;
            lblTabletNotu.Location = new Point(350, 167);
            lblTabletNotu.Name = "lblTabletNotu";
            lblTabletNotu.TabIndex = 16;
            lblTabletNotu.Text = "Tabletler Telefon türüyle kaydedilir.";
            lblTabletNotu.ForeColor = SystemColors.GrayText;
            // 
            // grpIsEmri
            // 
            grpIsEmri.Controls.Add(lblAriza);
            grpIsEmri.Controls.Add(txtAriza);
            grpIsEmri.Controls.Add(lblTeslimTarihi);
            grpIsEmri.Controls.Add(dtpTeslimTarihi);
            grpIsEmri.Controls.Add(lblUcret);
            grpIsEmri.Controls.Add(txtUcret);
            grpIsEmri.Controls.Add(lblDurum);
            grpIsEmri.Controls.Add(cmbDurum);
            grpIsEmri.Controls.Add(lblYapilanIslem);
            grpIsEmri.Controls.Add(txtYapilanIslem);
            grpIsEmri.Location = new Point(12, 296);
            grpIsEmri.Name = "grpIsEmri";
            grpIsEmri.Size = new Size(680, 214);
            grpIsEmri.TabIndex = 2;
            grpIsEmri.TabStop = false;
            grpIsEmri.Text = "Arıza ve Ücret";
            // 
            // lblAriza
            // 
            lblAriza.AutoSize = true;
            lblAriza.Location = new Point(16, 31);
            lblAriza.Name = "lblAriza";
            lblAriza.TabIndex = 0;
            lblAriza.Text = "Arıza:";
            // 
            // txtAriza
            // 
            txtAriza.Location = new Point(110, 28);
            txtAriza.Name = "txtAriza";
            txtAriza.Size = new Size(555, 60);
            txtAriza.TabIndex = 1;
            txtAriza.Multiline = true;
            txtAriza.ScrollBars = ScrollBars.Vertical;
            // 
            // lblTeslimTarihi
            // 
            lblTeslimTarihi.AutoSize = true;
            lblTeslimTarihi.Location = new Point(16, 103);
            lblTeslimTarihi.Name = "lblTeslimTarihi";
            lblTeslimTarihi.TabIndex = 2;
            lblTeslimTarihi.Text = "Teslim tarihi:";
            // 
            // dtpTeslimTarihi
            // 
            dtpTeslimTarihi.Location = new Point(110, 100);
            dtpTeslimTarihi.Name = "dtpTeslimTarihi";
            dtpTeslimTarihi.Size = new Size(215, 23);
            dtpTeslimTarihi.TabIndex = 3;
            dtpTeslimTarihi.Format = DateTimePickerFormat.Short;
            // 
            // lblUcret
            // 
            lblUcret.AutoSize = true;
            lblUcret.Location = new Point(350, 103);
            lblUcret.Name = "lblUcret";
            lblUcret.TabIndex = 4;
            lblUcret.Text = "Ücret (TL):";
            // 
            // txtUcret
            // 
            txtUcret.Location = new Point(450, 100);
            txtUcret.Name = "txtUcret";
            txtUcret.Size = new Size(215, 23);
            txtUcret.TabIndex = 5;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(16, 137);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 6;
            lblDurum.Text = "Durum:";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.Location = new Point(110, 134);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(215, 23);
            cmbDurum.TabIndex = 7;
            // 
            // lblYapilanIslem
            // 
            lblYapilanIslem.AutoSize = true;
            lblYapilanIslem.Location = new Point(16, 171);
            lblYapilanIslem.Name = "lblYapilanIslem";
            lblYapilanIslem.TabIndex = 8;
            lblYapilanIslem.Text = "Yapılan işlem:";
            // 
            // txtYapilanIslem
            // 
            txtYapilanIslem.Location = new Point(110, 168);
            txtYapilanIslem.Name = "txtYapilanIslem";
            txtYapilanIslem.Size = new Size(555, 23);
            txtYapilanIslem.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(462, 522);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 32);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(582, 522);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(110, 32);
            btnTemizle.TabIndex = 4;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // FrmIsEmri
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(704, 566);
            Controls.Add(grpSecim);
            Controls.Add(grpCihaz);
            Controls.Add(grpIsEmri);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmIsEmri";
            StartPosition = FormStartPosition.CenterParent;
            Text = "İş Emri Oluştur";
            Load += FrmIsEmri_Load;
            grpSecim.ResumeLayout(false);
            grpSecim.PerformLayout();
            grpCihaz.ResumeLayout(false);
            grpCihaz.PerformLayout();
            grpIsEmri.ResumeLayout(false);
            grpIsEmri.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpSecim;
        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblPersonel;
        private ComboBox cmbPersonel;
        private GroupBox grpCihaz;
        private Label lblCihaz;
        private ComboBox cmbCihaz;
        private Label lblCihazTuru;
        private ComboBox cmbCihazTuru;
        private Label lblSeriNo;
        private TextBox txtSeriNo;
        private Label lblMarka;
        private TextBox txtMarka;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblRam;
        private TextBox txtRam;
        private Label lblIslemci;
        private TextBox txtIslemci;
        private Label lblIsletimSistemi;
        private TextBox txtIsletimSistemi;
        private Label lblTabletNotu;
        private GroupBox grpIsEmri;
        private Label lblAriza;
        private TextBox txtAriza;
        private Label lblTeslimTarihi;
        private DateTimePicker dtpTeslimTarihi;
        private Label lblUcret;
        private TextBox txtUcret;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Label lblYapilanIslem;
        private TextBox txtYapilanIslem;
        private Button btnKaydet;
        private Button btnTemizle;
    }
}
