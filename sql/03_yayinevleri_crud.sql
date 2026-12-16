USE KitapciDB;
GO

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
