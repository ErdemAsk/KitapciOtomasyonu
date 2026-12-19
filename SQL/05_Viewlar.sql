USE KitapciDB;
GO

-- Kitaplari kategori, yazar ve yayinevi bilgileriyle birlikte gosteren view
CREATE VIEW vw_KitapDetay
AS
SELECT k.KitapID,
       k.KitapAdi,
       ka.KategoriAdi,
       y.Ad + ' ' + y.Soyad AS Yazar,
       ye.YayineviAdi,
       k.Fiyat,
       k.StokAdedi
FROM Kitaplar k
INNER JOIN Kategoriler ka ON k.KategoriID = ka.KategoriID
INNER JOIN Yazarlar y ON k.YazarID = y.YazarID
INNER JOIN Yayinevleri ye ON k.YayineviID = ye.YayineviID;
GO

-- Satislari musteri, kitap ve tutar bilgileriyle birlikte gosteren view
CREATE VIEW vw_SatisDetay
AS
SELECT s.SatisID,
       m.Ad + ' ' + m.Soyad AS Musteri,
       k.KitapAdi,
       s.Adet,
       s.Tarih,
       CAST(s.Adet * k.Fiyat AS DECIMAL(10, 2)) AS Tutar
FROM Satislar s
INNER JOIN Musteriler m ON s.MusteriID = m.MusteriID
INNER JOIN Kitaplar k ON s.KitapID = k.KitapID;
GO

-- View'lardan detay listelerini getiren stored procedure'ler
CREATE PROCEDURE sp_KitapDetayListele
AS
BEGIN
    SELECT KitapID AS 'ID',
           KitapAdi AS 'KİTAP ADI',
           KategoriAdi AS 'KATEGORİ',
           Yazar AS 'YAZAR',
           YayineviAdi AS 'YAYINEVİ',
           Fiyat AS 'FİYAT',
           StokAdedi AS 'STOK'
    FROM vw_KitapDetay
    ORDER BY KitapID;
END;
GO

CREATE PROCEDURE sp_SatisDetayListele
AS
BEGIN
    SELECT SatisID AS 'ID',
           Musteri AS 'MÜŞTERİ',
           KitapAdi AS 'KİTAP',
           Adet AS 'ADET',
           Tarih AS 'TARİH',
           Tutar AS 'TUTAR'
    FROM vw_SatisDetay
    ORDER BY SatisID;
END;
GO
