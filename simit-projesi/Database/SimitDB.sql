/* =========================================================
   Simit Mikromobilite Sistemi - Veritabanı Betiği
   Öğrenci : Arda Mert İnce (363425012)
   ========================================================= */

IF DB_ID(N'SimitDB') IS NULL
    CREATE DATABASE SimitDB;
GO

USE SimitDB;
GO

/* ---------- Temizlik (FK sırasına göre) ---------- */
IF OBJECT_ID(N'dbo.Odemeler',    N'U') IS NOT NULL DROP TABLE dbo.Odemeler;
IF OBJECT_ID(N'dbo.Yolculuklar', N'U') IS NOT NULL DROP TABLE dbo.Yolculuklar;
IF OBJECT_ID(N'dbo.Tasitlar',    N'U') IS NOT NULL DROP TABLE dbo.Tasitlar;
IF OBJECT_ID(N'dbo.Istasyonlar', N'U') IS NOT NULL DROP TABLE dbo.Istasyonlar;
IF OBJECT_ID(N'dbo.Kullanicilar',N'U') IS NOT NULL DROP TABLE dbo.Kullanicilar;
GO

/* ---------- Tablolar ---------- */
CREATE TABLE dbo.Kullanicilar
(
    KullaniciID   INT IDENTITY(1,1) CONSTRAINT PK_Kullanicilar PRIMARY KEY,
    Ad            NVARCHAR(50)  NOT NULL,
    Soyad         NVARCHAR(50)  NOT NULL,
    Email         NVARCHAR(100) NOT NULL CONSTRAINT UQ_Kullanicilar_Email UNIQUE,
    Telefon       NVARCHAR(15)  NULL,
    Bakiye        DECIMAL(10,2) NOT NULL CONSTRAINT DF_Kullanicilar_Bakiye DEFAULT (0),
    KayitTarihi   DATETIME2     NOT NULL CONSTRAINT DF_Kullanicilar_Kayit  DEFAULT (SYSDATETIME())
);

CREATE TABLE dbo.Istasyonlar
(
    IstasyonID    INT IDENTITY(1,1) CONSTRAINT PK_Istasyonlar PRIMARY KEY,
    Ad            NVARCHAR(100) NOT NULL,
    Adres         NVARCHAR(250) NULL,
    Enlem         DECIMAL(9,6)  NOT NULL,
    Boylam        DECIMAL(9,6)  NOT NULL,
    Kapasite      INT           NOT NULL CONSTRAINT CK_Istasyonlar_Kapasite CHECK (Kapasite > 0)
);

CREATE TABLE dbo.Tasitlar
(
    TasitID         INT IDENTITY(1,1) CONSTRAINT PK_Tasitlar PRIMARY KEY,
    Kod             NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Tasitlar_Kod UNIQUE,
    Tip             NVARCHAR(30)  NOT NULL
                    CONSTRAINT CK_Tasitlar_Tip CHECK (Tip IN (N'Bisiklet', N'Scooter', N'ElektrikliBisiklet')),
    BataryaYuzdesi  DECIMAL(5,2)  NULL
                    CONSTRAINT CK_Tasitlar_Batarya CHECK (BataryaYuzdesi BETWEEN 0 AND 100),
    Durum           NVARCHAR(20)  NOT NULL CONSTRAINT DF_Tasitlar_Durum DEFAULT (N'Musait')
                    CONSTRAINT CK_Tasitlar_Durum CHECK (Durum IN (N'Musait', N'Kullanimda', N'Bakimda')),
    IstasyonID      INT           NULL
                    CONSTRAINT FK_Tasitlar_Istasyonlar REFERENCES dbo.Istasyonlar(IstasyonID)
);

CREATE TABLE dbo.Yolculuklar
(
    YolculukID           INT IDENTITY(1,1) CONSTRAINT PK_Yolculuklar PRIMARY KEY,
    KullaniciID          INT NOT NULL CONSTRAINT FK_Yolculuklar_Kullanicilar REFERENCES dbo.Kullanicilar(KullaniciID),
    TasitID              INT NOT NULL CONSTRAINT FK_Yolculuklar_Tasitlar     REFERENCES dbo.Tasitlar(TasitID),
    BaslangicIstasyonID  INT NOT NULL CONSTRAINT FK_Yolculuklar_BaslangicIst REFERENCES dbo.Istasyonlar(IstasyonID),
    BitisIstasyonID      INT NULL     CONSTRAINT FK_Yolculuklar_BitisIst     REFERENCES dbo.Istasyonlar(IstasyonID),
    BaslangicZamani      DATETIME2     NOT NULL CONSTRAINT DF_Yolculuklar_Baslangic DEFAULT (SYSDATETIME()),
    BitisZamani          DATETIME2     NULL,
    SureDakika           INT           NULL,
    Ucret                DECIMAL(10,2) NULL
);

