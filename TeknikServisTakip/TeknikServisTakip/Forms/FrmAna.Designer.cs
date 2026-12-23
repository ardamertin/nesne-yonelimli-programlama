namespace TeknikServisTakip.Forms
{
    partial class FrmAna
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
            lblBaslik = new Label();
            btnMusteri = new Button();
            btnIsEmri = new Button();
            btnTakip = new Button();
            btnCikis = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(12, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(360, 40);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Teknik Servis Takip";
            lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMusteri
            // 
            btnMusteri.Location = new Point(72, 80);
            btnMusteri.Name = "btnMusteri";
            btnMusteri.Size = new Size(240, 45);
            btnMusteri.TabIndex = 1;
            btnMusteri.Text = "Müşteri Yönetimi";
            btnMusteri.UseVisualStyleBackColor = true;
            btnMusteri.Click += btnMusteri_Click;
            // 
            // btnIsEmri
            // 
            btnIsEmri.Location = new Point(72, 137);
            btnIsEmri.Name = "btnIsEmri";
            btnIsEmri.Size = new Size(240, 45);
            btnIsEmri.TabIndex = 2;
            btnIsEmri.Text = "İş Emri Oluştur";
            btnIsEmri.UseVisualStyleBackColor = true;
            btnIsEmri.Click += btnIsEmri_Click;
            // 
            // btnTakip
            // 
            btnTakip.Location = new Point(72, 194);
            btnTakip.Name = "btnTakip";
            btnTakip.Size = new Size(240, 45);
            btnTakip.TabIndex = 3;
            btnTakip.Text = "İş Emri Takip";
            btnTakip.UseVisualStyleBackColor = true;
            btnTakip.Click += btnTakip_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(72, 264);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(240, 35);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 331);
            Controls.Add(lblBaslik);
            Controls.Add(btnMusteri);
            Controls.Add(btnIsEmri);
            Controls.Add(btnTakip);
            Controls.Add(btnCikis);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teknik Servis Takip";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Button btnMusteri;
        private Button btnIsEmri;
        private Button btnTakip;
        private Button btnCikis;
    }
}
