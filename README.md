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
- `IX_Kitaplar_KitapAdi`, `IX_Musteriler_Ad`, `IX_Satislar_MusteriID`: Arama ve sorguları hızlandıran index'ler.

## Özel Sorgular

| Procedure | Açıklama |
|---|---|
| sp_EnPahaliKitabiGetir | En pahalı kitabı getirir |
| sp_EnCokKitapAlanMusteriyiGetir | En çok kitap alan müşteriyi getirir |

## Dosyalar

| Dosya | Açıklama |
|---|---|
| `sql/tablolar_ve_veritabani.sql` | Veritabanını ve 6 tabloyu oluşturur |
| `sql/ornek_veri.sql` | Tablolara örnek verileri ekler |
| `sql/stored_procedures.sql` | CRUD stored procedure'leri |
| `sql/trigger_index.sql` | Stok trigger'ı ve index'ler |
| `sql/ozel_sorgular.sql` | En pahalı kitap ve en çok kitap alan müşteri sorguları |
| `gorseller/kitapci_diyagram.png` | ER diyagramı |

## Kurulum

1. `sql/tablolar_ve_veritabani.sql` dosyasını SQL Server'da çalıştırın. Böylece `KitapciDB` veritabanı ve tablolar oluşur.
2. Ardından `sql/ornek_veri.sql` dosyasını çalıştırın. Örnek veriler tablolara eklenir.
3. `sql/stored_procedures.sql` dosyasını çalıştırın. Stored procedure'ler oluşur.
4. `sql/trigger_index.sql` dosyasını çalıştırın. Stok trigger'ı ve index'ler oluşur.
5. `sql/ozel_sorgular.sql` dosyasını çalıştırın. Özel sorgu procedure'leri oluşur.

## Örnek Veriler

- 4 kategori, 4 yazar, 3 yayınevi, 6 kitap, 4 müşteri ve 7 satış kaydı vardır.