CREATE TABLE dbo.Odemeler
(
    OdemeID       INT IDENTITY(1,1) CONSTRAINT PK_Odemeler PRIMARY KEY,
    YolculukID    INT NOT NULL CONSTRAINT FK_Odemeler_Yolculuklar  REFERENCES dbo.Yolculuklar(YolculukID),
    KullaniciID   INT NOT NULL CONSTRAINT FK_Odemeler_Kullanicilar REFERENCES dbo.Kullanicilar(KullaniciID),
    Tutar         DECIMAL(10,2) NOT NULL CONSTRAINT CK_Odemeler_Tutar CHECK (Tutar >= 0),
    OdemeTarihi   DATETIME2     NOT NULL CONSTRAINT DF_Odemeler_Tarih DEFAULT (SYSDATETIME()),
    OdemeYontemi  NVARCHAR(20)  NOT NULL CONSTRAINT DF_Odemeler_Yontem DEFAULT (N'Bakiye')
                  CONSTRAINT CK_Odemeler_Yontem CHECK (OdemeYontemi IN (N'Bakiye', N'KrediKarti'))
);
GO

/* ---------- Örnek Veri: 5 İstasyon ---------- */
INSERT INTO dbo.Istasyonlar (Ad, Adres, Enlem, Boylam, Kapasite) VALUES
(N'Kadıköy İskele',   N'Caferağa Mah., Kadıköy/İstanbul',   40.991300, 29.023700, 12),
(N'Beşiktaş Meydan',  N'Sinanpaşa Mah., Beşiktaş/İstanbul', 41.042500, 29.007200, 10),
(N'Taksim Meydanı',   N'Gümüşsuyu Mah., Beyoğlu/İstanbul',  41.036900, 28.985000, 15),
(N'Üsküdar Marmaray', N'Mimar Sinan Mah., Üsküdar/İstanbul', 41.025600, 29.015300, 10),
(N'Maltepe Sahil',    N'Cevizli Mah., Maltepe/İstanbul',     40.919500, 29.131000, 12);

/* ---------- Örnek Veri: 20 Karışık Araç ---------- */
INSERT INTO dbo.Tasitlar (Kod, Tip, BataryaYuzdesi, Durum, IstasyonID) VALUES
(N'SMT-B001', N'Bisiklet',           NULL,  N'Musait',  1),
(N'SMT-B002', N'Bisiklet',           NULL,  N'Musait',  1),
(N'SMT-B003', N'Bisiklet',           NULL,  N'Musait',  2),
(N'SMT-B004', N'Bisiklet',           NULL,  N'Bakimda', 2),
(N'SMT-B005', N'Bisiklet',           NULL,  N'Musait',  3),
(N'SMT-B006', N'Bisiklet',           NULL,  N'Musait',  5),
(N'SMT-B007', N'Bisiklet',           NULL,  N'Musait',  4),
(N'SMT-S001', N'Scooter',            95.00, N'Musait',  1),
(N'SMT-S002', N'Scooter',            72.50, N'Musait',  5),
(N'SMT-S003', N'Scooter',            12.00, N'Musait',  2),
(N'SMT-S004', N'Scooter',            88.00, N'Musait',  2),
(N'SMT-S005', N'Scooter',            54.00, N'Bakimda', 3),
(N'SMT-S006', N'Scooter',            100.00,N'Musait',  5),
(N'SMT-S007', N'Scooter',            63.25, N'Musait',  4),
(N'SMT-E001', N'ElektrikliBisiklet', 90.00, N'Musait',  1),
(N'SMT-E002', N'ElektrikliBisiklet', 45.00, N'Musait',  2),
(N'SMT-E003', N'ElektrikliBisiklet', 80.00, N'Musait',  5),
(N'SMT-E004', N'ElektrikliBisiklet', 8.50,  N'Musait',  3),
(N'SMT-E005', N'ElektrikliBisiklet', 67.00, N'Musait',  4),
(N'SMT-E006', N'ElektrikliBisiklet', 99.00, N'Bakimda', 4);

/* ---------- Örnek Veri: 5 Kullanıcı ---------- */
INSERT INTO dbo.Kullanicilar (Ad, Soyad, Email, Telefon, Bakiye) VALUES
(N'Ayşe',   N'Yılmaz', N'ayse.yilmaz@example.com',   N'05321234567', 150.00),
(N'Mehmet', N'Kaya',   N'mehmet.kaya@example.com',   N'05339876543',  75.50),
(N'Zeynep', N'Demir',  N'zeynep.demir@example.com',  N'05441112233', 200.00),
(N'Can',    N'Öztürk', N'can.ozturk@example.com',    N'05554445566',  20.00),
(N'Elif',   N'Şahin',  N'elif.sahin@example.com',    N'05067778899',   0.00);
GO

/* ---------- Kontrol ---------- */
SELECT N'Kullanicilar' AS Tablo, COUNT(*) AS Adet FROM dbo.Kullanicilar
UNION ALL SELECT N'Istasyonlar', COUNT(*) FROM dbo.Istasyonlar
UNION ALL SELECT N'Tasitlar',    COUNT(*) FROM dbo.Tasitlar;
GO
