# KitapciDB - VTYS Final Projesi

- **Ad Soyad:** Erdem Aşık
- **Öğrenci No:** 2512503056

## Proje Hakkında

Kitapçı veritabanı projesi. Kitaplar, yazarlar, yayınevleri, kategoriler, müşteriler, satışlar ve işlem logları olmak üzere 7 tablodan oluşur. Ekleme, güncelleme, silme ve listeleme işlemleri stored procedure'ler ile yapılır. Kitapları ve satışları ilişkili tablolarla birlikte gösteren view'lar, detay ekranı, istatistik ekranı ve işlem logları ekranı bulunur. Projenin masaüstü arayüzü C# WinForms ile `KitapciOtomasyon` klasöründe hazırlanmıştır.

| Bölüm | Klasör | Açıklama |
|---|---|---|
| Veritabanı | `SQL/` | Tablolar, örnek veriler, stored procedure'ler, trigger, index ve view'lar |
| Masaüstü uygulaması | `KitapciOtomasyon/` | C# WinForms arayüzü (sadece stored procedure çağırır) |

## Tablolar

| Tablo | Sütunlar |
|---|---|
| Kategoriler | KategoriID (PK), KategoriAdi |
| Yazarlar | YazarID (PK), Ad, Soyad |
| Yayinevleri | YayineviID (PK), YayineviAdi |
| Kitaplar | KitapID (PK), KitapAdi, Fiyat, StokAdedi, KategoriID (FK), YazarID (FK), YayineviID (FK) |
| Musteriler | MusteriID (PK), Ad, Soyad |
| Satislar | SatisID (PK), MusteriID (FK), KitapID (FK), Adet, Tarih |
| IslemLoglari | LogID (PK), IslemTuru, TabloAdi, KayitID, Aciklama, IslemTarihi |

## İlişkiler

- Bir kategoride birden fazla kitap olabilir. (Kategoriler 1 - N Kitaplar)
- Bir yazarın birden fazla kitabı olabilir. (Yazarlar 1 - N Kitaplar)
- Bir yayınevinin birden fazla kitabı olabilir. (Yayinevleri 1 - N Kitaplar)
- Bir müşterinin birden fazla satışı olabilir. (Musteriler 1 - N Satislar)
- Bir kitap birden fazla satışta yer alabilir. (Kitaplar 1 - N Satislar)
- IslemLoglari tablosu, diğer tablolardaki değişiklikleri kaydeden bağımsız bir log tablosudur. Kayıtlar silinse bile log kayıtları korunsun diye yabancı anahtar (FK) içermez.

## ER Diyagramı

![ER Diyagramı](gorseller/kitapci_diyagram.png)

## Kullanılan Teknolojiler

- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- C# (.NET Framework 4.7.2)
- Windows Forms
- ADO.NET (System.Data.SqlClient)

## Stored Procedure'ler (CRUD)

Her tablo için ekle, güncelle, sil ve listele stored procedure'leri vardır.

| Tablo | Listele | Ekle | Güncelle | Sil |
|---|---|---|---|---|
| Kategoriler | sp_Kategori_Select | sp_Kategori_Insert | sp_Kategori_Update | sp_Kategori_Delete |
| Yazarlar | sp_Yazar_Select | sp_Yazar_Insert | sp_Yazar_Update | sp_Yazar_Delete |
| Yayinevleri | sp_Yayinevi_Select | sp_Yayinevi_Insert | sp_Yayinevi_Update | sp_Yayinevi_Delete |
| Kitaplar | sp_Kitap_Select | sp_Kitap_Insert | sp_Kitap_Update | sp_Kitap_Delete |
| Musteriler | sp_Musteri_Select | sp_Musteri_Insert | sp_Musteri_Update | sp_Musteri_Delete |
| Satislar | sp_Satis_Select | sp_Satis_Insert | sp_Satis_Update | sp_Satis_Delete |

## Trigger ve Index

