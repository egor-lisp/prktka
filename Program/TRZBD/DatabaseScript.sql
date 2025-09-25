-- Скрипт создания базы данных для системы управления партнерами
-- Компания "Мастер пол" - Производство напольных покрытий

USE master;
GO

-- Создание базы данных
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MasterPol_PartnersDB')
BEGIN
    CREATE DATABASE MasterPol_PartnersDB;
END
GO

USE MasterPol_PartnersDB;
GO

-- Создание таблицы типов партнеров
CREATE TABLE PartnerTypes (
    PartnerTypeID INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    CreatedDate DATETIME2 DEFAULT GETDATE()
);

-- Создание таблицы партнеров
CREATE TABLE Partners (
    PartnerID INT IDENTITY(1,1) PRIMARY KEY,
    PartnerName NVARCHAR(200) NOT NULL,
    PartnerType NVARCHAR(100) NOT NULL,
    Rating INT NOT NULL DEFAULT 0 CHECK (Rating >= 0),
    Address NVARCHAR(500),
    DirectorName NVARCHAR(200),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    LogoPath NVARCHAR(500),
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    UpdatedDate DATETIME2 DEFAULT GETDATE(),
    
    FOREIGN KEY (PartnerType) REFERENCES PartnerTypes(TypeName)
);

-- Создание таблицы типов продукции
CREATE TABLE ProductTypes (
    ProductTypeID INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL UNIQUE,
    Coefficient DECIMAL(5,2) NOT NULL DEFAULT 1.0,
    Description NVARCHAR(500),
    CreatedDate DATETIME2 DEFAULT GETDATE()
);

-- Создание таблицы продукции
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    ProductType NVARCHAR(100) NOT NULL,
    Description NVARCHAR(1000),
    MinPriceForPartner DECIMAL(10,2),
    PackageLength DECIMAL(8,2),
    PackageWidth DECIMAL(8,2),
    PackageHeight DECIMAL(8,2),
    WeightWithoutPackage DECIMAL(8,2),
    WeightWithPackage DECIMAL(8,2),
    CertificatePath NVARCHAR(500),
    StandardNumber NVARCHAR(50),
    ManufacturingTime INT, -- в часах
    CostPrice DECIMAL(10,2),
    WorkshopNumber INT,
    WorkersRequired INT,
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    
    FOREIGN KEY (ProductType) REFERENCES ProductTypes(TypeName)
);

-- Создание таблицы типов материалов
CREATE TABLE MaterialTypes (
    MaterialTypeID INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL UNIQUE,
    WastePercent DECIMAL(5,2) NOT NULL DEFAULT 0.0,
    Description NVARCHAR(500),
    CreatedDate DATETIME2 DEFAULT GETDATE()
);

