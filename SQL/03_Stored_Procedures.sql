USE KitapciDB;
GO

-- Kategoriler
CREATE PROCEDURE sp_Kategori_Select
AS
BEGIN
    SELECT KategoriID AS 'ID',
           KategoriAdi AS 'KATEGORİ ADI'
    FROM Kategoriler;
END;
GO

CREATE PROCEDURE sp_Kategori_Insert
    @KategoriAdi NVARCHAR(100)
AS
BEGIN
    INSERT INTO Kategoriler (KategoriAdi)
    VALUES (@KategoriAdi);
END;
GO

CREATE PROCEDURE sp_Kategori_Update
    @KategoriID INT,
    @KategoriAdi NVARCHAR(100)
AS
BEGIN
    UPDATE Kategoriler
    SET KategoriAdi = @KategoriAdi
    WHERE KategoriID = @KategoriID;
END;
GO

CREATE PROCEDURE sp_Kategori_Delete
    @KategoriID INT
AS
BEGIN
    DELETE FROM Kategoriler
    WHERE KategoriID = @KategoriID;
END;
GO

-- Yazarlar
CREATE PROCEDURE sp_Yazar_Select
AS
BEGIN
    SELECT YazarID AS 'ID',
           Ad AS 'AD',
           Soyad AS 'SOYAD'
    FROM Yazarlar;
END;
GO

CREATE PROCEDURE sp_Yazar_Insert
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    INSERT INTO Yazarlar (Ad, Soyad)
    VALUES (@Ad, @Soyad);
END;
GO

CREATE PROCEDURE sp_Yazar_Update
    @YazarID INT,
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    UPDATE Yazarlar
    SET Ad = @Ad,
        Soyad = @Soyad
    WHERE YazarID = @YazarID;
END;
GO

CREATE PROCEDURE sp_Yazar_Delete
    @YazarID INT
AS
BEGIN
    DELETE FROM Yazarlar
    WHERE YazarID = @YazarID;
END;
GO

-- Yayinevleri
CREATE PROCEDURE sp_Yayinevi_Select
AS
BEGIN
    SELECT YayineviID AS 'ID',
           YayineviAdi AS 'YAYINEVİ ADI'
    FROM Yayinevleri;
END;
GO

CREATE PROCEDURE sp_Yayinevi_Insert
    @YayineviAdi NVARCHAR(200)
AS
BEGIN
    INSERT INTO Yayinevleri (YayineviAdi)
    VALUES (@YayineviAdi);
END;
GO

CREATE PROCEDURE sp_Yayinevi_Update
    @YayineviID INT,
    @YayineviAdi NVARCHAR(200)
AS
BEGIN
    UPDATE Yayinevleri
    SET YayineviAdi = @YayineviAdi
    WHERE YayineviID = @YayineviID;
END;
GO

CREATE PROCEDURE sp_Yayinevi_Delete
    @YayineviID INT
AS
BEGIN
    DELETE FROM Yayinevleri
    WHERE YayineviID = @YayineviID;
END;
GO

-- Kitaplar
CREATE PROCEDURE sp_Kitap_Select
AS
BEGIN
    SELECT KitapID AS 'ID',
           KitapAdi AS 'KİTAP ADI',
           Fiyat AS 'FİYAT',
           StokAdedi AS 'STOK ADEDİ',
           KategoriID AS 'KATEGORİ ID',
           YazarID AS 'YAZAR ID',
           YayineviID AS 'YAYINEVİ ID'
    FROM Kitaplar;
END;
GO

CREATE PROCEDURE sp_Kitap_Insert
    @KitapAdi NVARCHAR(200),
    @Fiyat DECIMAL(10, 2),
    @StokAdedi INT,
    @KategoriID INT,
    @YazarID INT,
    @YayineviID INT
AS
BEGIN
    INSERT INTO Kitaplar (KitapAdi, Fiyat, StokAdedi, KategoriID, YazarID, YayineviID)
    VALUES (@KitapAdi, @Fiyat, @StokAdedi, @KategoriID, @YazarID, @YayineviID);
END;
GO

CREATE PROCEDURE sp_Kitap_Update
    @KitapID INT,
    @KitapAdi NVARCHAR(200),
    @Fiyat DECIMAL(10, 2),
    @StokAdedi INT,
    @KategoriID INT,
    @YazarID INT,
    @YayineviID INT
AS
BEGIN
    UPDATE Kitaplar
    SET KitapAdi = @KitapAdi,
        Fiyat = @Fiyat,
        StokAdedi = @StokAdedi,
        KategoriID = @KategoriID,
        YazarID = @YazarID,
        YayineviID = @YayineviID
    WHERE KitapID = @KitapID;
END;
GO

CREATE PROCEDURE sp_Kitap_Delete
    @KitapID INT
AS
BEGIN
    DELETE FROM Kitaplar
    WHERE KitapID = @KitapID;
END;
GO

-- Musteriler
CREATE PROCEDURE sp_Musteri_Select
AS
BEGIN
    SELECT MusteriID AS 'ID',
           Ad AS 'AD',
           Soyad AS 'SOYAD'
    FROM Musteriler;
END;
GO

