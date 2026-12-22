IF DB_ID('SonoraDB') IS NULL CREATE DATABASE SonoraDB;
GO
USE SonoraDB;
GO

CREATE TABLE Admins (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64) NOT NULL
);

CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(80) NOT NULL,
    Email NVARCHAR(120) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Artists (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(90) NOT NULL,
    Genre NVARCHAR(60) NOT NULL,
    Bio NVARCHAR(1200) NOT NULL,
    Featured BIT NOT NULL DEFAULT 0,
    ImagePath NVARCHAR(200) NULL
);

CREATE TABLE Albums (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(120) NOT NULL,
    ArtistId INT NOT NULL FOREIGN KEY REFERENCES Artists(Id),
    ReleaseDate DATE NOT NULL,
    Publisher NVARCHAR(100) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT N'Hazırlanıyor',
    ImagePath NVARCHAR(200) NULL
);

CREATE TABLE Songs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(120) NOT NULL,
    AlbumId INT NOT NULL FOREIGN KEY REFERENCES Albums(Id),
    DurationSeconds INT NOT NULL,
    IsHit BIT NOT NULL DEFAULT 0
);

CREATE TABLE Events (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(120) NOT NULL,
    ArtistId INT NOT NULL FOREIGN KEY REFERENCES Artists(Id),
    StartsAt DATETIME NOT NULL,
    Venue NVARCHAR(160) NOT NULL,
    Organizer NVARCHAR(100) NOT NULL,
    Capacity INT NOT NULL,
    TicketPrice DECIMAL(10,2) NOT NULL,
    ImagePath NVARCHAR(200) NULL
);

CREATE TABLE TicketOrders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL FOREIGN KEY REFERENCES Customers(Id),
    EventId INT NOT NULL FOREIGN KEY REFERENCES Events(Id),
    Quantity INT NOT NULL,
    Note NVARCHAR(200) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Beklemede',
    OrderDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

INSERT INTO Admins (Username, PasswordHash) VALUES ('admin', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', '123'), 2));

INSERT INTO Customers (FullName, Email, PasswordHash) VALUES (N'Elif Kaya', 'uye@sonora.com', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', '123'), 2));

INSERT INTO Artists (Name, Genre, Bio, Featured, ImagePath) VALUES
(N'Ada Sarp', N'Alternatif rock', N'İstanbul''daki küçük sahnelerde geliştirdiği gitar ağırlıklı şarkılarını kendi sözleriyle birleştiriyor.', 1, '~/Content/images/artist1.jpg'),
(N'Atlas Koral', N'Elektronik', N'Analog synthesizer sesleri ve şehirden topladığı alan kayıtlarıyla elektronik müzik üretiyor.', 1, '~/Content/images/artist2.jpg'),
(N'Lara Deniz', N'Indie caz', N'Kayıtlarında caz armonileri, yumuşak vokaller ve akustik düzenlemeler bir araya geliyor.', 1, '~/Content/images/artist3.jpg'),
(N'Bora Arel', N'Indie rock', N'İzmir''de yazdığı şarkılarda katmanlı gitarları ve yalın melodileri öne çıkarıyor.', 1, '~/Content/images/artist4.jpg');

INSERT INTO Albums (Title, ArtistId, ReleaseDate, Publisher, Status, ImagePath) VALUES
(N'Kızıl Ufuk', 1, '2026-11-28', N'Sonora Records', N'Yayınlandı', '~/Content/images/album1.jpg'),
(N'Yansıma', 2, '2026-11-09', N'Sonora Records', N'Yayınlandı', '~/Content/images/album2.jpg'),
(N'Ay Suyu', 3, '2026-10-21', N'Sonora Records', N'Yayınlandı', '~/Content/images/album3.jpg'),
(N'Beton Bahçe', 4, '2027-02-14', N'Sonora Records', N'Hazırlanıyor', '~/Content/images/album4.jpg');

INSERT INTO Songs (Title, AlbumId, DurationSeconds, IsHit) VALUES
(N'Kızıl Ufuk', 1, 194, 1),
(N'Gün Dönümü', 1, 201, 0),
(N'Gece Frekansı', 2, 207, 1),
(N'Eşik', 2, 214, 0),
(N'Gelgit', 3, 220, 1),
(N'Kıyıda', 3, 227, 0),
(N'Boş Sokaklar', 4, 233, 1),
(N'Sarmaşık', 4, 240, 0);

INSERT INTO Events (Title, ArtistId, StartsAt, Venue, Organizer, Capacity, TicketPrice, ImagePath) VALUES
(N'Kızıl Ufuk Canlı', 1, '2026-12-12 21:00', N'Kuyu Sahne, İstanbul', N'Sonora Live', 300, 350, '~/Content/images/event1.jpg'),
(N'Gece Seansı', 2, '2027-01-09 21:00', N'Avlu, Ankara', N'Sonora Live', 450, 400, '~/Content/images/event2.jpg'),
(N'Ay Suyu Akustik', 3, '2027-01-23 20:30', N'Kadıköy Sahne, İstanbul', N'Sonora Live', 200, 300, '~/Content/images/event1.jpg'),
(N'Beton Bahçe Lansman', 4, '2027-02-20 21:00', N'Hangar, İzmir', N'Sonora Live', 350, 450, '~/Content/images/event2.jpg');

INSERT INTO TicketOrders (CustomerId, EventId, Quantity, Note, Status, OrderDate) VALUES
(1, 2, 2, NULL, N'Onaylandı', '2026-12-01'),
(1, 3, 1, N'Ön sıra olursa sevinirim', 'Beklemede', '2026-12-15');
GO