-- Создание таблицы истории продаж
CREATE TABLE SalesHistory (
    SaleID INT IDENTITY(1,1) PRIMARY KEY,
    PartnerID INT NOT NULL,
    ProductID INT NOT NULL,
    SaleDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    SalePrice DECIMAL(10,2) NOT NULL CHECK (SalePrice > 0),
    TotalAmount AS (Quantity * SalePrice) PERSISTED,
    
    FOREIGN KEY (PartnerID) REFERENCES Partners(PartnerID) ON DELETE CASCADE,
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

-- Создание индексов для оптимизации запросов
CREATE INDEX IX_Partners_Type ON Partners(PartnerType);
CREATE INDEX IX_Partners_Rating ON Partners(Rating);
CREATE INDEX IX_SalesHistory_PartnerID ON SalesHistory(PartnerID);
CREATE INDEX IX_SalesHistory_SaleDate ON SalesHistory(SaleDate);
CREATE INDEX IX_SalesHistory_ProductID ON SalesHistory(ProductID);

-- Вставка базовых данных

-- Типы партнеров
INSERT INTO PartnerTypes (TypeName, Description) VALUES
('Розничный магазин', 'Магазины, продающие товары конечным потребителям'),
('Оптовый поставщик', 'Компании, занимающиеся оптовой торговлей'),
('Интернет-магазин', 'Онлайн-платформы для продажи товаров'),
('Дистрибьютор', 'Компании, распространяющие товары по регионам'),
('Сервисная компания', 'Компании, предоставляющие услуги по установке и обслуживанию');

-- Типы продукции
INSERT INTO ProductTypes (TypeName, Coefficient, Description) VALUES
('Ламинат', 1.2, 'Ламинированные напольные покрытия'),
('Паркет', 1.5, 'Деревянные напольные покрытия'),
('Линолеум', 1.0, 'Полимерные напольные покрытия'),
('Керамическая плитка', 1.8, 'Керамические напольные покрытия'),
('Ковролин', 1.3, 'Текстильные напольные покрытия');

-- Типы материалов
INSERT INTO MaterialTypes (TypeName, WastePercent, Description) VALUES
('Древесина', 5.0, 'Деревянные материалы для производства'),
('Пластик', 3.0, 'Полимерные материалы'),
('Керамика', 8.0, 'Керамические материалы'),
('Металл', 2.0, 'Металлические компоненты'),
('Текстиль', 4.0, 'Текстильные материалы');

-- Примеры продукции
INSERT INTO Products (ProductName, ProductType, Description, MinPriceForPartner, PackageLength, PackageWidth, PackageHeight, WeightWithoutPackage, WeightWithPackage, ManufacturingTime, CostPrice, WorkshopNumber, WorkersRequired) VALUES
('Ламинат Premium Oak', 'Ламинат', 'Высококачественный ламинат под дуб', 850.00, 1380, 193, 8, 15.2, 16.8, 4, 650.00, 1, 3),
('Паркет из дуба', 'Паркет', 'Массивная доска из дуба', 2500.00, 1200, 120, 20, 8.5, 10.2, 8, 1800.00, 2, 5),
('Линолеум коммерческий', 'Линолеум', 'Износостойкий линолеум для коммерческих помещений', 450.00, 2000, 2000, 2.5, 12.0, 13.5, 2, 320.00, 3, 2),
('Керамическая плитка 30x30', 'Керамическая плитка', 'Керамическая плитка для пола', 680.00, 300, 300, 8, 2.1, 2.8, 6, 480.00, 4, 4),
('Ковролин офисный', 'Ковролин', 'Ковролин для офисных помещений', 320.00, 4000, 2000, 6, 8.5, 9.2, 3, 240.00, 5, 3);

-- Примеры партнеров
INSERT INTO Partners (PartnerName, PartnerType, Rating, Address, DirectorName, Phone, Email) VALUES
('ООО "Напольные решения"', 'Розничный магазин', 85, 'г. Москва, ул. Тверская, д. 15', 'Иванов Иван Иванович', '+7 (495) 123-45-67', 'info@floor-solutions.ru'),
('ИП Петров А.А.', 'Оптовый поставщик', 92, 'г. Санкт-Петербург, пр. Невский, д. 28', 'Петров Алексей Александрович', '+7 (812) 234-56-78', 'petrov@wholesale.ru'),
('Интернет-магазин "Полы Онлайн"', 'Интернет-магазин', 78, 'г. Екатеринбург, ул. Ленина, д. 42', 'Сидорова Анна Петровна', '+7 (343) 345-67-89', 'sales@floors-online.ru'),
('ООО "Регион-Дистрибьютор"', 'Дистрибьютор', 95, 'г. Новосибирск, ул. Красный проспект, д. 55', 'Козлов Дмитрий Сергеевич', '+7 (383) 456-78-90', 'kozlov@region-dist.ru'),
('Сервисная компания "Установка+"', 'Сервисная компания', 88, 'г. Казань, ул. Баумана, д. 12', 'Мухаметова Гульнара Рашидовна', '+7 (843) 567-89-01', 'gulnara@install-plus.ru');

-- Примеры продаж
INSERT INTO SalesHistory (PartnerID, ProductID, SaleDate, Quantity, SalePrice) VALUES
(1, 1, '2024-01-15', 50, 950.00),
(1, 2, '2024-01-20', 25, 2800.00),
(2, 1, '2024-01-18', 200, 900.00),
(2, 3, '2024-01-22', 100, 480.00),
(3, 4, '2024-01-25', 75, 720.00),
(4, 1, '2024-02-01', 300, 880.00),
(4, 2, '2024-02-05', 150, 2700.00),
(4, 5, '2024-02-08', 80, 350.00),
(5, 3, '2024-02-10', 60, 520.00),
(1, 5, '2024-02-12', 40, 380.00);

-- Создание представления для анализа продаж партнеров
CREATE VIEW PartnerSalesAnalysis AS
SELECT 
    p.PartnerID,
    p.PartnerName,
    p.PartnerType,
    p.Rating,
    COUNT(sh.SaleID) as TotalSales,
    ISNULL(SUM(sh.TotalAmount), 0) as TotalSalesAmount,
    ISNULL(AVG(sh.TotalAmount), 0) as AverageSaleAmount,
    ISNULL(MAX(sh.SaleDate), NULL) as LastSaleDate,
    CASE 
        WHEN ISNULL(SUM(sh.TotalAmount), 0) >= 300000 THEN 15
        WHEN ISNULL(SUM(sh.TotalAmount), 0) >= 50000 THEN 10
        WHEN ISNULL(SUM(sh.TotalAmount), 0) >= 10000 THEN 5
        ELSE 0
    END as DiscountPercent
FROM Partners p
LEFT JOIN SalesHistory sh ON p.PartnerID = sh.PartnerID
GROUP BY p.PartnerID, p.PartnerName, p.PartnerType, p.Rating;

-- Создание хранимой процедуры для расчета скидки
CREATE PROCEDURE CalculatePartnerDiscount
    @PartnerID INT,
    @DiscountPercent DECIMAL(5,2) OUTPUT,
    @DiscountAmount DECIMAL(12,2) OUTPUT,
    @TotalSales DECIMAL(12,2) OUTPUT
AS
BEGIN
    SELECT @TotalSales = ISNULL(SUM(TotalAmount), 0)
    FROM SalesHistory
    WHERE PartnerID = @PartnerID;
    
    SELECT @DiscountPercent = 
        CASE 
            WHEN @TotalSales >= 300000 THEN 15
            WHEN @TotalSales >= 50000 THEN 10
            WHEN @TotalSales >= 10000 THEN 5
            ELSE 0
        END;
    
    SET @DiscountAmount = @TotalSales * @DiscountPercent / 100;
END;
GO

PRINT 'База данных MasterPol_PartnersDB успешно создана!';
PRINT 'Созданы таблицы: PartnerTypes, Partners, ProductTypes, Products, MaterialTypes, SalesHistory';
PRINT 'Добавлены индексы и ограничения для оптимизации производительности';
PRINT 'Вставлены тестовые данные для демонстрации функционала';
PRINT 'Создано представление PartnerSalesAnalysis для анализа продаж';
PRINT 'Создана хранимая процедура CalculatePartnerDiscount для расчета скидок';
