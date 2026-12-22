# Kitapçı Otomasyonu (VTYS Final Projesi)

Erdem Aşık

VTYS final projesi için Kitapçı veritabanını ve C# WinForms arayüzünü hazırladım. Veritabanı tarafı SQL Server'da, arayüz Visual Studio'da C# ile yapıldı.

Veritabanında 7 tablo var: Kategoriler, Yazarlar, Yayinevleri, Kitaplar, Musteriler, Satislar ve IslemLoglari. Uygulamadaki ekleme, silme, güncelleme ve listeleme işlemlerinin hepsi stored procedure'ler üzerinden yapılıyor; kodun içinde SQL sorgusu yazmadım.

## Hızlı Özet

7 tablo (11 FK) · 33 SP · 9 trigger · 3 index · 2 view · 11 ekran

## ER Diyagramı

![ER Diyagramı](gorseller/kitapci_diyagram.png)

## Tablolar

- **Kategoriler:** KategoriID (PK), KategoriAdi
- **Yazarlar:** YazarID (PK), Ad, Soyad
- **Yayinevleri:** YayineviID (PK), YayineviAdi
- **Kitaplar:** KitapID (PK), KitapAdi, Fiyat, StokAdedi, KategoriID (FK), YazarID (FK), YayineviID (FK)
- **Musteriler:** MusteriID (PK), Ad, Soyad
- **Satislar:** SatisID (PK), MusteriID (FK), KitapID (FK), Adet, Tarih
- **IslemLoglari:** LogID (PK), IslemTuru, TabloAdi, KayitID, Aciklama, IslemTarihi, KategoriID (FK), YazarID (FK), YayineviID (FK), KitapID (FK), MusteriID (FK), SatisID (FK)

İlişkiler:

- Bir kategoride, yazarda veya yayınevinde birden fazla kitap olabilir (Kategoriler, Yazarlar ve Yayinevleri Kitaplar ile 1 - N).
- Bir müşterinin birden fazla satışı olabilir (Musteriler - Satislar 1 - N).
- Bir kitap birden fazla satışta geçebilir (Kitaplar - Satislar 1 - N).
- IslemLoglari diğer 6 tabloyla da 1 - N ilişkilidir. KategoriID, YazarID, YayineviID, KitapID, MusteriID ve SatisID sütunları ilgili tablolara yabancı anahtarla (FK) bağlıdır. Kayıt silindiğinde log satırı silinmesin diye bu FK'lerde `ON DELETE SET NULL` kullanıldı; yani ilgili kayıt silinince FK sütunu NULL olur, log kaydı ve KayitID kalır. Böylece 7 tablonun tamamı birbiriyle ilişkilidir.

## Stored Procedure'ler

Her tablo için listeleme, ekleme, güncelleme ve silme procedure'ü var (Kategoriler, Yazarlar, Yayinevleri, Kitaplar, Musteriler, Satislar için `sp_<Tablo>_Select`, `_Insert`, `_Update`, `_Delete`). Toplam 24 tane CRUD procedure'ü.

Özel sorgular:

- `sp_EnPahaliKitabiGetir` - en pahalı kitabı getirir
- `sp_EnCokSatanKitabiGetir` - en çok satan kitabı getirir
- `sp_EnCokKitapAlanMusteriyiGetir` - en çok kitap alan müşteriyi getirir

```sql
EXEC sp_EnPahaliKitabiGetir;           -- Sapiens, 150,00 TL
EXEC sp_EnCokSatanKitabiGetir;          -- 1984, 3 adet
EXEC sp_EnCokKitapAlanMusteriyiGetir;   -- Ahmet Yılmaz, 4 adet
```

İstatistik için:

- `sp_GenelOzet` - kitap sayısı, toplam stok, satış adedi ve toplam ciro
- `sp_KategoriSatisOzeti` - kategoriye göre satış adedi ve ciro
- `sp_EnCokSatanKitaplar` - en çok satan 3 kitap

## Trigger ve Index

Stok için 3 trigger var:

- `trg_SatisEkle_StokDusur` - satış eklenince stoktan düşer
- `trg_SatisGuncelle_StokDuzelt` - satış güncellenince eski adet stoğa döner, yeni adet düşer
- `trg_SatisSil_StokGeriEkle` - satış silinince adet stoğa geri eklenir

Log için her tabloda birer trigger var (`trg_Kategori_Log`, `trg_Yazar_Log`, `trg_Yayinevi_Log`, `trg_Kitap_Log`, `trg_Musteri_Log`, `trg_Satis_Log`). Ekleme, güncelleme ve silme işlemlerini `IslemLoglari` tablosuna yazıyor. Log satırında ilgili tablonun FK sütunu (KategoriID, YazarID, YayineviID, KitapID, MusteriID veya SatisID) doldurulur; silme logunda bu sütun NULL kalır, KayitID silinen kaydın numarasını tutar.

