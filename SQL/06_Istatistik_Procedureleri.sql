USE KitapciDB;
GO

-- Genel özet bilgilerini getirir (tek satır)
CREATE PROCEDURE sp_GenelOzet
AS
BEGIN
    SELECT (SELECT COUNT(*) FROM Kitaplar) AS 'KİTAP SAYISI',
           (SELECT ISNULL(SUM(StokAdedi), 0) FROM Kitaplar) AS 'TOPLAM STOK',
           (SELECT ISNULL(SUM(Adet), 0) FROM Satislar) AS 'SATIŞ ADEDİ',
           (SELECT ISNULL(SUM(s.Adet * k.Fiyat), 0)
            FROM Satislar s
            INNER JOIN Kitaplar k ON s.KitapID = k.KitapID) AS 'TOPLAM CİRO';
END;
GO

-- Kategori bazında satış adedi ve ciro getirir
CREATE PROCEDURE sp_KategoriSatisOzeti
AS
BEGIN
    SELECT ka.KategoriAdi AS 'KATEGORİ',
           SUM(s.Adet) AS 'SATIŞ ADEDİ',
           CAST(SUM(s.Adet * k.Fiyat) AS DECIMAL(10, 2)) AS 'CİRO (TL)'
    FROM Kategoriler ka
    INNER JOIN Kitaplar k ON ka.KategoriID = k.KategoriID
    INNER JOIN Satislar s ON k.KitapID = s.KitapID
    GROUP BY ka.KategoriID, ka.KategoriAdi
    ORDER BY SUM(s.Adet * k.Fiyat) DESC;
END;
GO

-- En çok satan 3 kitabı getirir
CREATE PROCEDURE sp_EnCokSatanKitaplar
AS
BEGIN
    SELECT TOP 3 k.KitapAdi AS 'KİTAP',
           SUM(s.Adet) AS 'SATIŞ ADEDİ'
    FROM Kitaplar k
    INNER JOIN Satislar s ON k.KitapID = s.KitapID
    GROUP BY k.KitapID, k.KitapAdi
    ORDER BY SUM(s.Adet) DESC, k.KitapID ASC;
END;
GO
