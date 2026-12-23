-- Araç Kiralama Otomasyonu - Veritabanı Oluşturma Scripti
-- SQL Server üzerinde çalıştırılmalıdır.

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'AracKiralamaDB')
BEGIN
    CREATE DATABASE AracKiralamaDB;
END
GO

USE AracKiralamaDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Araclar')
BEGIN
    CREATE TABLE Araclar
    (
        AracId        INT IDENTITY(1,1) PRIMARY KEY,
        Marka         NVARCHAR(50)    NOT NULL,
        Model         NVARCHAR(50)    NOT NULL,
        Renk          NVARCHAR(30)    NOT NULL,
        UretimYili    INT             NOT NULL,
        GunlukUcret   DECIMAL(10,2)   NOT NULL,
        KapiSayisi    INT             NOT NULL,
        YakitTuru     NVARCHAR(30)    NOT NULL,
        VitesTuru     NVARCHAR(30)    NOT NULL,
        Durum         NVARCHAR(20)    NOT NULL DEFAULT N'Müsait'
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Kiralamalar')
BEGIN
    CREATE TABLE Kiralamalar
    (
        KiralamaId      INT IDENTITY(1,1) PRIMARY KEY,
        AracId          INT             NOT NULL,
        MusteriAdSoyad  NVARCHAR(100)   NOT NULL,
        Telefon         NVARCHAR(20)    NOT NULL,
        BaslangicTarihi DATE            NOT NULL,
        GunSayisi       INT             NOT NULL,
        ToplamUcret     DECIMAL(10,2)   NOT NULL,
        TeslimDurumu    NVARCHAR(20)    NOT NULL,
        CONSTRAINT FK_Kiralamalar_Araclar FOREIGN KEY (AracId) REFERENCES Araclar(AracId)
    );
END
GO
