USE KitapciDB;
GO

-- En pahalı kitabı getirir
CREATE PROCEDURE sp_EnPahaliKitabiGetir
AS
BEGIN
    SELECT TOP 1 KitapID AS 'ID',
           KitapAdi AS 'KİTAP ADI',
           Fiyat AS 'FİYAT'
    FROM Kitaplar
    ORDER BY Fiyat DESC, KitapID ASC;
END;
GO

-- En çok kitap alan müşteriyi getirir
CREATE PROCEDURE sp_EnCokKitapAlanMusteriyiGetir
AS
BEGIN
    SELECT TOP 1 m.MusteriID AS 'ID',
           m.Ad AS 'AD',
           m.Soyad AS 'SOYAD',
           SUM(s.Adet) AS 'TOPLAM ADET'
    FROM Musteriler m
    INNER JOIN Satislar s ON m.MusteriID = s.MusteriID
    GROUP BY m.MusteriID, m.Ad, m.Soyad
    ORDER BY SUM(s.Adet) DESC, m.MusteriID ASC;
END;
GO
