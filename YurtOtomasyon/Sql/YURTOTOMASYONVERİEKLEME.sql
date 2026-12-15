INSERT INTO Table_Blok(BlokAdi , KatSayisi , YapimYili) 
VALUES
(N'A Blok' , 4  ,2005),
(N'B Blok' ,3 , 2012 ),
(N'C Blok' ,5  , 2018)


INSERT INTO Table_Bolumler(BolumAdi , Fakulte , Kontenjan)
VALUES
(N'Hemşirelik' , N'Sağlık Bilimleri Fakültesi', 60 ),
(N'Elektrik-Elektronik Mühendisliği' , N'Mühendislik Fakültesi' , 80),
(N'Çocuk Gelişimi', N'Sağlık Bilimleri Fakültesi', 50), 
(N'Yazılım Mühendisliği', N'Mühendislik Fakültesi', 90),
(N'İşletme' , N'İktisadi Ve İdari Bilimler Fakültesi',  100),
(N'Bilgisayar Mühendisliği', N'Mühendislik Fakültesi',  90),
(N'Makine Mühendisliği', N'Mühendislik Fakültesi', 80),
(N'Psikoloji', N'Fen-Edebiyat Fakültesi', 70),
(N'Hukuk', N'Hukuk Fakültesi', 120),
(N'Tıp' , N'Tıp Fakültesi' , 150),
(N'Matematik Öğretmenliği', N'Eğitim Fakültesi' , 60)

INSERT INTO Table_Odalar(BlokID , OdaNo, Kapasite)
VALUES
(1, N'101', 6),
(1, N'102', 6),
(1, N'201',6),
(2, N'101',6),
(2, N'102', 6),
(3,N'101',6),
(3,N'102', 6)


 INSERT INTO Table_Personel(Ad, Soyad , Gorev, Telefon)
 VALUES
 (N'Ece ', N'Akay' , N'Yurt Müdürü' ,  N'05320000001'),
 (N'Ayşe'  , N'Demir' , N'Sekreter'  ,  N'05320000002'),
 (N'Mehmet', N'Kaya' ,   N'Teknisyen' , N'05320000003'),
 (N'Fatma', N'Çelik',  N'Temizlik Görevlisi'  ,  N'05320000004')
 

 INSERT INTO Table_Yonetici(PersonelID , KullaniciAdi , Sifre)
 VALUES
 (1  , N'Ece', N'1234')
 

 INSERT INTO Table_Ogrenci(Ad , Soyad , Tc, Telefon, BolumID, OdaID)
 VALUES
 (N'Esin', N'Öztürk' , N'10200000001' , N'05460000001' , 4 , 1),
 (N'Derin' , N'Şahin' , N'10200000002' , N'05460000002' , 6 ,1),
 (N'Ece' , N'Bulut' , N'10200000003', N'05460000003' , 2 , 1),
 (N'Sümeyye' , N'Koçyiğit' , N'10200000004', N'05460000004' , 5, 1),
 (N'Esma', N'Arslan' , N'10200000005', N'05460000005'  , 3  ,1 ),
 (N'Selin' , N'Kaya' , N'10200000006 ', N'05460000006' , 9  , 1 ),
 (N'Eda Nur' , N'Özdemir' , N'10200000007 ', N'05460000007' , 5 , 2),
 (N'Eylem' , N'Yılmaz' , N'10200000008' , N'05460000008' , 10  , 2),
 (N'Tutku Su' , N'Yılmaz'  , N'10200000009 ', N'05460000009' ,  8 ,2),
 (N'Deren' , N'Safa' , N'10200000010' , N'05460000010', 1 , 2),
 (N'Lale' , N'Aslan' , N'10200000011' , N'05460000011' , 1 , 3) ,
 (N'Damla', N'Develi' ,N'10200000012', N'05460000012' ,8 , 3),
 (N'Aslı' , N'Uçar' , N'10200000013' , N'05460000013' ,3 , 3),
 (N'İrem' , N'Başaran', N'10200000014' , N'05460000014' , 3, 4),
 (N'Pınar' , N'Turan', N'10200000015' , N'05460000015' ,8 , 4),
 (N'Seda' , N'Karaca' , N'10200000016' , N'05460000016' ,10, 5),
 (N'Buse' , N'Yalçın', N'10200000017' , N'05460000017' , 1 , 5),
 (N'Derya', N'Çetin', N'10200000018', N'05460000018',6 ,6 ),
 (N'Ayşe' , N'Kaplan' , N'10200000019' , N'05460000019', 3 , 6 ),
 (N'Ceren' , N'Şen', N'10200000020' , N'05460000020' , 7, 7)


 INSERT INTO Table_Odeme (OgrenciID , Tutar , Donem , OdemeTarihi , Durum)
 VALUES
 (1 , 1200.00, N'2026-Kasım','2026-11-30',N'Odendi'),
 (1 , 1200.00, N'2026-Aralık', NULL, N'Odenmedi'),
 (2 , 1200.00, N'2026-Kasım',NULL, N'Odenmedi'),
 (2 , 1200.00, N'2026-Aralık',NULL,N'Odenmedi'),
 (3 , 1200.00, N'2026-Kasım' ,' 2026-11-25',N'Odendi'),
 (4 , 1200.00, N'2026-Kasım' , NULL , N'Odenmedi'),
 (5 , 1200.00, N'2026-Kasım' , '2026-11-10', N'Odendi'),
 (5 , 1200.00, N'2026-Aralık',NULL , N'Odenmedi'),
 (6 , 1200.00, N'2026-Aralık', NULL , N'Odenmedi'),
 (7 , 1200.00, N'2026-Kasım','2026-11-18' , N'Odendi'),
 (8 , 1200.00, N'2026-Kasım', NULL , N'Odenmedi' ),
 (9 , 1200.00, N'2026-Kasım' , '2026-11-12',N'Odendi'),
 (9 , 1200.00, N'2026-Aralık' , NULL, N'Odenmedi'),
 (10 , 1200.00 , N'2026-Kasım', NULL, N'Odenmedi'),
 (10, 1200.00 , N'2026-Aralık' , NULL, N'Odenmedi'),
 (11 , 1200.00 , N'2026-Kasım' , '2026-11-28' , N'Odendi'),
 (12, 1200.00, N'2026-Kasım', NULL, N'Odenmedi'),
 (13 , 1200.00 , N'2026-Kasım', '2026-11-05',N'Odendi'),
 (14, 1200.00, N'2026-Kasım', NULL, N'Odenmedi'),
 (14 , 1200.00, N'2026-Aralık',NULL,N'Odenmedi'),
 (15 , 1200.00,N'2026-Kasım' , '2026-11-22' ,N'Odendi'),
 (16 , 1200.00, N'2026-Aralık' , NULL, N'Odenmedi'),
 (17 , 1200.00, N'2026-Kasım' , NULL, N'Odenmedi'),
 (18 , 1200.00, N'2026-Kasım','2026-11-15', N'Odendi'),
 (19 , 1200.00, N'2026-Aralık ',NULL, N'Odenmedi'),
 (20 , 1200.00,N'2026-Kasım' , NULL, N'Odenmedi');


 INSERT INTO Table_Giderler (BlokID, PersonelID, Tur, Tutar, Tarih, Aciklama) VALUES
