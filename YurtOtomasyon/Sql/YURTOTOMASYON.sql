CREATE DATABASE YurtOtomasyon;
GO
USE YurtOtomasyon;
GO

CREATE TABLE Table_Blok (
    BlokID     INT IDENTITY(1,1) PRIMARY KEY,
    BlokAdi    NVARCHAR(50) NOT NULL,
    KatSayisi  INT NOT NULL CHECK (KatSayisi > 0)
    YapimYili  INT NULL CHECK (YapimYili BETWEEN 1900 AND 2100)
);

CREATE TABLE Table_Bolumler (
    BolumID    INT IDENTITY(1,1) PRIMARY KEY,
    BolumAdi   NVARCHAR(80) NOT NULL,
    Kontenjan INT NOT NULL CHECK (Kontenjan>0)
);

CREATE TABLE Table_Odalar (
    OdaID      INT IDENTITY(1,1) PRIMARY KEY,
    BlokID     INT NOT NULL REFERENCES Table_Blok(BlokID),
    OdaNo      NVARCHAR(10) NOT NULL,
    Kapasite   INT NOT NULL CHECK (Kapasite > 0),
    DoluSayisi INT NOT NULL DEFAULT 0
);

CREATE TABLE Table_Ogrenci (
    OgrenciID  INT IDENTITY(1,1) PRIMARY KEY,
    Ad         NVARCHAR(50) NOT NULL,
    Soyad      NVARCHAR(50) NOT NULL,
    TC         CHAR(11) NOT NULL,
    Telefon    NVARCHAR(15),
    BolumID    INT NULL REFERENCES Table_Bolumler(BolumID),
    OdaID      INT NULL REFERENCES Table_Odalar(OdaID)
);

CREATE TABLE Table_Odeme (
    OdemeID     INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciID   INT NOT NULL REFERENCES Table_Ogrenci(OgrenciID),
    Tutar       DECIMAL(10,2) NOT NULL CHECK (Tutar >= 0),
    Donem       NVARCHAR(20) NOT NULL,       
    OdemeTarihi DATE NULL,
    Durum       NVARCHAR(10) NOT NULL DEFAULT N'Bekliyor'
);

CREATE TABLE Table_Personel (
    PersonelID INT IDENTITY(1,1) PRIMARY KEY,
    Ad         NVARCHAR(50) NOT NULL,
    Soyad      NVARCHAR(50) NOT NULL,
    Gorev      NVARCHAR(50),
    Telefon    NVARCHAR(15)
);

CREATE TABLE Table_GirisCikis (
    KayitID    INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciID  INT NOT NULL REFERENCES Table_Ogrenci(OgrenciID),
    Tarih      DATETIME NOT NULL DEFAULT GETDATE(),
    Tur        NVARCHAR(5) NOT NULL CHECK (Tur IN (N'Giris', N'Cikis'))
    Saat  TIME(0) NOT NULL DEFAULT CAST (GETDATE) AS TIME (0)),
    Aciklama NVARCHAR (200) NULL
);

CREATE TABLE Table_Yonetici (
    YoneticiID   INT IDENTITY(1,1) PRIMARY KEY,
    PersonelID   INT NOT NULL REFERENCES Table_Personel(PersonelID),
    KullaniciAdi NVARCHAR(30) NOT NULL UNIQUE,
    Sifre        NVARCHAR(100) NOT NULL    
    AktifMi  BIT NOT NULL DEFAULT 1
);

CREATE TABLE Table_Giderler (
    GiderID    INT IDENTITY(1,1) PRIMARY KEY,
    BlokID     INT NULL REFERENCES Table_Blok(BlokID),
    PersonelID INT NULL REFERENCES Table_Personel(PersonelID),
    Tur        NVARCHAR(30) NOT NULL,      
    Tutar      DECIMAL(10,2) NOT NULL CHECK (Tutar >= 0),
    Tarih      DATE NOT NULL DEFAULT GETDATE(),
    Aciklama   NVARCHAR(200)
    );


CREATE TABLE Table_FiyatLog(
LogID  INT IDENTITY (1,1) PRIMARY KEY,
OdemeID INT NOT NULL REFERENCES Table_Odeme(OdemeID) ON DELETE CASCADE,
EskiTutar DECIMAL (10,2) NOT NULL ,
YeniTutar DECIMAL (10,2) NOT NULL,
DegisimTarihi DATETIME NOT NULL DEFAULT GETDATE ()
);