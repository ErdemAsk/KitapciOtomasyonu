USE KitapciDB;
GO

-- Kategori ekle
CREATE OR ALTER PROCEDURE sp_KategoriEkle
    @KategoriAdi NVARCHAR(100)
AS
BEGIN
    INSERT INTO Kategoriler (KategoriAdi)
    VALUES (@KategoriAdi);
END
GO

-- Kategori güncelle
CREATE OR ALTER PROCEDURE sp_KategoriGuncelle
    @KategoriID INT,
    @KategoriAdi NVARCHAR(100)
AS
BEGIN
    UPDATE Kategoriler
    SET KategoriAdi = @KategoriAdi
    WHERE KategoriID = @KategoriID;
END
GO

-- Kategori sil
CREATE OR ALTER PROCEDURE sp_KategoriSil
    @KategoriID INT
AS
BEGIN
    DELETE FROM Kategoriler
    WHERE KategoriID = @KategoriID;
END
GO

-- Kategorileri listele
CREATE OR ALTER PROCEDURE sp_KategorileriListele
AS
BEGIN
    SELECT KategoriID, KategoriAdi
    FROM Kategoriler
    ORDER BY KategoriID;
END
GO
