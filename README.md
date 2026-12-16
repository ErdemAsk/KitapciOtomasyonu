# KitapciDB - VTYS Final Projesi

- **Ad Soyad:** Erdem Aşık
- **Öğrenci No:** 2512503056

## Proje Hakkında

Kitapçı veritabanı projesi. Kitaplar, yazarlar, yayınevleri, kategoriler, müşteriler ve satışlar olmak üzere 6 tablodan oluşur. Ekleme, güncelleme, silme ve listeleme işlemleri stored procedure'ler ile yapılır.

## Tablolar

| Tablo | Sütunlar |
|---|---|
| Kategoriler | KategoriID (PK), KategoriAdi |
| Yazarlar | YazarID (PK), Ad, Soyad |
| Yayinevleri | YayineviID (PK), YayineviAdi |
| Kitaplar | KitapID (PK), KitapAdi, Fiyat, StokAdedi, KategoriID (FK), YazarID (FK), YayineviID (FK) |
| Musteriler | MusteriID (PK), Ad, Soyad |
| Satislar | SatisID (PK), MusteriID (FK), KitapID (FK), Adet, Tarih |

## İlişkiler

- Bir kategoride birden fazla kitap olabilir. (Kategoriler 1 - N Kitaplar)
- Bir yazarın birden fazla kitabı olabilir. (Yazarlar 1 - N Kitaplar)
- Bir yayınevinin birden fazla kitabı olabilir. (Yayinevleri 1 - N Kitaplar)
- Bir müşterinin birden fazla satışı olabilir. (Musteriler 1 - N Satislar)
- Bir kitap birden fazla satışta yer alabilir. (Kitaplar 1 - N Satislar)

## ER Diyagramı

![ER Diyagramı](gorseller/kitapci_diyagram.png)

## Kullanılan Teknolojiler

- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

## Stored Procedure'ler (CRUD)

Her tablo için ekle, güncelle, sil ve listele stored procedure'leri vardır.

| Tablo | Ekle | Güncelle | Sil | Listele |
|---|---|---|---|---|
| Kategoriler | sp_KategoriEkle | sp_KategoriGuncelle | sp_KategoriSil | sp_KategorileriListele |
| Yazarlar | sp_YazarEkle | sp_YazarGuncelle | sp_YazarSil | sp_YazarlariListele |
| Yayinevleri | sp_YayineviEkle | sp_YayineviGuncelle | sp_YayineviSil | sp_YayinevleriniListele |
| Kitaplar | sp_KitapEkle | sp_KitapGuncelle | sp_KitapSil | sp_KitaplariListele |
| Musteriler | sp_MusteriEkle | sp_MusteriGuncelle | sp_MusteriSil | sp_MusterileriListele |
| Satislar | sp_SatisEkle | sp_SatisGuncelle | sp_SatisSil | sp_SatislariListele |

## Dosyalar

| Dosya | Açıklama |
|---|---|
| `sql/tablolar_ve_veritabani.sql` | Veritabanını ve 6 tabloyu oluşturur |
| `sql/ornek_veri.sql` | Tablolara örnek verileri ekler |
| `sql/01_kategoriler_crud.sql` - `sql/06_satislar_crud.sql` | CRUD stored procedure'leri |
| `gorseller/kitapci_diyagram.png` | ER diyagramı |

## Kurulum

1. `sql/tablolar_ve_veritabani.sql` dosyasını SQL Server'da çalıştırın. Böylece `KitapciDB` veritabanı ve tablolar oluşur.
2. Ardından `sql/ornek_veri.sql` dosyasını çalıştırın. Örnek veriler tablolara eklenir.
3. `sql/01_kategoriler_crud.sql` ile `sql/06_satislar_crud.sql` arasındaki dosyaları sırayla çalıştırın. Stored procedure'ler oluşur.

## Örnek Veriler

- 4 kategori, 4 yazar, 3 yayınevi, 6 kitap, 4 müşteri ve 7 satış kaydı vardır.
