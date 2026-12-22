# Yurt Otomasyonu

SQL Server ve C# WinForms ile geliştirilmiş yurt yönetim otomasyonu. Yönetici girişi, öğrenci, ödeme, giriş-çıkış, personel, gider ve raporlama işlemlerinin tamamı tek bir masaüstü uygulamasından yapılır. Uygulamadaki tüm veritabanı işlemleri stored procedure'ler çağrılarak gerçekleştirilir.

## İçindekiler

- [Proje Hakkında](#proje-hakkında)
- [Özellikler](#özellikler)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Veritabanı Şeması](#veritabanı-şeması)
- [Stored Procedure'ler](#stored-procedureler)
- [Trigger'lar](#triggerlar)
- [Index'ler](#indexler)
- [Kurulum](#kurulum)
- [Bağlantı Cümlesi](#bağlantı-cümlesi)
- [Ekranlar ve Çağırdıkları Prosedürler](#ekranlar-ve-çağırdıkları-prosedürler)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Proje Yapısı](#proje-yapısı)

## Proje Hakkında

Bu proje, bir öğrenci yurdunun günlük işlerini tek bir yerden yönetmek için hazırlanmıştır. Yönetici kullanıcı adı ve şifresiyle uygulamaya giriş yapar. Girişten sonra açılan gösterge panelinde yurdun genel durumu özetlenir; sol menüden diğer ekranlara geçilir.

Öğrencilerin bölüm ve oda bilgileri, ödemeleri, giriş-çıkış kayıtları, personel ve gider bilgileri SQL Server veritabanında tutulur. Veritabanı tarafında ilişkisel bütünlük için foreign key'ler, performans için index'ler, iş kuralları için trigger'lar ve tüm işlemler için stored procedure'ler kullanılmıştır.

## Özellikler

- Yönetici girişi (`sp_YoneticiGiris`) ve şifrenin gizli gösterilmesi
- Gösterge paneli: toplam öğrenci, tahsil edilen tutar, bekleyen borç, oda doluluğu, en çok borçlu öğrenci, boş odalar, ödeme durumu ve borçlu öğrenci listesi
- Öğrenci ekleme, listeleme, güncelleme ve silme; TC kimlik numarası kontrolü
- Ödeme ekleme, listeleme, güncelleme ve silme; ödeme durumu takibi
- Giriş-çıkış kaydı ekleme, listeleme, güncelleme ve silme
- Personel ekleme, listeleme, güncelleme ve silme
- Gider ekleme, listeleme, güncelleme ve silme; blok ve personel bilgisinin isteğe bağlı girilmesi
- Raporlar: en çok borçlu öğrenci, borçlu öğrenciler, oda doluluk durumu, boş odalar, fiyat logları ve dönem tahsilatı
- Ödeme tutarı değiştiğinde eski ve yeni tutarın otomatik olarak `Table_FiyatLog` tablosuna yazılması
- Oda doluluk sayısının otomatik güncellenmesi ve oda kapasitesinin aşılmasının engellenmesi
- Sistemde son aktif yöneticinin silinmesinin veya pasifleştirilmesinin engellenmesi
- SQL hatalarının kullanıcıya Türkçe ve anlaşılır mesajlarla gösterilmesi

## Kullanılan Teknolojiler

- **Veritabanı:** Microsoft SQL Server
- **Arayüz:** C# Windows Forms (.NET Framework 4.7.2)
- **Veri erişimi:** ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
- **Araçlar:** Visual Studio, SQL Server Management Studio (SSMS), GitHub

Uygulamada elle yazılmış SQL sorgusu bulunmaz. `SqlCommand` nesneleri `CommandType.StoredProcedure` ile çalıştırılır.

## Veritabanı Şeması

![ER Diyagramı](YurtDiyagram.png)

### Tablolar

| Tablo | Açıklama |
|---|---|
| Table_Blok | Yurt blokları |
| Table_Bolumler | Üniversite bölümleri, fakülte ve kontenjan bilgileri |
| Table_Odalar | Bloklara bağlı odalar, kapasite ve doluluk sayısı |
| Table_Personel | Yurt personeli |
| Table_Ogrenci | Öğrenciler, bölüm ve oda bilgileri |
| Table_Odeme | Öğrenci ödemeleri, dönem, tarih ve durum bilgileri |
| Table_GirisCikis | Öğrencilerin giriş-çıkış kayıtları |
| Table_Yonetici | Yönetici giriş bilgileri |
| Table_Giderler | Blok veya personelle ilişkili yurt giderleri |
| Table_FiyatLog | Ödeme tutarı değişikliklerinin kayıtları |

Veritabanında 10 tablo, 9 foreign key, 5 check kısıtı, 3 trigger ve 9 kullanıcı index'i bulunur. Ayrıca `Table_Yonetici.KullaniciAdi` sütununda benzersizlik kısıtı vardır.

Ödeme durumu veritabanında `Odendi` / `Odenmedi` olarak, giriş-çıkış türü `Giris` / `Cikis` olarak saklanır. Ekranda ise kullanıcıya `Ödendi` / `Ödenmedi` ve `Giriş` / `Çıkış` biçiminde gösterilir.

## Stored Procedure'ler

### CRUD Prosedürleri

| Tablo | Prosedürler |
|---|---|
| Table_Blok | `sp_BlokEkle`, `sp_BlokListele`, `sp_BlokGuncelle`, `sp_BlokSil` |
| Table_Bolumler | `sp_BolumEkle`, `sp_BolumListele`, `sp_BolumGuncelle`, `sp_BolumSil` |
| Table_Odalar | `sp_OdaEkle`, `sp_OdaListele`, `sp_OdaGuncelle`, `sp_OdaSil` |
| Table_Personel | `sp_PersonelEkle`, `sp_PersonelListele`, `sp_PersonelGuncelle`, `sp_PersonelSil` |
| Table_Ogrenci | `sp_OgrenciEkle`, `sp_OgrenciListele`, `sp_OgrenciGuncelle`, `sp_OgrenciSil` |
| Table_Odeme | `sp_OdemeEkle`, `sp_OdemeListele`, `sp_OdemeGuncelle`, `sp_OdemeSil` |
| Table_GirisCikis | `sp_GirisCikisEkle`, `sp_GirisCikisListele`, `sp_GirisCikisGuncelle`, `sp_GirisCikisSil` |
| Table_Giderler | `sp_GiderEkle`, `sp_GiderListele`, `sp_GiderGuncelle`, `sp_GiderSil` |
| Table_Yonetici | `sp_YoneticiEkle`, `sp_YoneticiListele`, `sp_YoneticiGuncelle`, `sp_YoneticiSil`, `sp_YoneticiGiris` |
| Table_FiyatLog | `sp_FiyatLogListele` |

`sp_OgrenciSil`, öğrenciye ait giriş-çıkış ve ödeme kayıtlarını da aynı işlem içinde siler. Ödeme kayıtları silindiğinde buna bağlı fiyat logları `ON DELETE CASCADE` ile silinir.

### Özel Sorgu Prosedürleri

| Prosedür | Görevi |
|---|---|
| `sp_EnCokBorcluOgrenci` | Ödenmemiş ödemeleri toplanan öğrenciler arasında en çok borcu olanı getirir |
| `sp_BorcluOgrenciListele` | Borcu olan tüm öğrencileri toplam borca göre çoktan aza sıralar |
| `sp_DonemTahsilat` | Girilen dönemdeki ödenmiş ödemelerin sayısını ve toplam tutarını getirir |
| `sp_OdaDolulukListele` | Odaların blok, kapasite ve doluluk bilgilerini listeler |
| `sp_BosOdalarListele` | Boş yeri olan odaları ve boş yer sayısını listeler |

## Trigger'lar

| Trigger | Tablo | Görevi |
|---|---|---|
| `trg_Odeme_FiyatLog` | Table_Odeme | Ödeme tutarı değişince eski ve yeni tutarı `Table_FiyatLog` tablosuna yazar |
| `trg_Ogrenci_OdaDoluluk` | Table_Ogrenci | Oda doluluk sayısını günceller; kapasite aşılırsa işlemi geri alır |
| `trg_Yonetici_SonAktifKontrol` | Table_Yonetici | Sistemde en az bir aktif yönetici kalmasını zorunlu kılar |

Trigger'lar iş kuralı ihlallerinde `THROW` ile hata fırlatır. Bu hata mesajları uygulamada `HataMesaji.Cevir` üzerinden kullanıcıya iletilir.

## Index'ler

- `IX_Ogrenci_TC` (UNIQUE), `IX_Ogrenci_Soyad_Ad`, `IX_Ogrenci_OdaID`
- `IX_Odeme_Ogrenci_Durum`, `IX_Odeme_Donem`, `IX_Odeme_OdemeTarihi`
- `IX_GirisCikis_OgrenciID`, `IX_GirisCikis_Tarih_Saat`, `IX_GirisCikis_Tur`
- `UQ_Table_Yonetici_KullaniciAdi` (UNIQUE kısıt)

## Kurulum

### 1. Veritabanını Oluşturma

SQL Server çalışır durumdayken SSMS'i açın ve aşağıdaki dosyaları sırayla çalıştırın. Her dosyayı yeni bir sorgu penceresinde açıp F5 ile çalıştırabilirsiniz.

| Sıra | Dosya | İçerik |
|---|---|---|
| 1 | `YurtOtomasyon/Sql/YURTOTOMASYON.sql` | `YurtOtomasyon` veritabanını ve tabloları oluşturur |
| 2 | `YurtOtomasyon/Sql/YURTOTOMASYONVERİEKLEME.sql` | Örnek blok, bölüm, oda, personel, yönetici, öğrenci, ödeme, gider ve giriş-çıkış verilerini ekler |
| 3 | `YURTOTOMASYON.S.P.sql` | CRUD ve yönetici giriş prosedürlerini oluşturur |
| 4 | `YURTOTOMASYONÖZELSORGULAR.sql` | Rapor prosedürlerini oluşturur |
| 5 | `YURTOTOMASYONTRIGGER.sql` | Trigger'ları oluşturur |
| 6 | `YurtOtomasyon/Sql/YURTOTOMASYONINDEXLER.sql` | Index'leri oluşturur |

`YURTOTOMASYON.sql` veritabanı yoksa oluşturur, ardından `USE YurtOtomasyon` ile doğru veritabanına geçer. Diğer dosyalar da aynı veritabanını kullanır.

### 2. Uygulamayı Çalıştırma

1. Visual Studio ile proje klasöründeki `YurtOtomasyon.slnx` dosyasını açın.
2. Gerekirse bağlantı cümlesini kendi SQL Server kurulumunuza göre düzenleyin (aşağıdaki bölüme bakın).
3. Projeyi derleyip F5 ile çalıştırın.
4. Açılan giriş ekranında kullanıcı adı olarak `Ece`, şifre olarak `1234` girin.

Giriş başarılı olduğunda gösterge paneli açılır. Giriş ekranı kapatılırsa uygulama açılmaz.

## Bağlantı Cümlesi

Uygulama varsayılan olarak aşağıdaki bağlantı cümlesini kullanır:

```text
Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True
```

- `Data Source=.` yerel SQL Server örneğini belirtir.
- `Initial Catalog=YurtOtomasyon` kullanılacak veritabanını belirtir.
- `Integrated Security=True` Windows kimlik doğrulamasıyla bağlanır.

Bağlantı cümlesi formların kodunda `baglantiCumlesi` değişkeninde tanımlıdır. Farklı bir SQL Server örneği kullanıyorsanız (örneğin `.\SQLEXPRESS` veya `(localdb)\MSSQLLocalDB`) aşağıdaki dosyalardaki `baglantiCumlesi` satırlarını aynı şekilde güncelleyin:

- `FormGiris.cs`
- `FormPanel.cs`
- `Form1.cs`
- `FormOdeme.cs`
- `FormGirisCikis.cs`
- `FormPersonel.cs`
- `FormGider.cs`
- `FormRaporlar.cs`

`App.config` dosyasında bağlantı cümlesi tutulmaz; bu dosya yalnızca .NET çalışma zamanı ayarını içerir.

## Ekranlar ve Çağırdıkları Prosedürler

| Ekran | Dosya | İşlem ve çağrılan prosedürler |
|---|---|---|
| Yönetici Girişi | `FormGiris.cs` | Giriş: `sp_YoneticiGiris` |
| Gösterge Paneli | `FormPanel.cs` | `sp_OgrenciListele`, `sp_OdemeListele`, `sp_OdaDolulukListele`, `sp_BorcluOgrenciListele`, `sp_EnCokBorcluOgrenci`, `sp_BosOdalarListele` |
| Öğrenci İşlemleri | `Form1.cs` | Listele: `sp_OgrenciListele`; Ekle: `sp_OgrenciEkle`; Güncelle: `sp_OgrenciGuncelle`; Sil: `sp_OgrenciSil` |
| Ödemeler | `FormOdeme.cs` | Listele: `sp_OdemeListele`; Ekle: `sp_OdemeEkle`; Güncelle: `sp_OdemeGuncelle`; Sil: `sp_OdemeSil` |
| Giriş - Çıkış | `FormGirisCikis.cs` | Listele: `sp_GirisCikisListele`; Ekle: `sp_GirisCikisEkle`; Güncelle: `sp_GirisCikisGuncelle`; Sil: `sp_GirisCikisSil` |
| Personel | `FormPersonel.cs` | Listele: `sp_PersonelListele`; Ekle: `sp_PersonelEkle`; Güncelle: `sp_PersonelGuncelle`; Sil: `sp_PersonelSil` |
| Giderler | `FormGider.cs` | Listele: `sp_GiderListele`; Ekle: `sp_GiderEkle`; Güncelle: `sp_GiderGuncelle`; Sil: `sp_GiderSil` |
| Raporlar | `FormRaporlar.cs` | `sp_EnCokBorcluOgrenci`, `sp_BorcluOgrenciListele`, `sp_OdaDolulukListele`, `sp_BosOdalarListele`, `sp_FiyatLogListele`, `sp_DonemTahsilat` |

### Ekranların Kullanımı

- **Gösterge Paneli:** Özet kartlar ve borçlu öğrenci listesi `Yenile` butonuyla güncellenir. Sol menüdeki ekranlardan bir işlem yapılıp geri dönüldüğünde panel verileri yeniden yüklenir.
- **Öğrenci İşlemleri:** Ad, soyad, TC, telefon, bölüm ID ve oda ID alanlarıyla öğrenci eklenir, güncellenir veya silinir. TC kimlik numarası 11 rakam olmalıdır. Listeden satır seçildiğinde bilgiler forma gelir. Ayrıca `Bağlantı Testi`, `Ödemeler` ve `Raporlar` butonları bulunur.
- **Ödemeler:** Öğrenci ID, tutar, dönem, ödeme tarihi ve durum alanları kullanılır. Tutar negatif olamaz. Durum listesinde `Ödendi` ve `Ödenmedi` seçenekleri görünür.
- **Giriş - Çıkış:** Öğrenci ID, tarih, tür, saat ve açıklama alanları kullanılır. Tür listesinde `Giriş` ve `Çıkış` seçenekleri görünür.
- **Personel:** Ad, soyad, görev ve telefon alanlarıyla personel kayıtları yönetilir.
- **Giderler:** Blok ID ve personel ID isteğe bağlıdır; boş bırakılabilir. Tür, tutar, tarih ve açıklama alanları kullanılır. Listede blok ve personel adları gösterilir.
- **Raporlar:** Butonlara basılarak ilgili rapor sonucu tabloya yüklenir. Dönem tahsilatı için `Dönem` kutusuna dönem yazılır (örnek: `2026-Kasım`).

## Ekran Görüntüleri

### Öğrenci Listesi

![Öğrenci Listesi](docs/ogrenci_listesi.png)

### Ödeme Ekranı

![Ödeme Ekranı](docs/odeme_ekrani.png)

### Borçlu Öğrenciler Raporu

![Borçlu Öğrenciler](docs/borclu_ogrenciler.png)

## Proje Yapısı

```text
YurtOtomasyon/
├── docs/
│   ├── ogrenci_listesi.png
│   ├── odeme_ekrani.png
│   └── borclu_ogrenciler.png
├── YurtOtomasyon/
│   ├── Properties/
│   ├── App.config
│   ├── Program.cs
│   ├── HataMesaji.cs
│   ├── FormGiris.cs / FormGiris.Designer.cs / FormGiris.resx
│   ├── FormPanel.cs / FormPanel.Designer.cs
│   ├── Form1.cs / Form1.Designer.cs / Form1.resx
│   ├── FormOdeme.cs / FormOdeme.Designer.cs / FormOdeme.resx
│   ├── FormGirisCikis.cs / FormGirisCikis.Designer.cs / FormGirisCikis.resx
│   ├── FormPersonel.cs / FormPersonel.Designer.cs / FormPersonel.resx
│   ├── FormGider.cs / FormGider.Designer.cs / FormGider.resx
│   ├── FormRaporlar.cs / FormRaporlar.Designer.cs / FormRaporlar.resx
│   ├── YurtOtomasyon.csproj
│   └── Sql/
│       ├── YURTOTOMASYON.sql
│       ├── YURTOTOMASYONVERİEKLEME.sql
│       └── YURTOTOMASYONINDEXLER.sql
├── YURTOTOMASYON.S.P.sql
├── YURTOTOMASYONÖZELSORGULAR.sql
├── YURTOTOMASYONTRIGGER.sql
├── YurtDiyagram.png
├── YurtOtomasyon.slnx
└── README.md
```
