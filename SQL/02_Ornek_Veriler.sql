USE KitapciDB;
GO

INSERT INTO Kategoriler (KategoriAdi) VALUES
(N'Roman'),
(N'Tarih'),
(N'Bilim Kurgu'),
(N'Öykü'),
(N'Polisiye'),
(N'Bilim');

INSERT INTO Yazarlar (Ad, Soyad) VALUES
(N'Sabahattin', N'Ali'),
(N'Orhan', N'Pamuk'),
(N'George', N'Orwell'),
(N'Yuval Noah', N'Harari'),
(N'Franz', N'Kafka'),
(N'Fyodor', N'Dostoyevski');

INSERT INTO Yayinevleri (YayineviAdi) VALUES
(N'Yapı Kredi Yayınları'),
(N'Can Yayınları'),
(N'Kolektif Kitap'),
(N'İletişim Yayınları');

INSERT INTO Kitaplar (KitapAdi, Fiyat, StokAdedi, KategoriID, YazarID, YayineviID) VALUES
(N'Kürk Mantolu Madonna', 85.00, 20, 1, 1, 1),
(N'Kar', 140.00, 15, 1, 2, 1),
(N'1984', 120.00, 12, 3, 3, 2),
(N'Hayvan Çiftliği', 75.00, 18, 3, 3, 2),
(N'Sapiens', 150.00, 8, 2, 4, 3),
(N'Değirmen', 60.00, 14, 4, 1, 1);

INSERT INTO Musteriler (Ad, Soyad) VALUES
(N'Ahmet', N'Yılmaz'),
(N'Ayşe', N'Demir'),
(N'Mehmet', N'Kaya'),
(N'Zeynep', N'Çelik'),
(N'Elif', N'Şahin'),
(N'Burak', N'Yıldız');

INSERT INTO Satislar (MusteriID, KitapID, Adet, Tarih) VALUES
(1, 1, 2, '2026-11-05'),
(1, 2, 1, '2026-11-12'),
(2, 3, 2, '2026-11-18'),
(3, 5, 1, '2026-11-25'),
(4, 4, 3, '2026-12-01'),
(1, 3, 1, '2026-12-05'),
(2, 6, 1, '2026-12-08');
GO
