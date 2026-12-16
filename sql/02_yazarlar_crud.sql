USE KitapciDB;
GO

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
