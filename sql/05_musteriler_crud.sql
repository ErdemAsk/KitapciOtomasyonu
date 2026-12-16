USE KitapciDB;
GO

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
