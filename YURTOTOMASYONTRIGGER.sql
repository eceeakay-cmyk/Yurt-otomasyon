CREATE OR ALTER TRIGGER trg_Odeme_FiyatLog
ON Table_Odeme
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(Tutar)
    BEGIN
        INSERT INTO Table_FiyatLog (OdemeID, EskiTutar, YeniTutar, DegisimTarihi)
        SELECT inserted.OdemeID,
               deleted.Tutar,
               inserted.Tutar,
               GETDATE()
        FROM inserted
        JOIN deleted ON deleted.OdemeID = inserted.OdemeID
        WHERE inserted.Tutar <> deleted.Tutar;
    END
END;
GO


CREATE OR ALTER TRIGGER trg_Ogrenci_OdaDoluluk
ON Table_Ogrenci
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM Table_Odalar
        WHERE Table_Odalar.OdaID IN (SELECT OdaID FROM inserted)
          AND (SELECT COUNT(*)
               FROM Table_Ogrenci
               WHERE Table_Ogrenci.OdaID = Table_Odalar.OdaID) > Table_Odalar.Kapasite
    )
    BEGIN;
        THROW 50001, N'Oda kapasitesi aşıldı, işlem geri alındı.', 1;
    END

    UPDATE Table_Odalar
    SET Table_Odalar.DoluSayisi = (
        SELECT COUNT(*)
        FROM Table_Ogrenci
        WHERE Table_Ogrenci.OdaID = Table_Odalar.OdaID
    )
    WHERE Table_Odalar.OdaID IN (
        SELECT OdaID FROM inserted
        UNION
        SELECT OdaID FROM deleted
    );
END;
GO

   CREATE OR ALTER TRIGGER trg_Yonetici_SonAktifKontrol
ON Table_Yonetici
AFTER DELETE, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Table_Yonetici WHERE AktifMi = 1)
    BEGIN
        ;THROW 50002, N'Sistemde en az bir aktif yönetici kalmalıdır, işlem geri alındı.', 1;
    END
END;
GO