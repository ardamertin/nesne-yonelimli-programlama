# Simit — Mikromobilite Kiralama Sistemi

Bisiklet, scooter ve elektrikli bisiklet kiralama sistemi. Nesne Yönelimli Programlama dersi final ödevi.

**Öğrenci:** Arda Mert İnce · **No:** 363425012 · **Teslim:** 30.12.2026

## Özellikler

- **İstasyonlar & Kiralama:** WebView2 + Leaflet ile canlı harita: 5 İstanbul istasyonu, araç pinleri, tür filtreleri ve kırmızı yasaklı bölgeler. İnternet ya da WebView2 yoksa uygulama otomatik olarak liste görünümüne geçer.
- **Çift doğrulama (demo):**
  - **QR (gerçek, telefonla):** Filo Yönetimi'ndeki *QR'ları Oluştur* ile her araç için basılı QR üretilir; telefon kamerasıyla okutulunca uygulamanın küçük web sunucusundaki araç sayfası açılır (bkz. [Telefonla QR](#telefonla-qr-gerçek-qr)).
  - **QR (simüle, yedek):** Araca özel dinamik QR (HMAC-SHA256 imzalı, 30 sn'de bir yenilenir) kartta gösterilir; uygulama bu kendi ürettiği görüntüyü OpenCV ile çözer ve imzayı, araç kodunu ve süreyi doğrular. Bu yolda kameradan QR okunmaz.
  - **Face ID:** Üye önce *Üye & Bakiye → Yüzümü Kaydet* ile başını düz, sağa ve sola çevirerek 30 yüz karesi kaydeder (OpenCV LBPH modeli eğitilir). Kayıtta ve doğrulamada aynı ön işlem uygulanır (gri, 100×100, histogram eşitleme); eski sürümle yapılmış kayıtlar için yeniden kayıt istenir. Kiralamada son 15 karenin en az 8'inde LBPH mesafesi eşiğin (`YuzDogrulayici.GuvenEsigi` = 80) altındaysa onaylanır. Ölçülen: kayıtlı kullanıcı 41-68, başka kişi 96-114; eşik ortaya çekildi, küçük örnekle ölçüldü. Her karenin mesafesi eşik ayarı için `%LOCALAPPDATA%\SimitProjesi\Logs\yuz_mesafe.txt` dosyasına yazılır. Kayıt yoksa "Önce yüzünü kaydet" uyarısı çıkar. LBPH basit bir yöntemdir: fotoğrafa karşı canlılık kontrolü yoktur, ışık değişiminden etkilenir; ticari düzeyde kimlik doğrulama değildir.
  - **Kamera yoksa:** Ekranda **SİMÜLASYON** yazar ve eski davranış çalışır (yalnızca yüz *algılama*, kimlik karşılaştırması yok); yüz kaydı yapılamaz.
  - **Yüz verisi** (kareler + model) yalnızca `%LOCALAPPDATA%\SimitProjesi\YuzVerisi\kullanici_<id>\` altında tutulur; veritabanına ve repoya girmez (`.gitignore`).
- **Aktif Yolculuk:** Haritada canlı rota ve HUD (hedef hız 15-25 km/s, kalkışta hızlanır; süre, anlık tutar, mesafe, batarya). Simülasyon hızı 1x/5x/20x seçilebilir.
- **Geofencing:** 5 yasaklı bölge vardır. Bu bölgelerde sürüş bitirilemez (`GeofenceIhlaliException`); bölgeye girildiğinde sesli ve görsel uyarı verilir.
- **Dinamik tarife:** Normal 1.0x · Yağmurlu & Yoğun Saat 1.5x · Gece İndirimi 0.8x.
- **Filo Yönetimi** (yönetici şifresi gerekir): tarife modu, saha şarj ekibi, istasyon bazında gelir ve yoğunluk.
- **Bakım & Raporlar:** bakım tablosu (kritik batarya kırmızı gösterilir), yolculuk geçmişi, istasyon doluluğu.
- **Ödeme:** Ücret cüzdan bakiyesinden düşülür; bakiye yetmezse kredi kartı ödemesi kaydedilir. Tüm adımlar tek transaction içinde yapılır.

| Taşıt               | Açılış | Dakika  | Batarya tüketimi |
|---------------------|--------|---------|------------------|
| Bisiklet            | 0 TL   | 2,50 TL | yok              |
| Scooter             | 5 TL   | 4,00 TL | %1,0 / dk        |
| Elektrikli Bisiklet | 3 TL   | 3,25 TL | %0,6 / dk        |

Bataryası %15'in altında olan elektrikli taşıt kiralanamaz.

> **Not:** Toplam ücret tek seferde yuvarlanır: `(açılış + dakika × süre) × tarife çarpanı`. Bu yüzden ekranda gösterilen birim fiyatlarla elle yapılan hesap, tahsil edilen toplamdan 1 kuruş farklı olabilir. Örneğin 1,5x tarifede 2 dakikalık E-Bisiklet sürüşü için tahsil edilen tutar 14,25 TL'dir; gösterilen fiyatlarla hesap ise 4,50 + 2 × 4,88 = 14,26 TL çıkar.

## Gereksinimler

- Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (daha yeni bir SDK da olur, `RollForward=Major`)
- İsteğe bağlı: SQL Server veya LocalDB. Yoksa SQLite kullanılır (aşağıya bakın).
- İsteğe bağlı: Microsoft Edge WebView2 Runtime (Windows 10/11'de genelde yüklüdür) ve harita karoları için internet bağlantısı
- İsteğe bağlı: Face ID için web kamerası

## Çalıştırma

```powershell
dotnet build -c Release
dotnet run -c Release
```

### Veritabanı seçimi (SQL Server olmadan da çalışır)

1. Uygulama açılırken önce **SQL Server / LocalDB**'ye bağlanmayı dener. `SimitDB` yoksa `Database/SimitDB.sql` ile oluşturup örnek verileri yükler.
2. SQL Server'a ulaşamazsa **hata göstermeden SQLite'a geçer**: `.exe`'nin yanında `simit_local.db` dosyası oluşturur ve `Database/SimitDB.sqlite.sql` ile doldurur. Klasör yazılamıyorsa dosyayı `%LOCALAPPDATA%\SimitProjesi` altına koyar.
3. Kullanılan veritabanı sol alttaki üye kartında yazar.

İsteğe bağlı ortam değişkenleri:

| Değişken | Açıklama |
|----------|----------|
| `SIMIT_VERITABANI` | `sqlite` veya `sqlserver`: veritabanı türünü zorla seçer |
| `SIMIT_BAGLANTI`   | SQL Server bağlantı dizesi |

Örneğin yalnızca SQLite ile çalıştırmak için:

```powershell
$env:SIMIT_VERITABANI = "sqlite"; dotnet run -c Release
```

Yolculuk logları `.exe`'nin yanındaki `Logs/yolculuk_log.txt` dosyasına yazılır.

### Telefonla QR (gerçek QR)

Uygulama açıkken `0.0.0.0:5080` portunda küçük bir web sunucusu (ASP.NET Core / Kestrel) çalışır; uygulama kapanınca durur.
Basılı QR'ın içeriği `http://<bilgisayarın yerel IP'si>:5080/a/<araç kodu>?s=<imza>` adresidir. İmza, araç kodunun
HMAC-SHA256 değeridir ve zaman penceresi yoktur (etiket araca yapıştırılabilir). Telefonda *Kirala*'ya basılınca
bilgisayarda aynı kiralama akışı başlar: iş kuralları ve Face ID aynıdır, yalnızca simüle QR adımı atlanır.

- **Aynı Wi-Fi:** Telefon ile bilgisayar aynı Wi-Fi ağında olmalıdır. Misafir ağları ve bazı okul ağları cihazların birbirini görmesini engeller; o durumda telefonun hotspot'una bilgisayarı bağlayın.
- **Güvenlik duvarı:** Uygulama ilk açıldığında Windows Güvenlik Duvarı izin penceresi çıkabilir; **Özel ağlar** için izin verin. İzin verilmezse telefon sayfayı açamaz.
- **QR'ları sunumdan önce yeniden üretin:** QR içinde bilgisayarın o anki IP'si vardır. Farklı bir ağa bağlanınca IP değişir; *Filo Yönetimi → QR'ları Oluştur* ile yeniden üretin.
- **Demo kısıtı:** Telefonda giriş yoktur; telefondaki kullanıcı, uygulamada seçili **aktif üyedir**. Sunucu şifresiz HTTP'dir ve yalnızca yerel ağ demosu içindir.

3 adımda deneme:

1. Uygulamayı açın, *Filo Yönetimi*'ne yönetici şifresiyle girin, **QR'ları Oluştur**'a basın (`Belgelerim\SimitQR` açılır; `SimitQR_yazdir.html` yazdırılabilir).
2. Aynı Wi-Fi'deki telefonun kamerasıyla bir araç QR'ını okutun; açılan sayfada **Kirala**'ya basın.
3. Bilgisayarda açılan Face ID penceresinde yüz doğrulamasını tamamlayın; yolculuk *Aktif Yolculuk* ekranında başlar.

### Tek dosya yayın (kurulumsuz paylaşım)

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./YayinPaketi
```

Çıktı `YayinPaketi/SimitProjesi.exe` dosyasıdır (~112 MB; telefon sunucusu için ASP.NET Core çalışma zamanı da gömülüdür). Boyutu GitHub'ın 100 MB sınırını aştığı için `YayinPaketi/` depoya eklenmez.

## Klasör Yapısı

Bağımlılık yönü: `Forms → Services → Data → Models`

```
SimitProjesi/
├── Models/      Saf domain sınıfları (Tasit hiyerarşisi, Para, Sure, Yolculuk, Tarife, Kullanici, Istasyon)
├── Data/        VeriTabani.cs — yalnızca parametreli SQL; aynı kod SQL Server ve SQLite ile çalışır
├── Services/    İş kuralları: Kiralama, Odeme, Rapor, Oturum, Geofence, QR, Face ID, Admin, VeritabaniKurulum
│   └── TelefonSunucusu.cs  Telefon QR sunucusu (Kestrel, port 5080)
├── Forms/       WinForms arayüzü (AnaForm, FaceIdForm, QrTaramaForm, AdminGirisForm, Tema)
│   ├── Sayfalar/    Sidebar sayfaları (ISayfa arayüzünü uygular)
│   └── Kontroller/  Özel kontroller (SidebarButon, IstatistikKarti, AracDetayKarti, HaritaGorunumu …)
├── Database/    SimitDB.sql (SQL Server) · SimitDB.sqlite.sql (SQLite): şema ve örnek veri
├── Assets/      Haar Cascade modeli · Harita/harita.html + yerel Leaflet 1.9.4
├── Program.cs
└── SimitProjesi.csproj
```

## OOP Kavramları — Nerede?

| Kavram | Dosya(lar) | Açıklama |
|--------|------------|----------|
| **Soyut sınıf & kalıtım** | `Models/Tasit.cs`, `Models/Bisiklet.cs`, `Models/Scooter.cs`, `Models/ElektrikliBisiklet.cs` | `abstract class Tasit` ← `Bisiklet`, `Scooter`; `ElektrikliBisiklet : Bisiklet` (çok seviyeli kalıtım) |
| **Polimorfizm** | Aynı dosyalar + `Services/KiralamaServisi.cs` | `virtual DakikaUcretiHesapla(Sure)` ve `BataryaTuketimi(Sure)` her alt sınıfta `override` edilir. Ücretler `Tasit` referansı üzerinden polimorfik olarak hesaplanır. |
| **Arayüz** | `Forms/Sayfalar/ISayfa.cs` | Tüm sidebar sayfaları `ISayfa`'yı uygular |
| **Operatör overloading** | `Models/Para.cs`, `Models/Sure.cs` | `Para`: `+ - *` (`Para * decimal`, `Para * Sure`), `== !=`. `Sure`: `+ - < > == !=` |
| **Özel exception** | `Models/AracMusaitDegilException.cs`, `Services/GeofenceIhlaliException.cs` | Müsait olmayan veya düşük bataryalı araç; yasaklı bölgede bırakma girişimi. Geçersiz girdide `ArgumentException` fırlatılır. |
| **IDisposable & yıkıcı** | `Models/Yolculuk.cs`, `Services/FaceIdService.cs` | `Yolculuk : IDisposable` ve `~Yolculuk()` yaşam döngüsünü loglar. `FaceIdService` kamerayı serbest bırakır. |
| **Kapsülleme / değer nesnesi** | `Models/Para.cs`, `Models/Kullanici.cs` | Para hesapları `decimal` ile yapılır. Bakiye yalnızca metotlar üzerinden değişir. |

## Teknolojiler

C# WinForms (.NET 8) · ASP.NET Core (Kestrel) · Microsoft.Data.SqlClient · Microsoft.Data.Sqlite · OpenCvSharp4 · QRCoder · Microsoft.Web.WebView2 · Leaflet.js 1.9.4
