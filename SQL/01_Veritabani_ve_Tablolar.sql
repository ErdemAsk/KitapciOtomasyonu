CREATE DATABASE KitapciDB;
GO

USE KitapciDB;
GO

-- Kategoriler tablosu
CREATE TABLE Kategoriler (
    KategoriID INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAdi NVARCHAR(100) NOT NULL
);
GO

-- Yazarlar tablosu
CREATE TABLE Yazarlar (
    YazarID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(100) NOT NULL,
    Soyad NVARCHAR(100) NOT NULL
);
GO

-- Yayinevleri tablosu
CREATE TABLE Yayinevleri (
    YayineviID INT IDENTITY(1,1) PRIMARY KEY,
    YayineviAdi NVARCHAR(200) NOT NULL
);
GO

-- Kitaplar tablosu
CREATE TABLE Kitaplar (
    KitapID INT IDENTITY(1,1) PRIMARY KEY,
    KitapAdi NVARCHAR(200) NOT NULL,
    Fiyat DECIMAL(10,2) NOT NULL,
    StokAdedi INT NOT NULL,
    KategoriID INT NOT NULL,
    YazarID INT NOT NULL,
    YayineviID INT NOT NULL,
    FOREIGN KEY (KategoriID) REFERENCES Kategoriler(KategoriID),
    FOREIGN KEY (YazarID) REFERENCES Yazarlar(YazarID),
    FOREIGN KEY (YayineviID) REFERENCES Yayinevleri(YayineviID)
);
GO

-- Musteriler tablosu
CREATE TABLE Musteriler (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(100) NOT NULL,
    Soyad NVARCHAR(100) NOT NULL
);
GO

-- Satislar tablosu
CREATE TABLE Satislar (
    SatisID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriID INT NOT NULL,
    KitapID INT NOT NULL,
    Adet INT NOT NULL,
    Tarih DATE NOT NULL,
    FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID),
    FOREIGN KEY (KitapID) REFERENCES Kitaplar(KitapID)
);
GO

-- IslemLoglari tablosu (tablolardaki degisikliklerin kaydi)
CREATE TABLE IslemLoglari (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    IslemTuru NVARCHAR(20) NOT NULL,
    TabloAdi NVARCHAR(50) NOT NULL,
    KayitID INT NULL,
    Aciklama NVARCHAR(300) NOT NULL,
    IslemTarihi DATETIME NOT NULL DEFAULT GETDATE()
);
GO
