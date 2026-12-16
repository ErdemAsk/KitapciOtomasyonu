# KitapciDB - VTYS Final Projesi

- **Ad Soyad:** Erdem Aşık
- **Öğrenci No:** 2512503056

## Proje Hakkında

Kitapçı veritabanı projesi. Kitaplar, yazarlar, yayınevleri, kategoriler, müşteriler ve satışlar olmak üzere 6 tablodan oluşur.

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

## Dosyalar

| Dosya | Açıklama |
|---|---|
| `tablolar_ve_veritabani.sql` | Veritabanını ve 6 tabloyu oluşturur |
| `ornek_veri.sql` | Tablolara örnek verileri ekler |
| `gorseller/kitapci_diyagram.png` | ER diyagramı |

## Kurulum

1. `tablolar_ve_veritabani.sql` dosyasını SQL Server'da çalıştırın. Böylece `KitapciDB` veritabanı ve tablolar oluşur.
2. Ardından `ornek_veri.sql` dosyasını çalıştırın. Örnek veriler tablolara eklenir.

## Örnek Veriler

- 4 kategori, 4 yazar, 3 yayınevi, 6 kitap, 4 müşteri ve 7 satış kaydı vardır.
