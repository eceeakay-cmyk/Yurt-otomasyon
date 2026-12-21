
CREATE OR ALTER PROCEDURE sp_BlokEkle
    @BlokAdi   NVARCHAR(50),
    @KatSayisi INT,
    @YapimYili INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Blok (BlokAdi, KatSayisi, YapimYili)
    VALUES (@BlokAdi, @KatSayisi, @YapimYili);
END;
GO

CREATE OR ALTER PROCEDURE sp_BlokListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT BlokID, BlokAdi, KatSayisi, YapimYili
    FROM Table_Blok
    ORDER BY BlokID;
END;
GO

CREATE OR ALTER PROCEDURE sp_BlokGuncelle
    @BlokID    INT,
    @BlokAdi   NVARCHAR(50),
    @KatSayisi INT,
    @YapimYili INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Blok
    SET BlokAdi   = @BlokAdi,
        KatSayisi = @KatSayisi,
        YapimYili = @YapimYili
    WHERE BlokID = @BlokID;
END;
GO

CREATE OR ALTER PROCEDURE sp_BlokSil
    @BlokID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_Blok WHERE BlokID = @BlokID;
END;
GO



CREATE OR ALTER PROCEDURE sp_BolumEkle
    @BolumAdi  NVARCHAR(100),
    @Fakulte   NVARCHAR(100),
    @Kontenjan INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Bolumler (BolumAdi, Fakulte, Kontenjan)
    VALUES (@BolumAdi, @Fakulte, @Kontenjan);
END;
GO

CREATE OR ALTER PROCEDURE sp_BolumListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT BolumID, BolumAdi, Fakulte, Kontenjan
    FROM Table_Bolumler
    ORDER BY BolumID;
END;
GO

CREATE OR ALTER PROCEDURE sp_BolumGuncelle
    @BolumID   INT,
    @BolumAdi  NVARCHAR(100),
    @Fakulte   NVARCHAR(100),
    @Kontenjan INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Bolumler
    SET BolumAdi  = @BolumAdi,
        Fakulte   = @Fakulte,
        Kontenjan = @Kontenjan
    WHERE BolumID = @BolumID;
END;
GO

CREATE OR ALTER PROCEDURE sp_BolumSil
    @BolumID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_Bolumler WHERE BolumID = @BolumID;
END;
GO



CREATE OR ALTER PROCEDURE sp_OdaEkle
    @BlokID   INT,
    @OdaNo    NVARCHAR(10),
    @Kapasite INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Odalar (BlokID, OdaNo, Kapasite, DoluSayisi)
    VALUES (@BlokID, @OdaNo, @Kapasite, 0);
END;
GO

CREATE OR ALTER PROCEDURE sp_OdaListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.OdaID, o.BlokID, b.BlokAdi, o.OdaNo, o.Kapasite, o.DoluSayisi
    FROM Table_Odalar o
    JOIN Table_Blok b ON b.BlokID = o.BlokID
    ORDER BY b.BlokAdi, o.OdaNo;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdaGuncelle
    @OdaID    INT,
    @BlokID   INT,
    @OdaNo    NVARCHAR(10),
    @Kapasite INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Odalar
    SET BlokID   = @BlokID,
        OdaNo    = @OdaNo,
        Kapasite = @Kapasite
    WHERE OdaID = @OdaID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdaSil
    @OdaID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_Odalar WHERE OdaID = @OdaID;
END;
GO



CREATE OR ALTER PROCEDURE sp_PersonelEkle
    @Ad      NVARCHAR(50),
    @Soyad   NVARCHAR(50),
    @Gorev   NVARCHAR(50),
    @Telefon NVARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Personel (Ad, Soyad, Gorev, Telefon)
    VALUES (@Ad, @Soyad, @Gorev, @Telefon);
END;
GO

CREATE OR ALTER PROCEDURE sp_PersonelListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PersonelID, Ad, Soyad, Gorev, Telefon
    FROM Table_Personel
    ORDER BY PersonelID;
END;
GO

CREATE OR ALTER PROCEDURE sp_PersonelGuncelle
    @PersonelID INT,
    @Ad         NVARCHAR(50),
    @Soyad      NVARCHAR(50),
    @Gorev      NVARCHAR(50),
    @Telefon    NVARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Personel
    SET Ad      = @Ad,
        Soyad   = @Soyad,
        Gorev   = @Gorev,
        Telefon = @Telefon
    WHERE PersonelID = @PersonelID;