- `trg_SatisEkle_StokDusur`: Satış eklendiğinde ilgili kitabın stok adedini satılan adet kadar düşürür.
- `trg_SatisGuncelle_StokDuzelt`: Satış güncellenince eski adedi stoğa geri ekler, yeni adedi stoktan düşürür.
- `trg_SatisSil_StokGeriEkle`: Satış silinince satılan adedi stoğa geri ekler.
- `trg_Kategori_Log`, `trg_Yazar_Log`, `trg_Yayinevi_Log`, `trg_Kitap_Log`, `trg_Musteri_Log`, `trg_Satis_Log`: Tablolardaki ekleme, güncelleme ve silme işlemlerini `IslemLoglari` tablosuna otomatik kaydeder.
- `IX_Kitaplar_KitapAdi`, `IX_Musteriler_Ad`, `IX_Satislar_MusteriID`: Arama ve sorguları hızlandıran index'ler.

## View'lar

| View | Açıklama |
|---|---|
| vw_KitapDetay | Kitapları kategori, yazar ve yayınevi adlarıyla birlikte listeler |
| vw_SatisDetay | Satışları müşteri adı, kitap adı ve toplam tutar ile birlikte listeler |

Detay ekranındaki listeler `sp_KitapDetayListele` ve `sp_SatisDetayListele` stored procedure'leri ile bu view'lardan getirilir.

## Özel Sorgular

| Procedure | Açıklama |
|---|---|
| sp_EnPahaliKitabiGetir | En pahalı kitabı getirir |
| sp_EnCokSatanKitabiGetir | En çok satan kitabı getirir |
| sp_EnCokKitapAlanMusteriyiGetir | En çok kitap alan müşteriyi getirir |

## İstatistik Procedure'leri

| Procedure | Açıklama |
|---|---|
| sp_GenelOzet | Kitap sayısı, toplam stok, satış adedi ve toplam ciroyu getirir |
| sp_KategoriSatisOzeti | Kategori bazında satış adedi ve ciro getirir |
| sp_EnCokSatanKitaplar | En çok satan 3 kitabı getirir |

## İşlem Logları

Tablolarda yapılan ekleme, güncelleme ve silme işlemleri trigger'lar ile `IslemLoglari` tablosuna kaydedilir. Kayıtlar silindikten sonra da log kayıtları tabloda kalır.

| Yapı | Açıklama |
|---|---|
| IslemLoglari | LogID, IslemTuru, TabloAdi, KayitID, Aciklama, IslemTarihi sütunlarını içerir |
| sp_IslemLoglariListele | Log kayıtlarını en yeniden eskiye listeler |

## C# WinForms Uygulaması

Masaüstü otomasyonu `KitapciOtomasyon` klasöründedir. Visual Studio'da `KitapciOtomasyon/KitapciOtomasyon.sln` dosyası açılarak çalıştırılır.

- Veritabanı bağlantı cümlesi `App.config` dosyasında tutulur.
- `DbHelper.cs` içindeki komutlar `CommandType.StoredProcedure` ile çalıştırılır. Uygulamada elle SQL sorgusu yazılmamıştır.
- `Tema.cs` formlardaki ortak renk, buton ve tablo görünüm ayarlarını uygular.
- Ana ekrandan Kategoriler, Yazarlar, Yayınevleri, Kitaplar, Müşteriler, Satışlar, Raporlar, Detaylar, İstatistik ve İşlem Logları ekranlarına geçilir.
- Tablo ekranlarında listeleme, ekleme, güncelleme, silme ve formu temizleme işlemleri vardır. Kayıt seçilince bilgileri alttaki alanlara gelir.
- Raporlar ekranında en pahalı kitap, en çok satan kitap ve en çok kitap alan müşteri stored procedure'ler ile getirilir.
- Detaylar ekranında kitaplar ve satışlar view'lar üzerinden ilişkili bilgileriyle listelenir.
- İstatistik ekranında kitap sayısı, stok, satış adedi ve ciro kartları ile kategori satış özeti ve en çok satan kitaplar gösterilir.
- İşlem Logları ekranında tablolardaki ekleme, güncelleme ve silme işlemleri en yeniden eskiye listelenir.
- Satış ekleme, güncelleme ve silme işlemlerinde stok `trg_SatisEkle_StokDusur`, `trg_SatisGuncelle_StokDuzelt` ve `trg_SatisSil_StokGeriEkle` trigger'ları ile güncellenir.
- Satış eklerken stok yetersizse veya adet 0 ya da negatifse işlem stored procedure tarafından engellenir.

