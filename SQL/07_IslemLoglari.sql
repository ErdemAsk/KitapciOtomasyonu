USE KitapciDB;
GO

-- Tablolardaki ekleme, guncelleme ve silme islemlerini IslemLoglari tablosuna kaydeden trigger'lar
-- Her log satiri ilgili tablonun FK sutununu da doldurur.
-- Silme logunda kayit artik olmadigi icin FK sutunu NULL yazilir; KayitID yine eski ID'yi tutar.

IF OBJECT_ID(N'trg_Kategori_Log', N'TR') IS NOT NULL DROP TRIGGER trg_Kategori_Log;
GO
CREATE TRIGGER trg_Kategori_Log
ON Kategoriler
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, KategoriID, Aciklama)
    SELECT N'EKLEME', N'Kategoriler', i.KategoriID, i.KategoriID, N'Kategori eklendi: ' + i.KategoriAdi
    FROM inserted i
    WHERE NOT EXISTS (SELECT 1 FROM deleted);

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, KategoriID, Aciklama)
    SELECT N'GÜNCELLEME', N'Kategoriler', i.KategoriID, i.KategoriID, N'Kategori güncellendi: ' + i.KategoriAdi
    FROM inserted i
    INNER JOIN deleted d ON i.KategoriID = d.KategoriID;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, KategoriID, Aciklama)
    SELECT N'SİLME', N'Kategoriler', d.KategoriID, NULL, N'Kategori silindi: ' + d.KategoriAdi
    FROM deleted d
    WHERE NOT EXISTS (SELECT 1 FROM inserted);
END;
GO

IF OBJECT_ID(N'trg_Yazar_Log', N'TR') IS NOT NULL DROP TRIGGER trg_Yazar_Log;
GO
CREATE TRIGGER trg_Yazar_Log
ON Yazarlar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, YazarID, Aciklama)
    SELECT N'EKLEME', N'Yazarlar', i.YazarID, i.YazarID, N'Yazar eklendi: ' + i.Ad + N' ' + i.Soyad
    FROM inserted i
    WHERE NOT EXISTS (SELECT 1 FROM deleted);

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, YazarID, Aciklama)
    SELECT N'GÜNCELLEME', N'Yazarlar', i.YazarID, i.YazarID, N'Yazar güncellendi: ' + i.Ad + N' ' + i.Soyad
    FROM inserted i
    INNER JOIN deleted d ON i.YazarID = d.YazarID;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, YazarID, Aciklama)
    SELECT N'SİLME', N'Yazarlar', d.YazarID, NULL, N'Yazar silindi: ' + d.Ad + N' ' + d.Soyad
    FROM deleted d
    WHERE NOT EXISTS (SELECT 1 FROM inserted);
END;
GO

IF OBJECT_ID(N'trg_Yayinevi_Log', N'TR') IS NOT NULL DROP TRIGGER trg_Yayinevi_Log;
GO
CREATE TRIGGER trg_Yayinevi_Log
ON Yayinevleri
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, YayineviID, Aciklama)
    SELECT N'EKLEME', N'Yayinevleri', i.YayineviID, i.YayineviID, N'Yayınevi eklendi: ' + i.YayineviAdi
    FROM inserted i
    WHERE NOT EXISTS (SELECT 1 FROM deleted);

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, YayineviID, Aciklama)
    SELECT N'GÜNCELLEME', N'Yayinevleri', i.YayineviID, i.YayineviID, N'Yayınevi güncellendi: ' + i.YayineviAdi
    FROM inserted i
    INNER JOIN deleted d ON i.YayineviID = d.YayineviID;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, YayineviID, Aciklama)
    SELECT N'SİLME', N'Yayinevleri', d.YayineviID, NULL, N'Yayınevi silindi: ' + d.YayineviAdi
    FROM deleted d
    WHERE NOT EXISTS (SELECT 1 FROM inserted);
END;
GO

