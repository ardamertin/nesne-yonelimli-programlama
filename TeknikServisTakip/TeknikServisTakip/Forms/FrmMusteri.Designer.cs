namespace TeknikServisTakip.Forms
{
    partial class FrmMusteri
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
            grpYeniMusteri = new GroupBox();
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblAdres = new Label();
            txtAdres = new TextBox();
            btnKaydet = new Button();
            btnTemizle = new Button();
            lblMusteriler = new Label();
            dgvMusteriler = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colAdSoyad = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            colEposta = new DataGridViewTextBoxColumn();
            colAdres = new DataGridViewTextBoxColumn();
            lblCihazlar = new Label();
            lstCihazlar = new ListBox();
            grpYeniMusteri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            SuspendLayout();
            // 
            // grpYeniMusteri
            // 
            grpYeniMusteri.Controls.Add(lblAdSoyad);
            grpYeniMusteri.Controls.Add(txtAdSoyad);
            grpYeniMusteri.Controls.Add(lblTelefon);
            grpYeniMusteri.Controls.Add(txtTelefon);
            grpYeniMusteri.Controls.Add(lblEposta);
            grpYeniMusteri.Controls.Add(txtEposta);
            grpYeniMusteri.Controls.Add(lblAdres);
            grpYeniMusteri.Controls.Add(txtAdres);
            grpYeniMusteri.Controls.Add(btnKaydet);
            grpYeniMusteri.Controls.Add(btnTemizle);
            grpYeniMusteri.Location = new Point(12, 12);
            grpYeniMusteri.Name = "grpYeniMusteri";
            grpYeniMusteri.Size = new Size(836, 140);
            grpYeniMusteri.TabIndex = 0;
            grpYeniMusteri.TabStop = false;
            grpYeniMusteri.Text = "Yeni Müşteri";
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Location = new Point(16, 31);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.TabIndex = 0;
            lblAdSoyad.Text = "Ad Soyad:";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(100, 28);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(290, 23);
            txtAdSoyad.TabIndex = 1;
            txtAdSoyad.MaxLength = 80;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(16, 65);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.TabIndex = 2;
            lblTelefon.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(100, 62);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(290, 23);
            txtTelefon.TabIndex = 3;
            txtTelefon.MaxLength = 20;
            // 
            // lblEposta
            // 
            lblEposta.AutoSize = true;
            lblEposta.Location = new Point(430, 31);
            lblEposta.Name = "lblEposta";
            lblEposta.TabIndex = 4;
            lblEposta.Text = "E-posta:";
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(510, 28);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(310, 23);
            txtEposta.TabIndex = 5;
            txtEposta.MaxLength = 100;
            // 
            // lblAdres
            // 
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(430, 65);
            lblAdres.Name = "lblAdres";
            lblAdres.TabIndex = 6;
            lblAdres.Text = "Adres:";
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(510, 62);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(310, 23);
            txtAdres.TabIndex = 7;
            txtAdres.MaxLength = 200;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(590, 98);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 30);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(710, 98);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(110, 30);
            btnTemizle.TabIndex = 9;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblMusteriler
            // 
            lblMusteriler.AutoSize = true;
            lblMusteriler.Location = new Point(12, 164);
            lblMusteriler.Name = "lblMusteriler";
            lblMusteriler.TabIndex = 1;
            lblMusteriler.Text = "Kayıtlı müşteriler:";
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AllowUserToDeleteRows = false;
            dgvMusteriler.AllowUserToResizeRows = false;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.BackgroundColor = SystemColors.Window;
            dgvMusteriler.MultiSelect = false;
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.RowHeadersVisible = false;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.Columns.AddRange(new DataGridViewColumn[] { colId, colAdSoyad, colTelefon, colEposta, colAdres });
            dgvMusteriler.Location = new Point(12, 186);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(836, 220);
            dgvMusteriler.TabIndex = 2;
            dgvMusteriler.SelectionChanged += dgvMusteriler_SelectionChanged;
            // 
            // colId
            // 
            colId.FillWeight = 35F;
            colId.HeaderText = "No";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colAdSoyad
            // 
            colAdSoyad.FillWeight = 120F;
            colAdSoyad.HeaderText = "Ad Soyad";
            colAdSoyad.Name = "colAdSoyad";
            colAdSoyad.ReadOnly = true;
            // 
            // colTelefon
            // 
            colTelefon.FillWeight = 90F;
            colTelefon.HeaderText = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.ReadOnly = true;
            // 
            // colEposta
            // 
            colEposta.FillWeight = 130F;
            colEposta.HeaderText = "E-posta";
            colEposta.Name = "colEposta";
            colEposta.ReadOnly = true;
            // 
            // colAdres
            // 
            colAdres.FillWeight = 170F;
            colAdres.HeaderText = "Adres";
            colAdres.Name = "colAdres";
            colAdres.ReadOnly = true;
            // 
            // lblCihazlar
            // 
            lblCihazlar.AutoSize = true;
            lblCihazlar.Location = new Point(12, 418);
            lblCihazlar.Name = "lblCihazlar";
            lblCihazlar.TabIndex = 3;
            lblCihazlar.Text = "Seçili müşterinin cihazları:";
            // 
            // lstCihazlar
            // 
            lstCihazlar.Location = new Point(12, 440);
            lstCihazlar.Name = "lstCihazlar";
            lstCihazlar.Size = new Size(836, 109);
            lstCihazlar.TabIndex = 4;
            // 
            // FrmMusteri
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 561);
            Controls.Add(grpYeniMusteri);
            Controls.Add(lblMusteriler);
            Controls.Add(dgvMusteriler);
            Controls.Add(lblCihazlar);
            Controls.Add(lstCihazlar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMusteri";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Müşteri Yönetimi";
            Load += FrmMusteri_Load;
            grpYeniMusteri.ResumeLayout(false);
            grpYeniMusteri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpYeniMusteri;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblAdres;
        private TextBox txtAdres;
        private Button btnKaydet;
        private Button btnTemizle;
        private Label lblMusteriler;
        private DataGridView dgvMusteriler;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colAdSoyad;
        private DataGridViewTextBoxColumn colTelefon;
        private DataGridViewTextBoxColumn colEposta;
        private DataGridViewTextBoxColumn colAdres;
        private Label lblCihazlar;
        private ListBox lstCihazlar;
    }
}
