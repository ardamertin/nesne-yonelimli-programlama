using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    // Tek başına "Cihaz" oluşturulmaz; Bilgisayar veya Telefon oluşturulur.
    public abstract class Cihaz
    {
        private int id;
        private string marka = "";
        private string model = "";
        private string seriNo = "";

        public Cihaz()
        {
            Debug.WriteLine(GetType().Name + " nesnesi oluşturuldu.");
        }

        public Cihaz(int id, string marka, string model, string seriNo) : this()
        {
            Id = id;
            Marka = marka;
            Model = model;
            SeriNo = seriNo;
        }

        // Finalizer yalnızca kavramı göstermek için eklendi.
        // Ne zaman çalışacağı, hatta program kapanmadan çalışıp çalışmayacağı garanti değildir;
        // buna çöp toplayıcı (GC) karar verir. Bu yüzden veritabanı bağlantısı gibi kaynaklar
        // burada değil, using bloğu ile kapatılır.
        ~Cihaz()
        {
            Debug.WriteLine("Cihaz nesnesi bellekten siliniyor: " + seriNo);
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

        public string Marka
        {
            get { return marka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş bırakılamaz.");
                marka = value.Trim();
            }
        }

        public string Model
        {
            get { return model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model boş bırakılamaz.");
                model = value.Trim();
            }
        }

        // set private: seri no yalnızca constructor'da verilir, sonradan dışarıdan değiştirilemez
        public string SeriNo
        {
            get { return seriNo; }
            private set
            {
                string temiz = (value ?? "").Trim().ToUpperInvariant();
                if (temiz.Length < 5 || temiz.Length > 20)
                    throw new ArgumentException("Seri no 5 ile 20 karakter arasında olmalıdır.");
                if (!temiz.All(k => char.IsAsciiLetterOrDigit(k) || k == '-'))
                    throw new ArgumentException("Seri no yalnızca İngilizce harf, rakam ve tire içerebilir.");
                seriNo = temiz;
            }
        }

        public abstract CihazTuru Tur { get; }

        // Türe özel bilginin veritabanındaki EkBilgi sütununa yazılan hali
        public abstract string EkBilgi { get; }

        public virtual string BilgiGetir()
        {
            return Marka + " " + Model + " (Seri No: " + SeriNo + ")";
        }

        public override string ToString()
        {
            return Marka + " " + Model + " - " + SeriNo;
        }
    }
}
