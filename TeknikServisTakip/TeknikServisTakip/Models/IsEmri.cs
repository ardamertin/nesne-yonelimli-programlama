namespace TeknikServisTakip.Models
{
    public class IsEmri
    {
        private int id;
        private Musteri musteri;
        private Cihaz cihaz;
        private Personel personel;
        private string arizaAciklamasi = "";
        private decimal ucret;

        public IsEmri()
        {
            Durum = IsEmriDurumu.Bekliyor;
            YapilanIslem = "";
            TeslimTarihi = DateTime.Today;
        }

        public IsEmri(Musteri musteri, Cihaz cihaz, Personel personel,
            string arizaAciklamasi, DateTime teslimTarihi, decimal ucret) : this()
        {
            Musteri = musteri;
            Cihaz = cihaz;
            Personel = personel;
            ArizaAciklamasi = arizaAciklamasi;
            TeslimTarihi = teslimTarihi;
            Ucret = ucret;
        }

        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Id negatif olamaz.");
                id = value;
            }
        }

        public Musteri Musteri
        {
            get { return musteri; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Müşteri seçilmelidir.");
                musteri = value;
            }
        }

        public Cihaz Cihaz
        {
            get { return cihaz; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Cihaz seçilmelidir.");
                cihaz = value;
            }
        }

        public Personel Personel
        {
            get { return personel; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Personel seçilmelidir.");
                personel = value;
            }
        }

        public string ArizaAciklamasi
        {
            get { return arizaAciklamasi; }
            set
            {
                string temiz = (value ?? "").Trim();
                if (temiz.Length < 10)
                    throw new ArgumentException("Arıza açıklaması en az 10 karakter olmalıdır.");
                arizaAciklamasi = temiz;
            }
        }

        public decimal Ucret
        {
            get { return ucret; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Tahmini ücret 0'dan küçük olamaz.");
                ucret = value;
            }
        }

        // Cihazın servise teslim alındığı gün
        public DateTime TeslimTarihi { get; set; }

        // Bu ikisi dışarıdan atanamaz, yalnızca DurumGuncelle ile değişir
        public IsEmriDurumu Durum { get; private set; }
        public string YapilanIslem { get; private set; }

        public void DurumGuncelle(IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            string islem = (yapilanIslem ?? "").Trim();

            // Yalnızca Bekliyor'u yasaklasaydık Tamamlandı -> İnceleniyor -> Bekliyor yapılabilirdi.
            if (Durum == IsEmriDurumu.Tamamlandi && yeniDurum != IsEmriDurumu.Tamamlandi)
                throw new InvalidOperationException(
                    "Tamamlanmış iş emri tekrar " + DurumMetni.Getir(yeniDurum) + " durumuna alınamaz.");

            if (yeniDurum == IsEmriDurumu.Tamamlandi && islem == "")
                throw new InvalidOperationException(
                    "İş emri tamamlanırken Yapılan İşlem alanı boş bırakılamaz.");

            Durum = yeniDurum;
            YapilanIslem = islem;
        }
    }
}
