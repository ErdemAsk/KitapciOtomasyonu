USE KitapciDB;
GO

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