END;
GO

CREATE OR ALTER PROCEDURE sp_PersonelSil
    @PersonelID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_Personel WHERE PersonelID = @PersonelID;
END;
GO



CREATE OR ALTER PROCEDURE sp_OgrenciEkle
    @Ad      NVARCHAR(50),
    @Soyad   NVARCHAR(50),
    @TC      NVARCHAR(11),
    @Telefon NVARCHAR(15),
    @BolumID INT,
    @OdaID   INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Ogrenci (Ad, Soyad, TC, Telefon, BolumID, OdaID)
    VALUES (@Ad, @Soyad, @TC, @Telefon, @BolumID, @OdaID);
END;
GO

CREATE OR ALTER PROCEDURE sp_OgrenciListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT g.OgrenciID, g.Ad, g.Soyad, g.TC, g.Telefon,
           g.BolumID, b.BolumAdi, g.OdaID, o.OdaNo
    FROM Table_Ogrenci g
    LEFT JOIN Table_Bolumler b ON b.BolumID = g.BolumID
    LEFT JOIN Table_Odalar o   ON o.OdaID   = g.OdaID
    ORDER BY g.OgrenciID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OgrenciGuncelle
    @OgrenciID INT,
    @Ad        NVARCHAR(50),
    @Soyad     NVARCHAR(50),
    @TC        NVARCHAR(11),
    @Telefon   NVARCHAR(15),
    @BolumID   INT,
    @OdaID     INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Ogrenci
    SET Ad      = @Ad,
        Soyad   = @Soyad,
        TC      = @TC,
        Telefon = @Telefon,
        BolumID = @BolumID,
        OdaID   = @OdaID
    WHERE OgrenciID = @OgrenciID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OgrenciSil
    @OgrenciID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM Table_GirisCikis WHERE OgrenciID = @OgrenciID;
        DELETE FROM Table_Odeme      WHERE OgrenciID = @OgrenciID;
        DELETE FROM Table_Ogrenci    WHERE OgrenciID = @OgrenciID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO



CREATE OR ALTER PROCEDURE sp_OdemeEkle
    @OgrenciID   INT,
    @Tutar       DECIMAL(10,2),
    @Donem       NVARCHAR(20),
    @OdemeTarihi DATE,
    @Durum       NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Odeme (OgrenciID, Tutar, Donem, OdemeTarihi, Durum)
    VALUES (@OgrenciID, @Tutar, @Donem, @OdemeTarihi, @Durum);
END;
GO

CREATE OR ALTER PROCEDURE sp_OdemeListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.OdemeID, o.OgrenciID, s.Ad, s.Soyad,
           o.Tutar, o.Donem, o.OdemeTarihi, o.Durum
    FROM Table_Odeme o
    JOIN Table_Ogrenci s ON s.OgrenciID = o.OgrenciID
    ORDER BY o.OdemeID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdemeGuncelle
    @OdemeID     INT,
    @OgrenciID   INT,
    @Tutar       DECIMAL(10,2),
    @Donem       NVARCHAR(20),
    @OdemeTarihi DATE,
    @Durum       NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Odeme
    SET OgrenciID   = @OgrenciID,
        Tutar       = @Tutar,
        Donem       = @Donem,
        OdemeTarihi = @OdemeTarihi,
        Durum       = @Durum
    WHERE OdemeID = @OdemeID;
END;
GO

CREATE OR ALTER PROCEDURE sp_OdemeSil
    @OdemeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_Odeme WHERE OdemeID = @OdemeID;
END;
GO


CREATE OR ALTER PROCEDURE sp_GirisCikisEkle
    @OgrenciID INT,
    @Tarih     DATE,
    @Tur       NVARCHAR(10),
    @Saat      TIME,
    @Aciklama  NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_GirisCikis (OgrenciID, Tarih, Tur, Saat, Aciklama)
    VALUES (@OgrenciID, @Tarih, @Tur, @Saat, @Aciklama);
END;
GO

CREATE OR ALTER PROCEDURE sp_GirisCikisListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT g.KayitID, g.OgrenciID, s.Ad, s.Soyad,
           g.Tarih, g.Tur, g.Saat, g.Aciklama
    FROM Table_GirisCikis g
    JOIN Table_Ogrenci s ON s.OgrenciID = g.OgrenciID
    ORDER BY g.KayitID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_GirisCikisGuncelle
    @KayitID   INT,
    @OgrenciID INT,
    @Tarih     DATE,
    @Tur       NVARCHAR(10),
    @Saat      TIME,
    @Aciklama  NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_GirisCikis
    SET OgrenciID = @OgrenciID,
        Tarih     = @Tarih,
        Tur       = @Tur,
        Saat      = @Saat,
        Aciklama  = @Aciklama
    WHERE KayitID = @KayitID;
