# Kod Haritası — Simit

Bu belge "hangi ekrandaki hangi kontrol, kodda nerede?" sorusunu yanıtlar. Satır numaraları
`feat/gercek-qr` dalının başlangıcındaki koddan (main, `2de6724`) okunmuştur; kod değiştikçe kayabilir.

> **Neden Designer yok?** Arayüz Visual Studio Designer'ı (`*.Designer.cs`) yerine tamamen kodla çizilir:
> her kontrol `new TextBox()`, `Tema.AnaButon(...)` gibi satırlarla oluşturulur ve renkler tek yerden
> (`Forms/Tema.cs`) gelir; böylece tema tutarlı kalır ve her şey tek dosyada okunur.

Kısaltmalar: **Ana** = `Tema.AnaButon` (mor, birincil), **İkincil** = `Tema.IkincilButon` (çerçeveli).
Tüm butonlar bu iki yardımcıdan doğar: `Forms/Tema.cs:67` (AnaButon) ve `Forms/Tema.cs:87` (IkincilButon).

## 1. Ekran → kontrol → olay tablosu

| Ekran / form | Dosya | Kontrol (tür) | Oluşturulduğu satır | Olay → metot (satır) |
|---|---|---|---|---|
| Ana pencere | `Forms/AnaForm.cs` | Sidebar butonları (`SidebarButon`) | 103 | `Click` (104) → `GosterYetkili` (172) → `Goster` (182) |
| İstasyonlar & Kiralama | `Forms/Sayfalar/IstasyonlarKiralamaSayfasi.cs` | Harita Görünümü (Button) | 20 (`GorunumButonu`, 210) | `Click` (93) → `GorunumSec(true)` (219) |
| 〃 | 〃 | Liste Görünümü (Button) | 21 | `Click` (94) → `GorunumSec(false)` (219) |
| 〃 | 〃 | Yenile (İkincil Button) | 107 | `Click` (109) → `Yenile` (260) |
| 〃 | 〃 | Tür filtresi (ComboBox) | 40 | `SelectedIndexChanged` (178) → `TabloyuDoldur` (308) |
| 〃 | 〃 | İstasyon filtresi (ComboBox) | 41 | `SelectedIndexChanged` (179) → `TabloyuDoldur` (308) |
| 〃 | 〃 | Araç listesi (DataGridView) | 50 | `CellDoubleClick` (153) → `Kirala` (349) |
| 〃 Araç detay kartı | `Forms/Kontroller/AracDetayKarti.cs` | ✕ Kapat (Button) | 58 | `Click` (74) → `Kapat` (173) |
| 〃 | 〃 | QR Okut / Face ID ile Kilidi Aç (Ana Button) | 139 | `Click` (145) → `KiralaTiklandi` olayı → sayfada `Kirala` (`IstasyonlarKiralamaSayfasi.cs:130` → 349) |
| QR tarama | `Forms/QrTaramaForm.cs` | İptal (İkincil Button) | 85 | `DialogResult.Cancel` (olay metodu yok) |
| 〃 | 〃 | Tekrar Tara (Ana Button) | 90 | `Click` (93) → `Baslat` (105) |
| Face ID | `Forms/FaceIdForm.cs` | İptal (İkincil Button) | 129 | `DialogResult.Cancel` (olay metodu yok) |
| 〃 | 〃 | Tekrar Dene (Ana Button) | 134 | `Click` (137) → `SayaciSifirla` (408) |
| Aktif Yolculuk | `Forms/Sayfalar/AktifYolculukSayfasi.cs` | Araç Kirala (Ana Button, boş durum) | 105 | `Click` (107) → `KiralamayaGit` olayı (İstasyonlar sayfasına geçer) |
| 〃 | 〃 | Bırakma istasyonu (ComboBox) | 57 | olay yok; `Birak` içinde okunur |
| 〃 | 〃 | Sürüşü Bitir & Kilitle (Ana Button) | 166 | `Click` (168) → `Birak` (369) |
| Bakım & Raporlar | `Forms/Sayfalar/BakimRaporSayfasi.cs` | Sekme butonları ×3 (İkincil Button) | 73 (`SekmeEkle`, 71; çağrılar 34-36) | `Click` (75) → sekme değişir |
| 〃 | 〃 | Şarj Et (%100) (Ana Button) | 41 | `Click` (43) → `SeciliAracaUygula` (197) |
| 〃 | 〃 | Bakıma Al / Servise Ver (İkincil Button) | 44 | `Click` (46) → `SeciliAracaUygula` (197) |
| 〃 | 〃 | Tablo (DataGridView) | 15 | olay yok |
| Üye & Bakiye | `Forms/Sayfalar/UyeBakiyeSayfasi.cs` | Üye seçimi (ComboBox) | 12 | `SelectedIndexChanged` (66) → aktif üye değişir |
| 〃 | 〃 | +50 / +100 / +250 TL (İkincil Button ×3) | 84 | `Click` (86) → `Yukle` (192) |
| 〃 | 〃 | Tutar (NumericUpDown) | 17 | olay yok; `Bakiye Yükle`'de okunur |
| 〃 | 〃 | Bakiye Yükle (Ana Button) | 94 | `Click` (95) → `Yukle` (192) |
| 〃 | 〃 | Yüzümü Kaydet (İkincil Button) | 101 | `Click` (103) → `YuzKaydet` (217) |
| 〃 | 〃 | Ad / Soyad / E-posta / Telefon (TextBox ×4) | 25 / 26 / 27 / 28 | olay yok; `Kaydet`'te okunur |
| 〃 | 〃 | Üye Kaydet (Ana Button) | 121 | `Click` (123) → `Kaydet` (234) |
| 〃 | 〃 | Ödeme geçmişi (DataGridView) | 29 | olay yok |
| Filo Yönetimi | `Forms/Sayfalar/FiloYonetimiSayfasi.cs` | Yönetici Çıkışı (İkincil Button) | 52 | `Click` (54) → giriş kilidi kapanır |
| 〃 | 〃 | Tarife butonları ×3 (İkincil Button) | 88 | `Click` (90) → `TarifeSec` (223) |
| 〃 | 〃 | Saha Şarj Ekibi Gönder (Ana Button) | 23 | `Click` (112) → `SahaSarj` (230) |
| Yönetici girişi | `Forms/AdminGirisForm.cs` | Şifre (TextBox) | 9 | — |
| 〃 | 〃 | İptal (İkincil Button) | 35 | `DialogResult.Cancel` |
| 〃 | 〃 | Giriş Yap (Ana Button) | 38 | `Click` (40) → `GirisDene` (47) |

