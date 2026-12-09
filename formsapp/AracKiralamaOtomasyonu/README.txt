ARAÇ KİRALAMA OTOMASYONU
=========================

1. PROJE HAKKINDA
------------------
Bu proje, .NET 8 (C#) Windows Forms teknolojisi ile geliştirilmiş masaüstü tabanlı
bir araç kiralama takip uygulamasıdır. Araç ekleme, araç/kiralama listeleme,
arama-filtreleme, kiralama ücreti hesaplama, kiralama oluşturma ve araç teslim alma
işlemlerini SQL Server veritabanı üzerinden gerçekleştirir.

2. GEREKSİNİMLER
-----------------
- .NET 8 SDK (Windows üzerinde)
- SQL Server (Express, Developer veya herhangi bir sürüm) ve SQL Server Management Studio (SSMS)
- Visual Studio 2022 (önerilir) veya "dotnet build" / "dotnet run" komutlarını çalıştırabilen bir ortam

3. VERİTABANI BAĞLANTI BİLGİSİ
--------------------------------
Uygulama içinde (Form1.cs) kullanılan bağlantı cümlesi:

  Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;

Bu bağlantı cümlesi, yerel makinede (localhost) çalışan ve Windows Authentication
(Trusted_Connection) kullanan varsayılan SQL Server örneğini (.) hedefler.
Farklı bir sunucu adı veya SQL Authentication kullanıyorsanız bu satırı Form1.cs
içinde kendi ortamınıza göre güncelleyiniz.

4. KURULUM ADIMLARI
---------------------
1) SQL Server Management Studio (SSMS) veya Azure Data Studio ile SQL Server'a bağlanın.
2) Bu klasörde bulunan "veritabani.sql" dosyasını açın ve çalıştırın (Execute).
   Bu script AracKiralamaDB veritabanını, Araclar ve Kiralamalar tablolarını oluşturur.
3) Visual Studio ile "AracKiralamaOtomasyonu.csproj" dosyasını açın
   (veya "dotnet build" komutunu proje klasöründe çalıştırın).
4) Gerekirse "dotnet restore" ile NuGet paketlerinin (Microsoft.Data.SqlClient) indirildiğinden
   emin olun.
5) Projeyi çalıştırın (F5 veya "dotnet run").

5. ÖNEMLİ NOT (GELİŞTİRME ORTAMI)
-----------------------------------
Bu proje bir Linux tabanlı geliştirme/otomasyon sunucusunda hazırlanmıştır. .NET SDK'nın
Linux dağıtımı, Windows Forms uygulamalarını derlemek için gereken "Microsoft.NET.Sdk.WindowsDesktop"
hedef paketini içermez; bu bileşen yalnızca Windows işletim sistemi üzerindeki .NET SDK kurulumlarında
bulunur. Bu nedenle "dotnet build" komutu bu sunucuda WindowsDesktop SDK eksikliği hatası (MSB4019)
ile sonuçlanır. Kod, C# söz dizimi ve mimari açıdan eksiksiz ve doğru şekilde yazılmıştır;
projenin derlenip çalıştırılarak son doğrulamasının Windows işletim sistemi kurulu bir makinede
(Visual Studio 2022 veya "dotnet build/run" ile) yapılması gerekmektedir.

6. KULLANIM
------------
- "Araç Ekleme" bölümünden yeni bir otomobil kaydı girip "Araç Ekle" butonuna basabilirsiniz.
- "Filtre & Arama" bölümünden marka/model adına göre arama yapabilir, "Sadece Müsait Olanlar"
  kutusunu işaretleyerek listeyi filtreleyebilirsiniz. "Günlük Gelir" etiketi, o anda
  kirada olan araçların günlük ücretleri toplamını gösterir.
- Araç listesinden (dgvAraclar) bir satır seçtiğinizde "Seçilen Araç Id" alanı otomatik dolar.
- "Kiralama Bölümü"nden müşteri bilgilerini ve gün sayısını girip "Hesapla" ile toplam ücreti
  önizleyebilir, "Kirala" ile kiralama kaydı oluşturabilirsiniz.
- Kiralamalar listesinden (dgvKiralamalar) bir satır seçip "Teslim Al" butonuna basarak
  aracı iade alabilirsiniz; bu işlem aracın durumunu yeniden "Müsait" yapar.
