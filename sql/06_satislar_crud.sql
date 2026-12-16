USE KitapciDB;
GO

-- Satış ekle
CREATE OR ALTER PROCEDURE sp_SatisEkle
    @MusteriID INT,
    @KitapID INT,
    @Adet INT,
    @Tarih DATE
AS
BEGIN
    INSERT INTO Satislar (MusteriID, KitapID, Adet, Tarih)
    VALUES (@MusteriID, @KitapID, @Adet, @Tarih);
END
GO

-- Satış güncelle
CREATE OR ALTER PROCEDURE sp_SatisGuncelle
    @SatisID INT,
    @MusteriID INT,
    @KitapID INT,
    @Adet INT,
    @Tarih DATE
AS
BEGIN
    UPDATE Satislar
    SET MusteriID = @MusteriID,
        KitapID = @KitapID,
        Adet = @Adet,
        Tarih = @Tarih
    WHERE SatisID = @SatisID;
END
GO

-- Satış sil
CREATE OR ALTER PROCEDURE sp_SatisSil
    @SatisID INT
AS
BEGIN
    DELETE FROM Satislar
    WHERE SatisID = @SatisID;
END
GO

-- Satışları listele
CREATE OR ALTER PROCEDURE sp_SatislariListele
AS
BEGIN
    SELECT SatisID, MusteriID, KitapID, Adet, Tarih
    FROM Satislar
    ORDER BY SatisID;
END
GO
