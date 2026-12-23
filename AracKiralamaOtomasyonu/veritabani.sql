-- AracKiralamaDB veritabani olusturma scripti

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'AracKiralamaDB')
BEGIN
    CREATE DATABASE AracKiralamaDB;
END
GO

USE AracKiralamaDB;
GO

IF OBJECT_ID(N'dbo.Kiralamalar', N'U') IS NOT NULL
    DROP TABLE dbo.Kiralamalar;
GO

IF OBJECT_ID(N'dbo.Araclar', N'U') IS NOT NULL
    DROP TABLE dbo.Araclar;
GO

CREATE TABLE Araclar
(
    AracId      INT IDENTITY PRIMARY KEY,
    Marka       NVARCHAR(50),
    Model       NVARCHAR(50),
    Renk        NVARCHAR(30),
    UretimYili  INT,
    GunlukUcret DECIMAL(10,2),
    KapiSayisi  INT,
    YakitTuru   NVARCHAR(30),
    VitesTuru   NVARCHAR(30),
    Durum       NVARCHAR(20) DEFAULT N'Müsait'
);
GO

CREATE TABLE Kiralamalar
(
    KiralamaId      INT IDENTITY PRIMARY KEY,
    AracId          INT FOREIGN KEY REFERENCES Araclar(AracId),
    MusteriAdSoyad  NVARCHAR(100),
    Telefon         NVARCHAR(20),
    BaslangicTarihi DATE,
    GunSayisi       INT,
    ToplamUcret     DECIMAL(10,2),
    TeslimDurumu    NVARCHAR(20)
);
GO
