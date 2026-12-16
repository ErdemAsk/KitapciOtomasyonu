USE KitapciDB;
GO

CREATE PROCEDURE sp_Kitap_Select
AS
BEGIN
    SELECT KitapID AS 'ID',
           KitapAdi AS 'KİTAP ADI',
           Fiyat AS 'FİYAT',
           StokAdedi AS 'STOK ADEDİ',
           KategoriID AS 'KATEGORİ ID',
           YazarID AS 'YAZAR ID',
           YayineviID AS 'YAYINEVİ ID'
    FROM Kitaplar;
END;
GO

CREATE PROCEDURE sp_Kitap_Insert
    @KitapAdi NVARCHAR(200),
    @Fiyat DECIMAL(10, 2),
    @StokAdedi INT,
    @KategoriID INT,
    @YazarID INT,
    @YayineviID INT
AS
BEGIN
    INSERT INTO Kitaplar (KitapAdi, Fiyat, StokAdedi, KategoriID, YazarID, YayineviID)
    VALUES (@KitapAdi, @Fiyat, @StokAdedi, @KategoriID, @YazarID, @YayineviID);
END;
GO

CREATE PROCEDURE sp_Kitap_Update
    @KitapID INT,
    @KitapAdi NVARCHAR(200),
    @Fiyat DECIMAL(10, 2),
    @StokAdedi INT,
    @KategoriID INT,
    @YazarID INT,
    @YayineviID INT
AS
BEGIN
    UPDATE Kitaplar
    SET KitapAdi = @KitapAdi,
        Fiyat = @Fiyat,
        StokAdedi = @StokAdedi,
        KategoriID = @KategoriID,
        YazarID = @YazarID,
        YayineviID = @YayineviID
    WHERE KitapID = @KitapID;
END;
GO

CREATE PROCEDURE sp_Kitap_Delete
    @KitapID INT
AS
BEGIN
    DELETE FROM Kitaplar
    WHERE KitapID = @KitapID;
END;
GO
