using SimitProjesi.Services;

namespace SimitProjesi.Forms
{
    /// <summary>Filo Yönetimi için neon mor çerçeveli şifre penceresi.</summary>
    public sealed class AdminGirisForm : Form
    {
        private readonly AdminServisi _admin;
        private readonly TextBox _sifre = new() { UseSystemPasswordChar = true, Width = 300 };
        private readonly Label _hata = new() { ForeColor = Tema.Kirmizi, Font = Tema.KucukKalin, AutoSize = false, Size = new Size(300, 20) };
        private int _deneme;

        public AdminGirisForm(AdminServisi admin)
        {
            _admin = admin ?? throw new ArgumentNullException(nameof(admin));
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(380, 270);
            BackColor = Tema.Arkaplan;
            ForeColor = Tema.Metin;
            Font = Tema.Normal;
            ShowInTaskbar = false;

            var baslik = Tema.Etiket("🔒  FİLO YÖNETİMİ", Tema.AltBaslik, Tema.Camgobegi);
            baslik.Location = new Point(40, 30);
            var alt = Tema.Etiket("Yalnızca yetkili operasyon ekibi içindir.", Tema.Kucuk, Tema.MetinSoluk);
            alt.Location = new Point(40, 62);
            var etiket = Tema.Etiket("YÖNETİCİ ŞİFRESİ", Tema.KucukKalin, Tema.MetinSoluk);
            etiket.Location = new Point(40, 100);
            Tema.GirdiStil(_sifre);
            _sifre.Location = new Point(40, 122);
            _hata.Location = new Point(40, 154);
            _hata.BackColor = Tema.Arkaplan;

            var iptal = Tema.IkincilButon("İptal", 140, 40);
            iptal.Location = new Point(40, 196);
            iptal.DialogResult = DialogResult.Cancel;
            var giris = Tema.AnaButon("Giriş Yap", 150, 40);
            giris.Location = new Point(190, 196);
            giris.Click += (_, _) => GirisDene();

            AcceptButton = giris;
            CancelButton = iptal;
            Controls.AddRange(new Control[] { baslik, alt, etiket, _sifre, _hata, iptal, giris });
        }

        private void GirisDene()
        {
            if (_admin.GirisYap(_sifre.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }
            _deneme++;
            _hata.Text = _deneme >= 3 ? "Hatalı şifre. Lütfen yöneticinize başvurun." : "Hatalı şifre.";
            _sifre.SelectAll();
            _sifre.Focus();
            System.Media.SystemSounds.Hand.Play();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _sifre.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var cerceve = new Pen(Tema.Mor, 3f);
            e.Graphics.DrawRectangle(cerceve, 1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
        }
    }
}
