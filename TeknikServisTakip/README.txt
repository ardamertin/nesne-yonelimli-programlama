TEKNİK SERVİS VE İŞ EMRİ TAKİP SİSTEMİ
======================================

Servise bırakılan cihazların, müşterilerin ve iş emirlerinin takip edildiği
C# Windows Forms uygulaması.

ÇALIŞTIRMA
----------
Gerekenler: Windows ve .NET 10 SDK (Visual Studio kullanılacaksa .NET 10'u
destekleyen bir sürüm).

- Visual Studio: TeknikServisTakip.sln dosyasını açıp F5'e basın.
- Komut satırı:  dotnet run --project TeknikServisTakip

İlk derlemede Microsoft.Data.Sqlite paketi indirildiği için internet gerekir.

KLASÖRLER
---------
Models      Sınıflar, enum'lar ve arayüz. Doğrulama kuralları buradadır.
DataAccess  Veritabanı bağlantısı, SQL sorguları ve örnek veriler.
Forms       Ekranlar.

SINIFLAR VE KALITIM
-------------------
Kisi                      Id, AdSoyad, Telefon
  |-- Musteri             Eposta, Adres
  |-- Personel            PersonelNo, Uzmanlik

Cihaz (abstract)          Id, Marka, Model, SeriNo
  |-- Bilgisayar          Ram, Islemci
  |-- Telefon             IsletimSistemi

IsEmri                    Musteri, Cihaz ve Personel nesnelerini birlikte kullanır
IBakimYapilabilir         Bilgisayar ve Telefon uygular: BakimOnerisi()
CihazTuru, IsEmriDurumu   enum

BilgiGetir() metodu Kisi ve Cihaz sınıflarında virtual, alt sınıflarda
override edilmiştir. Müşteri ekranındaki cihaz listesi List<Cihaz> üzerinden
bu metodu çağırır.

EKRANLAR
--------
FrmAna      Menü
FrmMusteri  Müşteri ekleme, listeleme ve seçilen müşterinin cihazları
FrmIsEmri   Yeni veya kayıtlı cihaz için iş emri oluşturma
FrmTakip    Durum özeti, durum filtresi, arama ve durum güncelleme

VERİTABANI
----------
SQLite kullanılmıştır (Microsoft.Data.Sqlite). Tablolar: Musteriler,
Personeller, Cihazlar, IsEmirleri.

Oluşturma scripti: TeknikServisTakip/DataAccess/veritabani.sql
Uygulama açılırken bu script çalışır ve exe dosyasının yanında
teknikservis.db oluşur. Veritabanı boşsa uydurma örnek kayıtlar eklenir.
Baştan başlamak için uygulamayı kapatıp teknikservis.db dosyasını silin.

VERİLEN KARARLAR
----------------
- Tabletler, işletim sistemi bilgisi olduğu için Telefon türüyle kaydedilir.
- Teslim tarihi, cihazın servise teslim alındığı gündür.
- Tamamlanan iş emrinin durumu hiçbir duruma geri alınamaz. Yalnızca
  Bekliyor yasak olsaydı, önce İnceleniyor seçilerek kural aşılabilirdi.
- Personel ekleme ekranı ödevde istenmediği için personeller örnek veriyle gelir.
- Ücrette kuruş ayırıcı virgüldür (1250,50). Nokta kabul edilmez.

TESLİM DOSYALARI
----------------
ekran-goruntuleri/  Uygulamadan alınan ekran görüntüleri
ekran-kaydi.mp4     Kısa kullanım kaydı
TODO.md             İşaretlenmiş yapılacaklar listesi
