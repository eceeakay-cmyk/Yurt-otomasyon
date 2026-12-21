CREATE OR ALTER PROCEDURE sp_EnCokBorcluOgrenci
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 s.OgrenciID, s.Ad, s.Soyad, SUM(o.Tutar) AS ToplamBorc
    FROM Table_Ogrenci s
    JOIN Table_Odeme o ON o.OgrenciID = s.OgrenciID
    WHERE o.Durum = N'Odenmedi'
    GROUP BY s.OgrenciID, s.Ad, s.Soyad
    ORDER BY ToplamBorc DESC;
END;
GO


CREATE OR ALTER PROCEDURE sp_BorcluOgrenciListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.OgrenciID, s.Ad, s.Soyad, SUM(o.Tutar) AS ToplamBorc
    FROM Table_Ogrenci s
    JOIN Table_Odeme o ON o.OgrenciID = s.OgrenciID
    WHERE o.Durum = N'Odenmedi'
    GROUP BY s.OgrenciID, s.Ad, s.Soyad
    ORDER BY ToplamBorc DESC;
END;
GO


CREATE OR ALTER PROCEDURE sp_DonemTahsilat
    @Donem NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Donem, COUNT(*) AS OdemeSayisi, SUM(Tutar) AS ToplamTahsilat
    FROM Table_Odeme
    WHERE Durum = N'Odendi' AND Donem = @Donem
    GROUP BY Donem;
END;
GO


CREATE OR ALTER PROCEDURE sp_OdaDolulukListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.OdaID, b.BlokAdi, o.OdaNo, o.Kapasite, o.DoluSayisi
    FROM Table_Odalar o
    JOIN Table_Blok b ON b.BlokID = o.BlokID
    ORDER BY b.BlokAdi, o.OdaNo;
END;
GO
CREATE OR ALTER PROCEDURE sp_BosOdalarListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.OdaID, b.BlokAdi, o.OdaNo, o.Kapasite, o.DoluSayisi,
           o.Kapasite - o.DoluSayisi AS BosYer
    FROM Table_Odalar o
    JOIN Table_Blok b ON b.BlokID = o.BlokID
    WHERE o.DoluSayisi < o.Kapasite
    ORDER BY b.BlokAdi, o.OdaNo;
END;
GO