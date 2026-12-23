namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string marka = textBox1.Text;
            string model = textBox2.Text;
            string renk = textBox3.Text;
            int uretimYili = Convert.ToInt32(textBox4.Text);
            int kapisayisi = Convert.ToInt32(textBox5.Text);
            string yakitturu = textBox6.Text;

            Otomobil araba1 = new Otomobil(marka, model, renk, uretimYili, kapisayisi, yakitturu);
            label1.Text = araba1.OtomobilBilgiGetir();
        }
    }
}
