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
            Ogrenci ogrenci1 = new Ogrenci();
            ogrenci1.ad = textBox1.Text;
            ogrenci1.soyad = textBox2.Text;
            ogrenci1.ogrencino = Convert.ToInt32(textBox3.Text);

            label1.Text = ogrenci1.BilgiGetir() + "\nÖğrenci No: " + ogrenci1.ogrencino;
        }
    }
}