Not: `Forms/Kontroller/AracKarti.cs` içinde bir "Kirala" butonu (50, `Click` 56) tanımlı, ancak bu kart
şu an hiçbir ekranda oluşturulmuyor (kodda `new AracKarti` yok); eski kart görünümünden kalmıştır.
Haritadaki pinler, filtre hapları ve 1x/5x/20x hız düğmeleri WinForms kontrolü değil, HTML'dir
(`Assets/Harita/harita.html`); C#'a `Forms/Kontroller/HaritaGorunumu.cs:191` (`MesajAlindi`) ile ulaşır.

## 2. Bir butonun yolu: "Kirala"

Liste görünümünde satıra çift tıklama veya detay kartındaki **QR Okut / Face ID ile Kilidi Aç** butonu:

1. **Form** — `Forms/Sayfalar/IstasyonlarKiralamaSayfasi.cs`
   - 153 (`CellDoubleClick`) veya 130 (`KiralaTiklandi`) → **`Kirala(Tasit)`** (349)
   - 361: `_s.Kiralama.KiralamaKontrol(...)` — ön kontroller
   - 368: `QrTaramaForm` (simüle QR) → 377: `FaceIdForm` (yüz doğrulama)
   - 386: `_s.Kiralama.Kirala(kullanici, guncel)` — kiralamayı başlatır
   - 398: `catch (AracMusaitDegilException)` — kullanıcıya uyarı
2. **Servis** — `Services/KiralamaServisi.cs`
   - `KiralamaKontrol` (84): aktif yolculuk var mı (89), araç DB'den güncel (94), `MusaitMi` (95), bakiye yeterli mi (99)
   - `Kirala` (106): `new Yolculuk(...)` (112) → `_db.YolculukBaslat(yolculuk)` (115); hata olursa `yolculuk.Dispose()` (119)
3. **Model** — `Models/Yolculuk.cs:27` kurucu; araç müsait değilse `AracMusaitDegilException` (44)
4. **Veri** — `Data/VeriTabani.cs`
   - `YolculukBaslat` (418) → `Islem(...)` (157, tek transaction)
   - 423: aracı `Kullanimda` yap (yalnızca hâlâ `Musait` ise — yarış koşuluna karşı)
   - 433: `Yolculuklar` tablosuna parametreli `INSERT`, yeni Id döner (439)

## 3. OOP kavramı → dosya / satır

| Kavram | Dosya : satır | Açıklama |
|---|---|---|
| Soyut sınıf | `Models/Tasit.cs:11` | `abstract class Tasit`; soyut üye `Tip` (22) |
| Kalıtım | `Models/Bisiklet.cs:3`, `Models/Scooter.cs:3`, `Models/ElektrikliBisiklet.cs:3` | `Bisiklet : Tasit`, `Scooter : Tasit`, `ElektrikliBisiklet : Bisiklet` (çok seviyeli) |
| Polimorfizm (virtual/override) | `Models/Tasit.cs:67, 74` → `Bisiklet.cs:16, 22`, `Scooter.cs:18, 24`, `ElektrikliBisiklet.cs:20, 26` | `DakikaUcretiHesapla`, `BataryaTuketimi` her türde ayrı hesaplanır |
| Operatör overloading | `Models/Para.cs:17, 24, 31, 40, 47`; `Models/Sure.cs:24, 31, 40, 47, 54` | `Para + Para`, `Para * Sure`, `Sure < Sure`, `==` … |
| Exception (özel) | `Models/AracMusaitDegilException.cs:4`, `Services/GeofenceIhlaliException.cs:4` | Fırlatma: `Yolculuk.cs:44`, `KiralamaServisi.cs:140`; yakalama: `IstasyonlarKiralamaSayfasi.cs:398`, `AktifYolculukSayfasi.cs:413` |
| IDisposable + yıkıcı | `Models/Yolculuk.cs:6` (`Dispose` 87, `~Yolculuk` 111), `Services/FaceIdService.cs:37` (`Dispose` 270) | Yolculuk log yazar; servis kamerayı bırakır |
| Interface | `Forms/Sayfalar/ISayfa.cs:3` | Uygulayanlar: `IstasyonlarKiralamaSayfasi.cs:12`, `AktifYolculukSayfasi.cs:13`, `BakimRaporSayfasi.cs:10`, `UyeBakiyeSayfasi.cs:9`, `FiloYonetimiSayfasi.cs:13` |
| Kapsülleme | `Models/Kullanici.cs:15` | `Bakiye { get; private set; }` — yalnızca `BakiyeYukle` / `BakiyeDus` değiştirir |
