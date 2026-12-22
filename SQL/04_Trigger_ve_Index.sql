USE KitapciDB;
GO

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

CREATE INDEX IX_Kitaplar_KitapAdi ON Kitaplar (KitapAdi);
GO

CREATE INDEX IX_Musteriler_Ad ON Musteriler (Ad);
GO

CREATE INDEX IX_Satislar_MusteriID ON Satislar (MusteriID);
GO
