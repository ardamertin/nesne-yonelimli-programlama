# TODO

## Aşama 1: Proje ve Sınıf Tasarımı
- [x] Windows Forms App projesini oluştur ve proje adını TeknikServisTakip olarak belirle.
- [x] Models klasörü oluştur; Kisi, Musteri, Personel, Cihaz, Bilgisayar, Telefon ve IsEmri sınıflarını ayrı .cs dosyalarında oluştur.
- [x] Kisi sınıfında en az iki private alan kullan ve property üzerinden erişim sağla.
- [x] Telefon bilgisinin boş veya anlamsız değer almasını engelleyen bir set kontrolü yaz.
- [x] Cihaz sınıfında SeriNo değerini dışarıdan doğrudan değiştirilemeyecek biçimde tasarla.
- [x] En az iki farklı constructor yaz: parametresiz ve parametreli constructor.
- [x] Türetilmiş sınıflarda base(...) kullanarak temel sınıf constructor'ını çağır.
- [x] En az bir sınıfta nesnenin oluşturulduğunu gözlemlemek için constructor içinde Debug.WriteLine veya benzeri çıktı üret.
- [x] Destructor/finalizer (~SinifAdi) kavramını göstermek amacıyla yalnızca eğitim amaçlı bir örnek ekle; finalizer'ın ne zaman çalışacağının garanti edilmediğini kod yorumunda belirt.
- [x] Kisi -> Musteri/Personel ve Cihaz -> Bilgisayar/Telefon kalıtım ilişkilerini kur.

## Aşama 2: Veritabanı
- [x] Musteriler tablosu: Id, AdSoyad, Telefon, Eposta, Adres.
- [x] Personeller tablosu: Id, AdSoyad, Telefon, PersonelNo, Uzmanlik.
- [x] Cihazlar tablosu: Id, MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi.
- [x] IsEmirleri tablosu: Id, CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem.
- [x] Primary key alanlarını tanımla ve en az iki foreign key ilişkisi kur.
- [x] Veritabanı bağlantı kodunu form butonlarının içine tekrar tekrar yazma; ayrı bir Veritabani sınıfında topla.
- [x] Parametreli SQL sorguları kullan. Kullanıcı girdisini SQL metnine string birleştirme ile ekleme.
- [x] En az INSERT, SELECT ve UPDATE işlemlerini gerçekleştir; DELETE işlemi isteğe bağlıdır. (DELETE yapılmadı)
- [x] Veritabanı işlemlerinde hata oluştuğunda kullanıcıya anlaşılır mesaj göster.

## Aşama 3: WinForms Arayüzü
- [x] FrmMusteri: müşteri ekleme ve DataGridView üzerinde listeleme.
- [x] FrmIsEmri: ComboBox ile müşteri/personel seçimi; cihaz türüne göre Bilgisayar veya Telefon nesnesi oluşturma.
- [x] FrmIsEmri: arıza açıklaması, marka, model, seri no, durum ve tahmini ücret alanları.
- [x] FrmTakip: tüm iş emirlerini DataGridView üzerinde gösterme.
- [x] DataGridView satırından seçilen iş emrinin durumunu Güncelle butonuyla değiştirme.
- [x] Durum için en az Bekliyor, İnceleniyor, Parça Bekliyor, Tamamlandı seçeneklerini kullan.
- [x] Hatalı sayısal girişlerde uygulamanın çökmesini engelle; TryParse veya uygun doğrulama kullan.
- [x] Form kontrollerine textBox1/button1 yerine txtAdSoyad, btnKaydet gibi anlamlı isimler ver.
- [x] Başarılı kayıt/güncelleme sonrasında form alanlarını temizle ve listeyi yenile.

## Aşama 4: OOP Özelliklerini Kanıtlama
- [x] Kapsülleme: private alan + public property ile erişim.
- [x] Veri gizleme: kritik bir değerin dışarıdan kontrolsüz değişmesini engelleme. (SeriNo ve iş emri Durum)
- [x] Property doğrulaması: en az üç farklı kural.
- [x] Constructor overloading: aynı sınıfta en az iki constructor.
- [x] Constructor chaining: en az bir yerde this(...) veya base(...) kullanımı.
- [x] Kalıtım: iki ayrı kalıtım ağacı kullanımı.
- [x] override: temel sınıfta virtual BilgiGetir() metodu tanımla ve en az iki alt sınıfta override et.
- [x] Polimorfizm bonusu: List<Cihaz> içinde Bilgisayar ve Telefon nesnelerini birlikte tutup BilgiGetir() çağır.
- [x] Finalizer: yalnızca kavramsal gösterim ve açıklayıcı yorum.
- [x] Veritabanı kaynağı: bağlantıyı using bloğu ile güvenli biçimde kapatma.

## Zorlaştırıcı İş Kuralları
- [x] Aynı SeriNo ile ikinci cihaz kaydı yapılamaz.
- [x] Tamamlandı durumundaki bir iş emri tekrar Bekliyor durumuna alınamaz.
- [x] Tahmini ücret 0'dan küçük olamaz.
- [x] Bir iş emri oluşturulabilmesi için müşteri, cihaz ve personel seçilmiş olmalıdır.
- [x] Telefon nesnesinde işletim sistemi; Bilgisayar nesnesinde RAM bilgisi zorunludur.
- [x] Arıza açıklaması en az 10 karakter olmalıdır.
- [x] İş emri tamamlandığında Yapılan İşlem alanı boş bırakılamaz.
- [x] Liste ekranında Durum filtresi bulunmalı; kullanıcı yalnızca Tamamlandı veya Bekliyor vb. kayıtları görebilmelidir.
- [x] Arama kutusu ile müşteri adı veya seri numarasına göre filtreleme (+2).
- [x] İş emri toplamlarını durumlara göre gösteren küçük dashboard (+2).
- [x] Interface kullanımı: IBakimYapilabilir gibi bir arayüz tasarlama (+2).
- [x] Enum kullanımı: cihaz türü veya iş emri durumunu enum ile yönetme (+2).
- [x] Katmanlı yapı: Models, DataAccess ve Forms klasörlerini/sorumluluklarını düzgün ayırma (+2).

## Teslimde İstenen Dosyalar
- [x] Visual Studio proje klasörünün tamamı (.sln/.csproj ve kaynak kodlar).
- [x] Veritabanı dosyası veya SQL oluşturma scripti. (TeknikServisTakip/DataAccess/veritabani.sql)
- [x] Uygulamanın en az 3 ekran görüntüsü ve ekran kayıt videosu.
- [x] Kısa README.txt: sınıflar, kalıtım ilişkileri, kullanılan veritabanı ve uygulamanın nasıl çalıştırılacağı.
- [x] Bu TODO sayfasının işaretlenmiş hali.
