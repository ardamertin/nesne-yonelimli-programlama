namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ogrenci ogrenci = new Ogrenci();
            ogrenci.ad = textBox1.Text;
            ogrenci.soyad = textBox2.Text;
            ogrenci.ogrenciNo = textBox3.Text;

            label1.Text = ogrenci.BilgiGetir();
        }
    }
}
