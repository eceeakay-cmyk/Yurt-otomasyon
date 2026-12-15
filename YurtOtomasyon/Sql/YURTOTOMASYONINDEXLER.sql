CREATE UNIQUE NONCLUSTERED INDEX IX_Ogrenci_TC       ON Table_Ogrenci (TC);
CREATE NONCLUSTERED INDEX        IX_Ogrenci_Soyad_Ad ON Table_Ogrenci (Soyad, Ad);
CREATE NONCLUSTERED INDEX        IX_Ogrenci_OdaID    ON Table_Ogrenci (OdaID);

CREATE NONCLUSTERED INDEX IX_Odeme_Ogrenci_Durum ON Table_Odeme (OgrenciID, Durum);
CREATE NONCLUSTERED INDEX IX_Odeme_Donem         ON Table_Odeme (Donem);
CREATE NONCLUSTERED INDEX IX_Odeme_OdemeTarihi   ON Table_Odeme (OdemeTarihi);

CREATE NONCLUSTERED INDEX IX_GirisCikis_OgrenciID  ON Table_GirisCikis (OgrenciID);
CREATE NONCLUSTERED INDEX IX_GirisCikis_Tarih_Saat ON Table_GirisCikis (Tarih DESC, Saat DESC);
CREATE NONCLUSTERED INDEX IX_GirisCikis_Tur        ON Table_GirisCikis (Tur);