Index'ler: `IX_Kitaplar_KitapAdi`, `IX_Musteriler_Ad`, `IX_Satislar_MusteriID`.

## View'lar

- `vw_KitapDetay` - kitapları kategori, yazar ve yayınevi adıyla listeler
- `vw_SatisDetay` - satışları müşteri adı, kitap adı ve tutar ile listeler

Detay ekranında bu view'lar `sp_KitapDetayListele` ve `sp_SatisDetayListele` ile listeleniyor. Log ekranı da `sp_IslemLoglariListele` ile kayıtları en yeniden eskiye gösteriyor.

## C# Arayüzü

Arayüz `KitapciOtomasyon` klasöründe. Visual Studio'da `KitapciOtomasyon.sln` açılıp F5 ile çalıştırılıyor.

Ana ekrandan Kategoriler, Yazarlar, Yayınevleri, Kitaplar, Müşteriler, Satışlar, Raporlar, Detaylar, İstatistik ve İşlem Logları ekranlarına geçiliyor. Tablo ekranlarında ekle, güncelle, sil ve temizle butonları var; satıra tıklayınca bilgiler alttaki kutulara geliyor. Kitaplar ve Satışlar ekranlarında kategori, yazar, yayınevi, müşteri ve kitap ID yazmak yerine açılır listeden seçiliyor. Kitaplar ve Müşteriler ekranlarındaki arama kutusuyla kayıtlar filtreleniyor. Ana ekranda `sp_GenelOzet` ile kitap, stok, satış ve ciro bilgisi tek satırda gösteriliyor. Raporlar ekranında üç özel sorgu, Detaylar'da iki view, İstatistik'te özet kartları ve tablolar, İşlem Logları'nda da yapılan işlemlerin listesi var.

Bağlantı cümlesi `App.config` içinde. `DbHelper.cs`'de bütün komutlar `CommandType.StoredProcedure` ile çağrılıyor. Renkler ve buton görünümleri için `Tema.cs` var.

Satış eklerken stok yetersizse veya adet 0 ya da negatifse işlemi stored procedure engelliyor.

## Ekran Görüntüleri

**Ana ekran**

![Ana Ekran](gorseller/uygulama_ana_ekran.png)

**Kategoriler**

![Kategoriler](gorseller/uygulama_kategoriler.png)

**Yazarlar**

![Yazarlar](gorseller/uygulama_yazarlar.png)

**Yayınevleri**

![Yayınevleri](gorseller/uygulama_yayinevleri.png)

**Kitaplar**

![Kitaplar](gorseller/uygulama_kitaplar.png)

**Müşteriler**

![Müşteriler](gorseller/uygulama_musteriler.png)

**Satışlar**

![Satışlar](gorseller/uygulama_satislar.png)

**Raporlar**

![Raporlar](gorseller/uygulama_raporlar.png)

**Detaylar**

![Detaylar](gorseller/uygulama_detaylar.png)

**İstatistik**

![İstatistik](gorseller/uygulama_istatistik.png)

**İşlem Logları**

![İşlem Logları](gorseller/uygulama_islem_loglari.png)

## Kurulum

1. SSMS'te `SQL` klasöründeki dosyaları sırayla çalıştır: `01_Veritabani_ve_Tablolar.sql`, `02_Ornek_Veriler.sql`, `03_Stored_Procedures.sql`, `04_Trigger_ve_Index.sql`, `05_Viewlar.sql`, `06_Istatistik_Procedureleri.sql`, `07_IslemLoglari.sql`.
2. `KitapciOtomasyon/App.config` içindeki `Data Source=.` kısmını kendi SQL Server adına göre değiştir (yerel kurulumda `.` yeterli).
3. `KitapciOtomasyon/KitapciOtomasyon.sln` dosyasını Visual Studio ile açıp F5 ile çalıştır.

Örnek verilerde 6 kategori, 6 yazar, 4 yayınevi, 6 kitap, 6 müşteri ve 7 satış kaydı var. İşlem logları tablolarda ekleme, güncelleme veya silme yapıldıkça otomatik oluşuyor.

## Dosyalar

- `SQL/01_Veritabani_ve_Tablolar.sql` - veritabanını ve 7 tabloyu oluşturur
- `SQL/02_Ornek_Veriler.sql` - örnek verileri ekler
- `SQL/03_Stored_Procedures.sql` - CRUD ve özel sorgu procedure'leri
- `SQL/04_Trigger_ve_Index.sql` - stok trigger'ları ve index'ler
- `SQL/05_Viewlar.sql` - view'lar ve detay listeleme procedure'leri
- `SQL/06_Istatistik_Procedureleri.sql` - istatistik procedure'leri
- `SQL/07_IslemLoglari.sql` - log trigger'ları ve log listeleme procedure'ü
- `KitapciOtomasyon/` - C# WinForms uygulaması (`Frm*.cs`, `DbHelper.cs`, `Tema.cs`, `App.config`)
- `gorseller/` - ER diyagramı ve uygulama ekran görüntüleri
