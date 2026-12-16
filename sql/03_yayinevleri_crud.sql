USE KitapciDB;
GO

-- Yayınevi ekle
CREATE OR ALTER PROCEDURE sp_YayineviEkle
    @YayineviAdi NVARCHAR(200)
AS
BEGIN
    INSERT INTO Yayinevleri (YayineviAdi)
    VALUES (@YayineviAdi);
END
GO

-- Yayınevi güncelle
CREATE OR ALTER PROCEDURE sp_YayineviGuncelle
    @YayineviID INT,
    @YayineviAdi NVARCHAR(200)
AS
BEGIN
    UPDATE Yayinevleri
    SET YayineviAdi = @YayineviAdi
    WHERE YayineviID = @YayineviID;
END
GO

-- Yayınevi sil
CREATE OR ALTER PROCEDURE sp_YayineviSil
    @YayineviID INT
AS
BEGIN
    DELETE FROM Yayinevleri
    WHERE YayineviID = @YayineviID;
END
GO

-- Yayınevlerini listele
CREATE OR ALTER PROCEDURE sp_YayinevleriniListele
AS
BEGIN
    SELECT YayineviID, YayineviAdi
    FROM Yayinevleri
    ORDER BY YayineviID;
END
GO
