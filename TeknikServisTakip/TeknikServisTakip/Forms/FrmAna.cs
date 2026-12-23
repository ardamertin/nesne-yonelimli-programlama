namespace TeknikServisTakip.Forms
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            using (FrmMusteri form = new FrmMusteri())
            {
                form.ShowDialog(this);
            }
        }

        private void btnIsEmri_Click(object sender, EventArgs e)
        {
            using (FrmIsEmri form = new FrmIsEmri())
            {
                form.ShowDialog(this);
            }
        }

        private void btnTakip_Click(object sender, EventArgs e)
        {
            using (FrmTakip form = new FrmTakip())
            {
                form.ShowDialog(this);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