IF OBJECT_ID(N'trg_Kitap_Log', N'TR') IS NOT NULL DROP TRIGGER trg_Kitap_Log;
GO
CREATE TRIGGER trg_Kitap_Log
ON Kitaplar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, KitapID, Aciklama)
    SELECT N'EKLEME', N'Kitaplar', i.KitapID, i.KitapID,
           N'Kitap eklendi: ' + i.KitapAdi + N' (Stok: ' + CAST(i.StokAdedi AS NVARCHAR(10)) + N')'
    FROM inserted i
    WHERE NOT EXISTS (SELECT 1 FROM deleted);

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, KitapID, Aciklama)
    SELECT N'GÜNCELLEME', N'Kitaplar', i.KitapID, i.KitapID,
           N'Kitap güncellendi: ' + i.KitapAdi + N' (Stok: ' + CAST(i.StokAdedi AS NVARCHAR(10)) + N')'
    FROM inserted i
    INNER JOIN deleted d ON i.KitapID = d.KitapID;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, KitapID, Aciklama)
    SELECT N'SİLME', N'Kitaplar', d.KitapID, NULL, N'Kitap silindi: ' + d.KitapAdi
    FROM deleted d
    WHERE NOT EXISTS (SELECT 1 FROM inserted);
END;
GO

IF OBJECT_ID(N'trg_Musteri_Log', N'TR') IS NOT NULL DROP TRIGGER trg_Musteri_Log;
GO
CREATE TRIGGER trg_Musteri_Log
ON Musteriler
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, MusteriID, Aciklama)
    SELECT N'EKLEME', N'Musteriler', i.MusteriID, i.MusteriID, N'Müşteri eklendi: ' + i.Ad + N' ' + i.Soyad
    FROM inserted i
    WHERE NOT EXISTS (SELECT 1 FROM deleted);

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, MusteriID, Aciklama)
    SELECT N'GÜNCELLEME', N'Musteriler', i.MusteriID, i.MusteriID, N'Müşteri güncellendi: ' + i.Ad + N' ' + i.Soyad
    FROM inserted i
    INNER JOIN deleted d ON i.MusteriID = d.MusteriID;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, MusteriID, Aciklama)
    SELECT N'SİLME', N'Musteriler', d.MusteriID, NULL, N'Müşteri silindi: ' + d.Ad + N' ' + d.Soyad
    FROM deleted d
    WHERE NOT EXISTS (SELECT 1 FROM inserted);
END;
GO

IF OBJECT_ID(N'trg_Satis_Log', N'TR') IS NOT NULL DROP TRIGGER trg_Satis_Log;
GO
CREATE TRIGGER trg_Satis_Log
ON Satislar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, SatisID, Aciklama)
    SELECT N'EKLEME', N'Satislar', i.SatisID, i.SatisID,
           N'Satış eklendi: ' + CAST(i.Adet AS NVARCHAR(10)) + N' adet ' + k.KitapAdi
    FROM inserted i
    INNER JOIN Kitaplar k ON k.KitapID = i.KitapID
    WHERE NOT EXISTS (SELECT 1 FROM deleted);

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, SatisID, Aciklama)
    SELECT N'GÜNCELLEME', N'Satislar', i.SatisID, i.SatisID,
           N'Satış güncellendi: ' + CAST(i.Adet AS NVARCHAR(10)) + N' adet ' + k.KitapAdi
    FROM inserted i
    INNER JOIN deleted d ON i.SatisID = d.SatisID
    INNER JOIN Kitaplar k ON k.KitapID = i.KitapID;

    INSERT INTO IslemLoglari (IslemTuru, TabloAdi, KayitID, SatisID, Aciklama)
    SELECT N'SİLME', N'Satislar', d.SatisID, NULL,
           N'Satış silindi: ' + CAST(d.Adet AS NVARCHAR(10)) + N' adet ' + k.KitapAdi
    FROM deleted d
    INNER JOIN Kitaplar k ON k.KitapID = d.KitapID
    WHERE NOT EXISTS (SELECT 1 FROM inserted);
END;
GO

-- Log kayitlarini en yeniden eskiye listeler
IF OBJECT_ID(N'sp_IslemLoglariListele', N'P') IS NOT NULL DROP PROCEDURE sp_IslemLoglariListele;
GO
CREATE PROCEDURE sp_IslemLoglariListele
AS
BEGIN
    SELECT LogID AS 'LOG NO',
           IslemTuru AS 'İŞLEM',
           TabloAdi AS 'TABLO',
           KayitID AS 'KAYIT NO',
           Aciklama AS 'AÇIKLAMA',
           IslemTarihi AS 'TARİH'
    FROM IslemLoglari
    ORDER BY LogID DESC;
END;
GO
