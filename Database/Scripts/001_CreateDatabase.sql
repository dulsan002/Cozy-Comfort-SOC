-- Cozy Comfort - Database Creation Script
-- SOC-Based Supply Chain Management System

-- Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CozyComfortDB')
BEGIN
    CREATE DATABASE CozyComfortDB;
END
GO

USE CozyComfortDB;
GO

-- MANUFACTURER DOMAIN TABLES

-- Materials used in blanket production
CREATE TABLE Materials (
    MaterialId      INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(100)   NOT NULL,
    Description     NVARCHAR(500)   NULL,
    UnitCost        DECIMAL(10,2)   NOT NULL,
    QuantityInStock INT             NOT NULL DEFAULT 0,
    Unit            NVARCHAR(20)    NOT NULL DEFAULT 'meters',
    ReorderLevel    INT             NOT NULL DEFAULT 100,
    CreatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

-- Blanket models/products produced by the manufacturer
CREATE TABLE BlanketModels (
    ModelId             INT IDENTITY(1,1) PRIMARY KEY,
    ModelCode           NVARCHAR(50)    NOT NULL UNIQUE,
    Name                NVARCHAR(150)   NOT NULL,
    Description         NVARCHAR(1000)  NULL,
    Size                NVARCHAR(50)    NOT NULL, -- e.g., 'Single', 'Double', 'Queen', 'King'
    Weight              DECIMAL(5,2)    NULL,     -- in kg
    Color               NVARCHAR(50)    NOT NULL,
    ManufacturingCost   DECIMAL(10,2)   NOT NULL,
    WholesalePrice      DECIMAL(10,2)   NOT NULL,
    RetailPrice         DECIMAL(10,2)   NOT NULL,
    ProductionLeadDays  INT             NOT NULL DEFAULT 7,
    IsActive            BIT             NOT NULL DEFAULT 1,
    ImageUrl            NVARCHAR(500)   NULL,
    CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

-- Many-to-many: which materials are used for each blanket model
CREATE TABLE BlanketMaterials (
    BlanketMaterialId   INT IDENTITY(1,1) PRIMARY KEY,
    ModelId             INT NOT NULL REFERENCES BlanketModels(ModelId),
    MaterialId          INT NOT NULL REFERENCES Materials(MaterialId),
    QuantityRequired    DECIMAL(8,2) NOT NULL
);

-- Manufacturer's production capacity
CREATE TABLE ProductionCapacity (
    CapacityId          INT IDENTITY(1,1) PRIMARY KEY,
    ModelId             INT NOT NULL REFERENCES BlanketModels(ModelId),
    DailyCapacity       INT NOT NULL,
    CurrentUtilization  INT NOT NULL DEFAULT 0, -- units currently in production
    EffectiveFrom       DATE NOT NULL,
    EffectiveTo         DATE NULL,
    CreatedAt           DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Manufacturer stock levels
CREATE TABLE ManufacturerStock (
    StockId     INT IDENTITY(1,1) PRIMARY KEY,
    ModelId     INT NOT NULL REFERENCES BlanketModels(ModelId),
    Quantity    INT NOT NULL DEFAULT 0,
    UpdatedAt   DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_ManufacturerStock_Model UNIQUE (ModelId)
);

-- DISTRIBUTOR DOMAIN TABLES

CREATE TABLE Distributors (
    DistributorId   INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(200)   NOT NULL,
    ContactPerson   NVARCHAR(150)   NOT NULL,
    Email           NVARCHAR(200)   NOT NULL UNIQUE,
    Phone           NVARCHAR(30)    NOT NULL,
    Address         NVARCHAR(500)   NOT NULL,
    Region          NVARCHAR(100)   NOT NULL,
    IsActive        BIT             NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

-- Distributor stock (inventory they hold)
CREATE TABLE DistributorStock (
    StockId         INT IDENTITY(1,1) PRIMARY KEY,
    DistributorId   INT NOT NULL REFERENCES Distributors(DistributorId),
    ModelId         INT NOT NULL REFERENCES BlanketModels(ModelId),
    Quantity        INT NOT NULL DEFAULT 0,
    ReorderLevel    INT NOT NULL DEFAULT 10,
    UpdatedAt       DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_DistributorStock UNIQUE (DistributorId, ModelId)
);

-- SELLER DOMAIN TABLES

CREATE TABLE Sellers (
    SellerId        INT IDENTITY(1,1) PRIMARY KEY,
    DistributorId   INT NOT NULL REFERENCES Distributors(DistributorId),
    Name            NVARCHAR(200)   NOT NULL,
    ContactPerson   NVARCHAR(150)   NOT NULL,
    Email           NVARCHAR(200)   NOT NULL UNIQUE,
    Phone           NVARCHAR(30)    NOT NULL,
    Address         NVARCHAR(500)   NOT NULL,
    StoreType       NVARCHAR(20)    NOT NULL, -- 'Online' or 'Physical'
    IsActive        BIT             NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

-- Seller stock
CREATE TABLE SellerStock (
    StockId     INT IDENTITY(1,1) PRIMARY KEY,
    SellerId    INT NOT NULL REFERENCES Sellers(SellerId),
    ModelId     INT NOT NULL REFERENCES BlanketModels(ModelId),
    Quantity    INT NOT NULL DEFAULT 0,
    ReorderLevel INT NOT NULL DEFAULT 10,
    UpdatedAt   DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_SellerStock UNIQUE (SellerId, ModelId)
);

-- ORDER DOMAIN TABLES

-- Customer orders placed with sellers
CREATE TABLE CustomerOrders (
    OrderId         INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber     NVARCHAR(50)    NOT NULL UNIQUE,
    SellerId        INT             NOT NULL REFERENCES Sellers(SellerId),
    CustomerName    NVARCHAR(200)   NOT NULL,
    CustomerEmail   NVARCHAR(200)   NULL,
    CustomerPhone   NVARCHAR(30)    NULL,
    ShippingAddress NVARCHAR(500)   NOT NULL,
    OrderDate       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    Status          NVARCHAR(30)    NOT NULL DEFAULT 'Pending',
        -- Pending, Confirmed, Processing, Shipped, Delivered, Cancelled
    TotalAmount     DECIMAL(12,2)   NOT NULL DEFAULT 0,
    Notes           NVARCHAR(1000)  NULL,
    CreatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

CREATE TABLE CustomerOrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT             NOT NULL REFERENCES CustomerOrders(OrderId),
    ModelId     INT             NOT NULL REFERENCES BlanketModels(ModelId),
    Quantity    INT             NOT NULL,
    UnitPrice   DECIMAL(10,2)   NOT NULL,
    SubTotal    DECIMAL(12,2)   NOT NULL
);

-- Orders from sellers to distributors
CREATE TABLE DistributorOrders (
    OrderId         INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber     NVARCHAR(50)    NOT NULL UNIQUE,
    SellerId        INT             NOT NULL REFERENCES Sellers(SellerId),
    DistributorId   INT             NOT NULL REFERENCES Distributors(DistributorId),
    CustomerOrderId INT             NULL REFERENCES CustomerOrders(OrderId),
    OrderDate       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    Status          NVARCHAR(30)    NOT NULL DEFAULT 'Pending',
    TotalAmount     DECIMAL(12,2)   NOT NULL DEFAULT 0,
    Notes           NVARCHAR(1000)  NULL,
    CreatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

CREATE TABLE DistributorOrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT             NOT NULL REFERENCES DistributorOrders(OrderId),
    ModelId     INT             NOT NULL REFERENCES BlanketModels(ModelId),
    Quantity    INT             NOT NULL,
    UnitPrice   DECIMAL(10,2)   NOT NULL,
    SubTotal    DECIMAL(12,2)   NOT NULL
);

-- Orders from distributors to manufacturer
CREATE TABLE ManufacturerOrders (
    OrderId             INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber         NVARCHAR(50)    NOT NULL UNIQUE,
    DistributorId       INT             NOT NULL REFERENCES Distributors(DistributorId),
    DistributorOrderId  INT             NULL REFERENCES DistributorOrders(OrderId),
    OrderDate           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    ExpectedDelivery    DATETIME2       NULL,
    Status              NVARCHAR(30)    NOT NULL DEFAULT 'Pending',
    TotalAmount         DECIMAL(12,2)   NOT NULL DEFAULT 0,
    Notes               NVARCHAR(1000)  NULL,
    CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

CREATE TABLE ManufacturerOrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT             NOT NULL REFERENCES ManufacturerOrders(OrderId),
    ModelId     INT             NOT NULL REFERENCES BlanketModels(ModelId),
    Quantity    INT             NOT NULL,
    UnitPrice   DECIMAL(10,2)   NOT NULL,
    SubTotal    DECIMAL(12,2)   NOT NULL
);

-- AUDIT / LOGGING TABLE

CREATE TABLE AuditLog (
    LogId       INT IDENTITY(1,1) PRIMARY KEY,
    EntityType  NVARCHAR(100)   NOT NULL,
    EntityId    INT             NOT NULL,
    Action      NVARCHAR(50)    NOT NULL,
    Details     NVARCHAR(MAX)   NULL,
    PerformedBy NVARCHAR(200)   NULL,
    PerformedAt DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

-- SEED DATA

-- Materials
INSERT INTO Materials (Name, Description, UnitCost, QuantityInStock, Unit) VALUES
('Premium Cotton', 'High-quality Egyptian cotton fabric', 12.50, 5000, 'meters'),
('Merino Wool', 'Fine Australian merino wool', 25.00, 3000, 'meters'),
('Fleece Polyester', 'Soft fleece polyester material', 8.75, 8000, 'meters'),
('Bamboo Fiber', 'Eco-friendly bamboo fiber blend', 15.00, 4000, 'meters'),
('Silk Blend', 'Luxurious silk-cotton blend', 35.00, 2000, 'meters'),
('Microfiber', 'Ultra-soft microfiber material', 10.00, 6000, 'meters');

-- Blanket Models
INSERT INTO BlanketModels (ModelCode, Name, Description, Size, Weight, Color, ManufacturingCost, WholesalePrice, RetailPrice, ProductionLeadDays, ImageUrl) VALUES
('CC-COT-S01', 'Cotton Classic Single', 'Classic single-size cotton blanket for everyday comfort', 'Single', 1.20, 'Ivory', 18.00, 35.00, 55.00, 5, '/images/cotton-classic-single.jpg'),
('CC-COT-D01', 'Cotton Classic Double', 'Classic double-size cotton blanket', 'Double', 1.80, 'Ivory', 25.00, 48.00, 75.00, 5, '/images/cotton-classic-double.jpg'),
('CC-WOL-Q01', 'Merino Warmth Queen', 'Premium merino wool queen blanket', 'Queen', 2.50, 'Charcoal', 55.00, 95.00, 149.00, 7, '/images/merino-warmth-queen.jpg'),
('CC-WOL-K01', 'Merino Warmth King', 'Premium merino wool king-size blanket', 'King', 3.00, 'Charcoal', 70.00, 120.00, 189.00, 7, '/images/merino-warmth-king.jpg'),
('CC-FLE-S01', 'Fleece Cozy Single', 'Soft fleece single blanket', 'Single', 0.90, 'Sky Blue', 12.00, 25.00, 39.00, 3, '/images/fleece-cozy-single.jpg'),
('CC-FLE-D01', 'Fleece Cozy Double', 'Soft fleece double blanket', 'Double', 1.40, 'Sky Blue', 16.00, 32.00, 49.00, 3, '/images/fleece-cozy-double.jpg'),
('CC-BAM-Q01', 'Bamboo Breeze Queen', 'Eco-friendly bamboo queen blanket', 'Queen', 1.80, 'Natural Green', 35.00, 65.00, 99.00, 6, '/images/bamboo-breeze-queen.jpg'),
('CC-SLK-K01', 'Silk Luxury King', 'Luxurious silk-blend king blanket', 'King', 2.20, 'Rose Gold', 90.00, 160.00, 249.00, 10, '/images/silk-luxury-king.jpg'),
('CC-MIC-S01', 'Microfiber Soft Single', 'Ultra-soft microfiber single blanket', 'Single', 0.80, 'Lavender', 10.00, 22.00, 35.00, 3, '/images/microfiber-soft-single.jpg'),
('CC-MIC-Q01', 'Microfiber Soft Queen', 'Ultra-soft microfiber queen blanket', 'Queen', 1.60, 'Lavender', 18.00, 38.00, 59.00, 4, '/images/microfiber-soft-queen.jpg');

-- Blanket Materials (linking models to materials)
INSERT INTO BlanketMaterials (ModelId, MaterialId, QuantityRequired) VALUES
(1, 1, 3.5), (2, 1, 5.0), (3, 2, 6.0), (4, 2, 7.5),
(5, 3, 3.0), (6, 3, 4.5), (7, 4, 5.5), (8, 5, 7.0),
(9, 6, 2.5), (10, 6, 5.0);

-- Production Capacity
INSERT INTO ProductionCapacity (ModelId, DailyCapacity, CurrentUtilization, EffectiveFrom) VALUES
(1, 100, 30, '2025-01-01'), (2, 80, 25, '2025-01-01'),
(3, 60, 20, '2025-01-01'), (4, 50, 15, '2025-01-01'),
(5, 120, 40, '2025-01-01'), (6, 100, 35, '2025-01-01'),
(7, 70, 22, '2025-01-01'), (8, 30, 10, '2025-01-01'),
(9, 150, 50, '2025-01-01'), (10, 90, 30, '2025-01-01');

-- Manufacturer Stock
INSERT INTO ManufacturerStock (ModelId, Quantity) VALUES
(1, 250), (2, 180), (3, 120), (4, 90), (5, 300),
(6, 220), (7, 150), (8, 60), (9, 350), (10, 200);

-- Distributors
INSERT INTO Distributors (Name, ContactPerson, Email, Phone, Address, Region) VALUES
('Southern Comfort Distribution', 'James Wilson', 'james@southerncomfort.lk', '+94-11-2345678', '45 Galle Road, Colombo 03', 'Western'),
('Northern Star Supplies', 'Priya Kumar', 'priya@northernstar.lk', '+94-21-2234567', '12 Hospital Road, Jaffna', 'Northern'),
('Eastern Breeze Logistics', 'Amal Fernando', 'amal@easternbreeze.lk', '+94-65-2223456', '78 Trinco Road, Batticaloa', 'Eastern');

-- Distributor Stock
INSERT INTO DistributorStock (DistributorId, ModelId, Quantity, ReorderLevel) VALUES
(1, 1, 50, 15), (1, 2, 40, 10), (1, 3, 30, 8), (1, 5, 60, 20), (1, 9, 70, 25),
(2, 1, 35, 10), (2, 4, 20, 5), (2, 6, 45, 15), (2, 7, 25, 8), (2, 10, 40, 12),
(3, 2, 30, 10), (3, 3, 25, 8), (3, 5, 50, 15), (3, 8, 15, 5), (3, 9, 55, 18);

-- Sellers
INSERT INTO Sellers (DistributorId, Name, ContactPerson, Email, Phone, Address, StoreType) VALUES
(1, 'Comfort Zone Online', 'Sarah Lee', 'sarah@comfortzone.lk', '+94-77-1234567', '23 Union Place, Colombo 02', 'Online'),
(1, 'Bedding Paradise', 'Nimal Perera', 'nimal@beddingparadise.lk', '+94-77-2345678', '56 Duplication Road, Colombo 04', 'Physical'),
(2, 'Sleep Haven', 'Kamala Devi', 'kamala@sleephaven.lk', '+94-77-3456789', '34 Main Street, Jaffna', 'Physical'),
(2, 'DreamWeave Online', 'Raj Patel', 'raj@dreamweave.lk', '+94-77-4567890', '89 KKS Road, Jaffna', 'Online'),
(3, 'Snuggle Store', 'Fathima Riyas', 'fathima@snugglestore.lk', '+94-77-5678901', '12 Bar Road, Batticaloa', 'Physical');

-- Seller Stock
INSERT INTO SellerStock (SellerId, ModelId, Quantity) VALUES
(1, 1, 15), (1, 2, 10), (1, 5, 20), (1, 9, 25),
(2, 1, 12), (2, 3, 8), (2, 5, 15),
(3, 4, 10), (3, 6, 12), (3, 7, 8),
(4, 1, 18), (4, 10, 15),
(5, 2, 10), (5, 5, 12), (5, 8, 5);

PRINT 'Database created and seeded successfully!';
GO
