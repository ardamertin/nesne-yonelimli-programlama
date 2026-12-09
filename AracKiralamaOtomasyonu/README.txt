ARAÇ KİRALAMA OTOMASYONU
=========================

Proje Hakkında
--------------
Bu proje, bir araç kiralama şirketinin araç envanterini ve kiralama işlemlerini
yönetmesi için geliştirilmiş bir Windows Forms (C#) uygulamasıdır. Uygulama
üzerinden araç ekleme, araçları filtreleyip arama, araç silme, araç kiralama
ve kiralanan araçların teslim alınması işlemleri yapılabilmektedir. Veriler
SQL Server veritabanında saklanır.

Proje Dosyaları
----------------
- Arac.cs            : Araçların temel özelliklerini taşıyan taban sınıf.
- Otomobil.cs         : Arac sınıfından türeyen, kapı sayısı/yakıt/vites gibi
                        özel alanlara sahip otomobil sınıfı.
- Kamyon.cs           : Arac sınıfından türeyen, yük kapasitesine sahip
                        kamyon sınıfı.
- veritabani.sql      : AracKiralamaDB veritabanını ve Araclar / Kiralamalar
                        tablolarını oluşturan SQL betiği.
- Form1.cs            : Uygulamanın ana formu; veritabanı işlemleri ve
                        iş mantığı burada yer alır.
- Form1.Designer.cs   : Ana formun arayüz (tasarımcı) kodu.

Gereksinimler
-------------
- Windows işletim sistemi ve .NET (Windows Forms çalışma zamanı)
- Microsoft SQL Server (Express veya üstü) veya SQL Server LocalDB
- Visual Studio (önerilen) veya .NET SDK ve `dotnet` komut satırı aracı
- System.Data.SqlClient NuGet paketi (proje .NET 6/7/8 hedefliyorsa eklenmelidir)

Veritabanı Kurulumu
--------------------
1. SQL Server Management Studio (SSMS) açılır veya `sqlcmd` komut satırı
   aracı kullanılır.
2. Proje klasöründeki `veritabani.sql` betiği çalıştırılır. Bu betik:
   - "AracKiralamaDB" adında bir veritabanı yoksa oluşturur,
   - "Araclar" ve "Kiralamalar" tablolarını (varsa önce silip) yeniden
     oluşturur.
3. Betik çalıştırıldıktan sonra veritabanı kullanıma hazır olur.

   sqlcmd ile çalıştırmak için örnek komut:
       sqlcmd -S . -i veritabani.sql

Bağlantı Cümlesi (Connection String)
-------------------------------------
Form1.cs içinde kullanılan bağlantı cümlesi:

    Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;

Açıklamalar:
- Server=.            : Uygulamanın çalıştığı bilgisayardaki varsayılan yerel
                         SQL Server örneğine bağlanılacağını belirtir. Eğer
                         SQL Server farklı bir örnek adıyla (örn. SQLEXPRESS)
                         kuruluysa bu değer "Server=.\SQLEXPRESS" şeklinde
                         güncellenmelidir.
- Database=AracKiralamaDB : Bağlanılacak veritabanının adıdır.
- Trusted_Connection=True : Windows oturum kimlik bilgileriyle (Windows
                         Authentication) bağlanılacağını belirtir; kullanıcı
                         adı/şifre girilmesine gerek kalmaz.
- TrustServerCertificate=True : Sunucu SSL sertifikası doğrulanmadan bağlantı
                         kurulmasına izin verir. Bu ayar geliştirme/test
                         ortamları için uygundur; üretim ortamında geçerli
                         bir sertifika kullanılması önerilir.

Eğer farklı bir sunucu adı, örnek adı ya da SQL Server kimlik doğrulaması
(kullanıcı adı/şifre) kullanılacaksa, Form1.cs dosyasındaki
"connectionString" alanının buna göre güncellenmesi gerekir.

Projeyi Çalıştırma
-------------------
1. Veritabanı kurulumu yukarıdaki adımlara göre tamamlanır.
2. Proje Visual Studio ile açılır (veya `dotnet run` ile çalıştırılır).
3. Gerekirse System.Data.SqlClient NuGet paketi yüklenir.
4. Uygulama başlatıldığında ana form açılır ve mevcut araç/kiralama
   kayıtları otomatik olarak listelenir.

Kullanım Özeti
--------------
- Araç Ekleme: Marka, model, renk, üretim yılı, günlük ücret, kapı sayısı,
  yakıt türü ve vites türü bilgileri girilip "Araç Ekle" butonuna basılır.
- Filtre & Arama: Marka/model bilgisine göre arama yapılabilir, "Sadece
  Müsait Olanlar" kutusu işaretlenerek yalnızca müsait araçlar listelenebilir.
  Kiralama geçmişi olmayan bir araç, listeden seçilip "Seçileni Sil"
  butonuyla silinebilir; kiralama geçmişi olan araçlar silinemez.
- Kiralama: Araçlar tablosundan bir satıra tıklanarak araç seçilir, müşteri
  bilgileri ve kiralama süresi girilir. "Hesapla" ile toplam ücret önceden
  görülebilir, "Kirala" ile kiralama kaydı oluşturulur ve araç durumu
  "Kirada" olarak güncellenir.
- Teslim Alma: Kiralamalar tablosundan devam eden bir kiralama seçilip
  "Teslim Al" butonuna basıldığında kiralama tamamlanır ve araç yeniden
  "Müsait" duruma alınır.
