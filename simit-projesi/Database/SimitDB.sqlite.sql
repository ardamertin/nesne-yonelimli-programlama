-- =========================================================
-- Simit Mikromobilite Sistemi - Taşınabilir SQLite şeması
-- SQL Server / LocalDB bulunamayan bilgisayarlarda uygulama yanındaki
-- simit_local.db dosyası bu betikle oluşturulur. (SimitDB.sql ile aynı veri)
-- =========================================================

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Kullanicilar
(
    KullaniciID   INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad            TEXT    NOT NULL,
    Soyad         TEXT    NOT NULL,
    Email         TEXT    NOT NULL UNIQUE,
    Telefon       TEXT    NULL,
    Bakiye        NUMERIC NOT NULL DEFAULT 0,
    KayitTarihi   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f', 'now', 'localtime'))
);

CREATE TABLE IF NOT EXISTS Istasyonlar
(
    IstasyonID    INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad            TEXT    NOT NULL,
    Adres         TEXT    NULL,
    Enlem         NUMERIC NOT NULL,
    Boylam        NUMERIC NOT NULL,
    Kapasite      INTEGER NOT NULL CHECK (Kapasite > 0)
);

CREATE TABLE IF NOT EXISTS Tasitlar
(
    TasitID         INTEGER PRIMARY KEY AUTOINCREMENT,
    Kod             TEXT    NOT NULL UNIQUE,
    Tip             TEXT    NOT NULL CHECK (Tip IN ('Bisiklet', 'Scooter', 'ElektrikliBisiklet')),
    BataryaYuzdesi  NUMERIC NULL CHECK (BataryaYuzdesi BETWEEN 0 AND 100),
    Durum           TEXT    NOT NULL DEFAULT 'Musait' CHECK (Durum IN ('Musait', 'Kullanimda', 'Bakimda')),
    IstasyonID      INTEGER NULL REFERENCES Istasyonlar(IstasyonID)
);

CREATE TABLE IF NOT EXISTS Yolculuklar
(
    YolculukID           INTEGER PRIMARY KEY AUTOINCREMENT,
    KullaniciID          INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID),
    TasitID              INTEGER NOT NULL REFERENCES Tasitlar(TasitID),
    BaslangicIstasyonID  INTEGER NOT NULL REFERENCES Istasyonlar(IstasyonID),
    BitisIstasyonID      INTEGER NULL     REFERENCES Istasyonlar(IstasyonID),
    BaslangicZamani      TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f', 'now', 'localtime')),
    BitisZamani          TEXT    NULL,
    SureDakika           INTEGER NULL,
    Ucret                NUMERIC NULL
);

CREATE TABLE IF NOT EXISTS Odemeler
(
    OdemeID       INTEGER PRIMARY KEY AUTOINCREMENT,
    YolculukID    INTEGER NOT NULL REFERENCES Yolculuklar(YolculukID),
    KullaniciID   INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID),
    Tutar         NUMERIC NOT NULL CHECK (Tutar >= 0),
    OdemeTarihi   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f', 'now', 'localtime')),
    OdemeYontemi  TEXT    NOT NULL DEFAULT 'Bakiye' CHECK (OdemeYontemi IN ('Bakiye', 'KrediKarti'))
);

-- ---------- Örnek Veri: 5 İstasyon ----------
INSERT INTO Istasyonlar (Ad, Adres, Enlem, Boylam, Kapasite) VALUES
('Kadıköy İskele',   'Caferağa Mah., Kadıköy/İstanbul',    40.991300, 29.023700, 12),
('Beşiktaş Meydan',  'Sinanpaşa Mah., Beşiktaş/İstanbul',  41.042500, 29.007200, 10),
('Taksim Meydanı',   'Gümüşsuyu Mah., Beyoğlu/İstanbul',   41.036900, 28.985000, 15),
('Üsküdar Marmaray', 'Mimar Sinan Mah., Üsküdar/İstanbul', 41.025600, 29.015300, 10),
('Maltepe Sahil',    'Cevizli Mah., Maltepe/İstanbul',     40.919500, 29.131000, 12);

-- ---------- Örnek Veri: 20 Karışık Araç ----------
INSERT INTO Tasitlar (Kod, Tip, BataryaYuzdesi, Durum, IstasyonID) VALUES
('SMT-B001', 'Bisiklet',           NULL,   'Musait',  1),
('SMT-B002', 'Bisiklet',           NULL,   'Musait',  1),
('SMT-B003', 'Bisiklet',           NULL,   'Musait',  2),
('SMT-B004', 'Bisiklet',           NULL,   'Bakimda', 2),
('SMT-B005', 'Bisiklet',           NULL,   'Musait',  3),
('SMT-B006', 'Bisiklet',           NULL,   'Musait',  5),
('SMT-B007', 'Bisiklet',           NULL,   'Musait',  4),
('SMT-S001', 'Scooter',            95.00,  'Musait',  1),
('SMT-S002', 'Scooter',            72.50,  'Musait',  5),
('SMT-S003', 'Scooter',            12.00,  'Musait',  2),
('SMT-S004', 'Scooter',            88.00,  'Musait',  2),
('SMT-S005', 'Scooter',            54.00,  'Bakimda', 3),
('SMT-S006', 'Scooter',            100.00, 'Musait',  5),
('SMT-S007', 'Scooter',            63.25,  'Musait',  4),
('SMT-E001', 'ElektrikliBisiklet', 90.00,  'Musait',  1),
('SMT-E002', 'ElektrikliBisiklet', 45.00,  'Musait',  2),
('SMT-E003', 'ElektrikliBisiklet', 80.00,  'Musait',  5),
('SMT-E004', 'ElektrikliBisiklet', 8.50,   'Musait',  3),
('SMT-E005', 'ElektrikliBisiklet', 67.00,  'Musait',  4),
('SMT-E006', 'ElektrikliBisiklet', 99.00,  'Bakimda', 4);

-- ---------- Örnek Veri: 5 Kullanıcı ----------
INSERT INTO Kullanicilar (Ad, Soyad, Email, Telefon, Bakiye) VALUES
('Ayşe',   'Yılmaz', 'ayse.yilmaz@example.com',  '05321234567', 150.00),
('Mehmet', 'Kaya',   'mehmet.kaya@example.com',  '05339876543',  75.50),
('Zeynep', 'Demir',  'zeynep.demir@example.com', '05441112233', 200.00),
('Can',    'Öztürk', 'can.ozturk@example.com',   '05554445566',  20.00),
('Elif',   'Şahin',  'elif.sahin@example.com',   '05067778899',   0.00);
