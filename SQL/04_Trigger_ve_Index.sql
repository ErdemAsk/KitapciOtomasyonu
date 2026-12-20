USE KitapciDB;
GO

-- Satış eklenince kitabın stoğunu düşürür
CREATE TRIGGER trg_SatisEkle_StokDusur
ON Satislar
AFTER INSERT
AS
BEGIN
    UPDATE k
    SET k.StokAdedi = k.StokAdedi - s.ToplamAdet
    FROM Kitaplar k
    INNER JOIN (
        SELECT KitapID, SUM(Adet) AS ToplamAdet
        FROM inserted
        GROUP BY KitapID
    ) s ON k.KitapID = s.KitapID;
END;
GO

-- Satış silinince kitabın stoğunu geri ekler
CREATE TRIGGER trg_SatisSil_StokGeriEkle
ON Satislar
AFTER DELETE
AS
BEGIN
    UPDATE k
    SET k.StokAdedi = k.StokAdedi + s.ToplamAdet
    FROM Kitaplar k
    INNER JOIN (
        SELECT KitapID, SUM(Adet) AS ToplamAdet
        FROM deleted
        GROUP BY KitapID
    ) s ON k.KitapID = s.KitapID;
END;
GO

-- Satış güncellenince eski adedi geri ekleyip yeni adedi düşer
CREATE TRIGGER trg_SatisGuncelle_StokDuzelt
ON Satislar
AFTER UPDATE
AS
BEGIN
    UPDATE k
    SET k.StokAdedi = k.StokAdedi + s.ToplamAdet
    FROM Kitaplar k
    INNER JOIN (
        SELECT KitapID, SUM(Adet) AS ToplamAdet
        FROM deleted
        GROUP BY KitapID
    ) s ON k.KitapID = s.KitapID;

    UPDATE k
    SET k.StokAdedi = k.StokAdedi - s.ToplamAdet
    FROM Kitaplar k
    INNER JOIN (
        SELECT KitapID, SUM(Adet) AS ToplamAdet
        FROM inserted
        GROUP BY KitapID
    ) s ON k.KitapID = s.KitapID;
END;
GO

-- Arama ve sorgular için index'ler
CREATE INDEX IX_Kitaplar_KitapAdi ON Kitaplar (KitapAdi);
GO

CREATE INDEX IX_Musteriler_Ad ON Musteriler (Ad);
GO

CREATE INDEX IX_Satislar_MusteriID ON Satislar (MusteriID);
GO
