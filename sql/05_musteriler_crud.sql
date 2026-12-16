USE KitapciDB;
GO

-- Müşteri ekle
CREATE OR ALTER PROCEDURE sp_MusteriEkle
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    INSERT INTO Musteriler (Ad, Soyad)
    VALUES (@Ad, @Soyad);
END
GO

-- Müşteri güncelle
CREATE OR ALTER PROCEDURE sp_MusteriGuncelle
    @MusteriID INT,
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    UPDATE Musteriler
    SET Ad = @Ad,
        Soyad = @Soyad
    WHERE MusteriID = @MusteriID;
END
GO

-- Müşteri sil
CREATE OR ALTER PROCEDURE sp_MusteriSil
    @MusteriID INT
AS
BEGIN
    DELETE FROM Musteriler
    WHERE MusteriID = @MusteriID;
END
GO

-- Müşterileri listele
CREATE OR ALTER PROCEDURE sp_MusterileriListele
AS
BEGIN
    SELECT MusteriID, Ad, Soyad
    FROM Musteriler
    ORDER BY MusteriID;
END
GO
