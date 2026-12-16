USE KitapciDB;
GO

CREATE PROCEDURE sp_Kategori_Select
AS
BEGIN
    SELECT KategoriID AS 'ID',
           KategoriAdi AS 'KATEGORİ ADI'
    FROM Kategoriler;
END;
GO

CREATE PROCEDURE sp_Kategori_Insert
    @KategoriAdi NVARCHAR(100)
AS
BEGIN
    INSERT INTO Kategoriler (KategoriAdi)
    VALUES (@KategoriAdi);
END;
GO

CREATE PROCEDURE sp_Kategori_Update
    @KategoriID INT,
    @KategoriAdi NVARCHAR(100)
AS
BEGIN
    UPDATE Kategoriler
    SET KategoriAdi = @KategoriAdi
    WHERE KategoriID = @KategoriID;
END;
GO

CREATE PROCEDURE sp_Kategori_Delete
    @KategoriID INT
AS
BEGIN
    DELETE FROM Kategoriler
    WHERE KategoriID = @KategoriID;
END;
GO