END;
GO

CREATE OR ALTER PROCEDURE sp_GirisCikisSil
    @KayitID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_GirisCikis WHERE KayitID = @KayitID;
END;
GO



CREATE OR ALTER PROCEDURE sp_YoneticiEkle
    @PersonelID   INT,
    @KullaniciAdi NVARCHAR(30),
    @Sifre        NVARCHAR(100),
    @AktifMi      BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Yonetici (PersonelID, KullaniciAdi, Sifre, AktifMi)
    VALUES (@PersonelID, @KullaniciAdi, @Sifre, @AktifMi);
END;
GO

CREATE OR ALTER PROCEDURE sp_YoneticiListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT y.YoneticiID, y.PersonelID,
           p.Ad + ' ' + p.Soyad AS PersonelAdi,
           y.KullaniciAdi, y.AktifMi
    FROM Table_Yonetici y
    JOIN Table_Personel p ON p.PersonelID = y.PersonelID
    ORDER BY y.YoneticiID;
END;
GO

CREATE OR ALTER PROCEDURE sp_YoneticiGuncelle
    @YoneticiID   INT,
    @PersonelID   INT,
    @KullaniciAdi NVARCHAR(30),
    @Sifre        NVARCHAR(100),
    @AktifMi      BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Yonetici
    SET PersonelID   = @PersonelID,
        KullaniciAdi = @KullaniciAdi,
        Sifre        = @Sifre,
        AktifMi      = @AktifMi
    WHERE YoneticiID = @YoneticiID;
END;
GO

CREATE OR ALTER PROCEDURE sp_YoneticiSil
    @YoneticiID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_Yonetici WHERE YoneticiID = @YoneticiID;
END;
GO



CREATE OR ALTER PROCEDURE sp_GiderEkle
    @BlokID     INT = NULL,
    @PersonelID INT = NULL,
    @Tur        NVARCHAR(50),
    @Tutar      DECIMAL(10,2),
    @Tarih      DATE,
    @Aciklama   NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Table_Giderler (BlokID, PersonelID, Tur, Tutar, Tarih, Aciklama)
    VALUES (@BlokID, @PersonelID, @Tur, @Tutar, @Tarih, @Aciklama);
END;
GO

CREATE OR ALTER PROCEDURE sp_GiderListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT g.GiderID, g.BlokID, b.BlokAdi,
           g.PersonelID, p.Ad + ' ' + p.Soyad AS PersonelAdi,
           g.Tur, g.Tutar, g.Tarih, g.Aciklama
    FROM Table_Giderler g
    LEFT JOIN Table_Blok b     ON b.BlokID     = g.BlokID
    LEFT JOIN Table_Personel p ON p.PersonelID = g.PersonelID
    ORDER BY g.GiderID;
END;
GO

CREATE OR ALTER PROCEDURE sp_GiderGuncelle
    @GiderID    INT,
    @BlokID     INT = NULL,
    @PersonelID INT = NULL,
    @Tur        NVARCHAR(50),
    @Tutar      DECIMAL(10,2),
    @Tarih      DATE,
    @Aciklama   NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Table_Giderler
    SET BlokID     = @BlokID,
        PersonelID = @PersonelID,
        Tur        = @Tur,
        Tutar      = @Tutar,
        Tarih      = @Tarih,
        Aciklama   = @Aciklama
    WHERE GiderID = @GiderID;
END;
GO

CREATE OR ALTER PROCEDURE sp_GiderSil
    @GiderID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Table_Giderler WHERE GiderID = @GiderID;
END;
GO



CREATE OR ALTER PROCEDURE sp_FiyatLogListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT LogID, OdemeID, EskiTutar, YeniTutar, DegisimTarihi
    FROM Table_FiyatLog
    ORDER BY LogID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_YoneticiGiris
    @KullaniciAdi NVARCHAR(60),
    @Sifre        NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT YoneticiID, PersonelID, KullaniciAdi
    FROM Table_Yonetici
    WHERE KullaniciAdi = @KullaniciAdi
      AND Sifre = @Sifre
      AND AktifMi = 1;
END;