CREATE PROCEDURE sp_Musteri_Insert
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    INSERT INTO Musteriler (Ad, Soyad)
    VALUES (@Ad, @Soyad);
END;
GO

CREATE PROCEDURE sp_Musteri_Update
    @MusteriID INT,
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    UPDATE Musteriler
    SET Ad = @Ad,
        Soyad = @Soyad
    WHERE MusteriID = @MusteriID;
END;
GO

CREATE PROCEDURE sp_Musteri_Delete
    @MusteriID INT
AS
BEGIN
    DELETE FROM Musteriler
    WHERE MusteriID = @MusteriID;
END;
GO

-- Satislar
CREATE PROCEDURE sp_Satis_Select
AS
BEGIN
    SELECT SatisID AS 'ID',
           MusteriID AS 'MÜŞTERİ ID',
           KitapID AS 'KİTAP ID',
           Adet AS 'ADET',
           Tarih AS 'TARİH'
    FROM Satislar;
END;
GO

CREATE PROCEDURE sp_Satis_Insert
    @MusteriID INT,
    @KitapID INT,
    @Adet INT,
    @Tarih DATE
AS
BEGIN
    IF @Adet <= 0
    BEGIN
        RAISERROR('Satış adedi 0''dan büyük olmalıdır.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM Kitaplar WHERE KitapID = @KitapID AND StokAdedi < @Adet)
    BEGIN
        RAISERROR('Yetersiz stok. Satış eklenemedi.', 16, 1);
        RETURN;
    END;

    INSERT INTO Satislar (MusteriID, KitapID, Adet, Tarih)
    VALUES (@MusteriID, @KitapID, @Adet, @Tarih);
END;
GO

CREATE PROCEDURE sp_Satis_Update
    @SatisID INT,
    @MusteriID INT,
    @KitapID INT,
    @Adet INT,
    @Tarih DATE
AS
BEGIN
    IF @Adet <= 0
    BEGIN
        RAISERROR('Satış adedi 0''dan büyük olmalıdır.', 16, 1);
        RETURN;
    END;

    DECLARE @EskiKitapID INT, @EskiAdet INT;

    SELECT @EskiKitapID = KitapID,
           @EskiAdet = Adet
    FROM Satislar
    WHERE SatisID = @SatisID;

    IF @EskiKitapID IS NULL
    BEGIN
        RAISERROR('Satış kaydı bulunamadı.', 16, 1);
        RETURN;
    END;

    IF @KitapID = @EskiKitapID
    BEGIN
        IF EXISTS (SELECT 1 FROM Kitaplar WHERE KitapID = @KitapID AND (StokAdedi + @EskiAdet) < @Adet)
        BEGIN
            RAISERROR('Yetersiz stok. Satış güncellenemedi.', 16, 1);
            RETURN;
        END;
    END
    ELSE
    BEGIN
        IF EXISTS (SELECT 1 FROM Kitaplar WHERE KitapID = @KitapID AND StokAdedi < @Adet)
        BEGIN
            RAISERROR('Yetersiz stok. Satış güncellenemedi.', 16, 1);
            RETURN;
        END;
    END;

    UPDATE Satislar
    SET MusteriID = @MusteriID,
        KitapID = @KitapID,
        Adet = @Adet,
        Tarih = @Tarih
    WHERE SatisID = @SatisID;
END;
GO

CREATE PROCEDURE sp_Satis_Delete
    @SatisID INT
AS
BEGIN
    DELETE FROM Satislar
    WHERE SatisID = @SatisID;
END;
GO

-- Özel Sorgular
-- En pahalı kitabı getirir
CREATE PROCEDURE sp_EnPahaliKitabiGetir
AS
BEGIN
    SELECT TOP 1 KitapID AS 'ID',
           KitapAdi AS 'KİTAP ADI',
           Fiyat AS 'FİYAT'
    FROM Kitaplar
    ORDER BY Fiyat DESC, KitapID ASC;
END;
GO

-- En çok kitap alan müşteriyi getirir
CREATE PROCEDURE sp_EnCokKitapAlanMusteriyiGetir
AS
BEGIN
    SELECT TOP 1 m.MusteriID AS 'ID',
           m.Ad AS 'AD',
           m.Soyad AS 'SOYAD',
           SUM(s.Adet) AS 'TOPLAM ADET'
    FROM Musteriler m
    INNER JOIN Satislar s ON m.MusteriID = s.MusteriID
    GROUP BY m.MusteriID, m.Ad, m.Soyad
    ORDER BY SUM(s.Adet) DESC, m.MusteriID ASC;
END;
GO

-- En çok satan kitabı getirir
CREATE PROCEDURE sp_EnCokSatanKitabiGetir
AS
BEGIN
    SELECT TOP 1 k.KitapID AS 'ID',
           k.KitapAdi AS 'KİTAP ADI',
           SUM(s.Adet) AS 'TOPLAM ADET'
    FROM Kitaplar k
    INNER JOIN Satislar s ON k.KitapID = s.KitapID
    GROUP BY k.KitapID, k.KitapAdi
    ORDER BY SUM(s.Adet) DESC, k.KitapID ASC;
END;
GO
