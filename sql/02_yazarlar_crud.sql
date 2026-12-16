USE KitapciDB;
GO

-- Yazar ekle
CREATE OR ALTER PROCEDURE sp_YazarEkle
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    INSERT INTO Yazarlar (Ad, Soyad)
    VALUES (@Ad, @Soyad);
END
GO

-- Yazar güncelle
CREATE OR ALTER PROCEDURE sp_YazarGuncelle
    @YazarID INT,
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100)
AS
BEGIN
    UPDATE Yazarlar
    SET Ad = @Ad,
        Soyad = @Soyad
    WHERE YazarID = @YazarID;
END
GO

-- Yazar sil
CREATE OR ALTER PROCEDURE sp_YazarSil
    @YazarID INT
AS
BEGIN
    DELETE FROM Yazarlar
    WHERE YazarID = @YazarID;
END
GO

-- Yazarları listele
CREATE OR ALTER PROCEDURE sp_YazarlariListele
AS
BEGIN
    SELECT YazarID, Ad, Soyad
    FROM Yazarlar
    ORDER BY YazarID;
END
GO