### Ana Ekran

![Ana Ekran](gorseller/uygulama_ana_ekran.png)

### Kategoriler

![Kategoriler](gorseller/uygulama_kategoriler.png)

### Yazarlar

![Yazarlar](gorseller/uygulama_yazarlar.png)

### Yayınevleri

![Yayınevleri](gorseller/uygulama_yayinevleri.png)

### Kitaplar

![Kitaplar](gorseller/uygulama_kitaplar.png)

### Müşteriler

![Müşteriler](gorseller/uygulama_musteriler.png)

### Satışlar

![Satışlar](gorseller/uygulama_satislar.png)

### Raporlar

![Raporlar](gorseller/uygulama_raporlar.png)

### Detaylar

![Detaylar](gorseller/uygulama_detaylar.png)

### İstatistik

![İstatistik](gorseller/uygulama_istatistik.png)

### İşlem Logları

![İşlem Logları](gorseller/uygulama_islem_loglari.png)

## Dosyalar

| Dosya | Açıklama |
|---|---|
| `SQL/01_Veritabani_ve_Tablolar.sql` | Veritabanını ve 7 tabloyu oluşturur |
| `SQL/02_Ornek_Veriler.sql` | Tablolara örnek verileri ekler |
| `SQL/03_Stored_Procedures.sql` | CRUD ve özel sorgu stored procedure'leri |
| `SQL/04_Trigger_ve_Index.sql` | Stok trigger'ları ve index'ler |
| `SQL/05_Viewlar.sql` | View'lar ve detay listeleme stored procedure'leri |
| `SQL/06_Istatistik_Procedureleri.sql` | İstatistik stored procedure'leri |
| `SQL/07_IslemLoglari.sql` | İşlem logu trigger'ları ve log listeleme procedure'ü |
| `KitapciOtomasyon/` | C# WinForms otomasyonu (formlar, `DbHelper.cs`, `Tema.cs`, `App.config`) |
| `gorseller/kitapci_diyagram.png` | ER diyagramı |
| `gorseller/uygulama_*.png` | Uygulama ekran görüntüleri |

## Kurulum

1. `SQL/01_Veritabani_ve_Tablolar.sql` dosyasını SQL Server'da çalıştırın. Böylece `KitapciDB` veritabanı ve tablolar oluşur.
2. Ardından `SQL/02_Ornek_Veriler.sql` dosyasını çalıştırın. Örnek veriler tablolara eklenir.
3. `SQL/03_Stored_Procedures.sql` dosyasını çalıştırın. CRUD ve özel sorgu procedure'leri oluşur.
4. `SQL/04_Trigger_ve_Index.sql` dosyasını çalıştırın. Stok trigger'ları ve index'ler oluşur.
5. `SQL/05_Viewlar.sql` dosyasını çalıştırın. View'lar ve detay listeleme procedure'leri oluşur.
6. `SQL/06_Istatistik_Procedureleri.sql` dosyasını çalıştırın. İstatistik procedure'leri oluşur.
7. `SQL/07_IslemLoglari.sql` dosyasını çalıştırın. İşlem logu trigger'ları ve log listeleme procedure'ü oluşur.
8. `KitapciOtomasyon/KitapciOtomasyon.sln` dosyasını Visual Studio ile açıp çalıştırın. Bağlantı cümlesi `KitapciOtomasyon/App.config` içindedir; SQL Server adınız farklıysa `Data Source` kısmını değiştirin.

## Örnek Veriler

- 4 kategori, 4 yazar, 3 yayınevi, 6 kitap, 4 müşteri ve 7 satış kaydı vardır.
- İşlem logları, tablolarda yapılan ekleme, güncelleme ve silme işlemlerinde otomatik olarak oluşur.
