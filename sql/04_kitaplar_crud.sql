USE KitapciDB;
GO

-- Kitap ekle
CREATE OR ALTER PROCEDURE sp_KitapEkle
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
END
GO

-- Kitap güncelle
CREATE OR ALTER PROCEDURE sp_KitapGuncelle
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
END
GO

-- Kitap sil
CREATE OR ALTER PROCEDURE sp_KitapSil
    @KitapID INT
AS
BEGIN
    DELETE FROM Kitaplar
    WHERE KitapID = @KitapID;
END
GO

-- Kitapları listele
CREATE OR ALTER PROCEDURE sp_KitaplariListele
AS
BEGIN
    SELECT KitapID, KitapAdi, Fiyat, StokAdedi, KategoriID, YazarID, YayineviID
    FROM Kitaplar
    ORDER BY KitapID;
END
GO