(1, NULL, N'Elektrik', 4200.00, '2026-11-05', N'Kasım elektrik faturası'),
(1, NULL, N'Su',       1800.00, '2026-11-07', N'Kasım su faturası'),
(1, NULL, N'Tamirat',  1750.00, '2026-11-18', N'Asansör bakımı'),
(2, NULL, N'Elektrik', 3100.00, '2026-11-05', N'Kasım elektrik faturası'),
(2, NULL, N'Su',       1500.00, '2026-11-07', N'Kasım su faturası'),
(2, NULL, N'Temizlik',  800.00, '2026-11-20', N'Temizlik malzemeleri'),
(3, NULL, N'Elektrik', 5200.00, '2026-11-05', N'Kasım elektrik faturası'),
(3, NULL, N'Su',       2100.00, '2026-11-07', N'Kasım su faturası'),
(3, NULL, N'Tamirat',   950.00, '2026-11-12', N'Kapı kilidi değişimi'),
(NULL, 1, N'Maaş',    35000.00, '2026-11-01', N'Yurt müdürü maaşı'),
(NULL, 2, N'Maaş',    20000.00, '2026-11-01', N'Sekreter maaşı'),
(NULL, 3, N'Maaş',    22000.00, '2026-11-01', N'Teknisyen maaşı'),
(NULL, 4, N'Maaş',    18000.00, '2026-11-01', N'Temizlik görevlisi maaşı');

INSERT INTO Table_GirisCikis (OgrenciID, Tarih, Tur, Saat, Aciklama) VALUES
(1, '2026-12-10', N'Cikis', '08:15:00', N'Derse gitti'),
(1, '2026-12-10', N'Giris', '18:40:00', N'Yurda döndü'),
(2, '2026-12-10', N'Cikis', '09:00:00', N'Derse gitti'),
(2, '2026-12-10', N'Giris', '21:10:00', N'Kütüphaneden döndü'),
(3, '2026-12-10', N'Cikis', '07:50:00', N'Derse gitti'),
(3, '2026-12-10', N'Giris', '17:30:00', N'Yurda döndü'),
(3, '2026-12-11', N'Cikis', '08:05:00', N'Derse gitti'),
(4, '2026-12-10', N'Cikis', '10:20:00', N'Şehir merkezi'),
(4, '2026-12-10', N'Giris', '19:00:00', N'Yurda döndü'),
(5, '2026-12-11', N'Cikis', '08:30:00', N'Derse gitti'),
(5, '2026-12-11', N'Giris', '22:15:00', N'Arkadaş ziyareti sonrası'),
(6, '2026-12-11', N'Cikis', '09:45:00', N'Hastane randevusu'),
(7, '2026-12-11', N'Cikis', '12:00:00', N'Derse gitti'),
(7, '2026-12-11', N'Giris', '20:00:00', N'Yurda döndü'),
(8, '2026-12-11', N'Cikis', '13:30:00', N'Alışveriş'),
(8, '2026-12-11', N'Giris', '23:00:00', N'Yurda döndü');
GO



