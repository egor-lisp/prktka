-- Скрипт для проверки и создания необходимых таблиц
-- Выполните этот скрипт в SQL Server Management Studio

USE MasterPol_PartnersDB;
GO

-- Проверяем существование таблицы PartnerTypes
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PartnerTypes]') AND type in (N'U'))
BEGIN
    CREATE TABLE PartnerTypes (
        PartnerTypeID INT IDENTITY(1,1) PRIMARY KEY,
        TypeName NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(500),
        CreatedDate DATETIME2 DEFAULT GETDATE()
    );
    PRINT 'Таблица PartnerTypes создана';
END
ELSE
BEGIN
    PRINT 'Таблица PartnerTypes уже существует';
END

-- Проверяем существование таблицы Partners
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Partners]') AND type in (N'U'))
BEGIN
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
    PRINT 'Таблица Partners создана';
END
ELSE
BEGIN
    PRINT 'Таблица Partners уже существует';
    
    -- Проверяем наличие столбца PartnerType
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Partners]') AND name = 'PartnerType')
    BEGIN
        ALTER TABLE Partners ADD PartnerType NVARCHAR(100);
        PRINT 'Добавлен столбец PartnerType в таблицу Partners';
    END
    ELSE
    BEGIN
        PRINT 'Столбец PartnerType уже существует в таблице Partners';
    END
END

-- Проверяем существование таблицы SalesHistory
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SalesHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE SalesHistory (
        SaleID INT IDENTITY(1,1) PRIMARY KEY,
        PartnerID INT NOT NULL,
        ProductID INT NOT NULL,
        SaleDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        Quantity INT NOT NULL CHECK (Quantity > 0),
        SalePrice DECIMAL(10,2) NOT NULL CHECK (SalePrice > 0),
        TotalAmount AS (Quantity * SalePrice) PERSISTED,
        
        FOREIGN KEY (PartnerID) REFERENCES Partners(PartnerID) ON DELETE CASCADE
    );
    PRINT 'Таблица SalesHistory создана';
END
ELSE
BEGIN
    PRINT 'Таблица SalesHistory уже существует';
END

-- Проверяем существование таблицы Products
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE Products (
        ProductID INT IDENTITY(1,1) PRIMARY KEY,
        ProductName NVARCHAR(200) NOT NULL,
        ProductType NVARCHAR(100),
        Description NVARCHAR(1000),
        MinPriceForPartner DECIMAL(10,2),
        PackageLength DECIMAL(8,2),
        PackageWidth DECIMAL(8,2),
        PackageHeight DECIMAL(8,2),
        WeightWithoutPackage DECIMAL(8,2),
        WeightWithPackage DECIMAL(8,2),
        CertificatePath NVARCHAR(500),
        StandardNumber NVARCHAR(50),
        ManufacturingTime INT,
        CostPrice DECIMAL(10,2),
        WorkshopNumber INT,
        WorkersRequired INT,
        CreatedDate DATETIME2 DEFAULT GETDATE()
    );
    PRINT 'Таблица Products создана';
END
ELSE
BEGIN
    PRINT 'Таблица Products уже существует';
END

-- Добавляем тестовые данные если таблицы пустые
IF NOT EXISTS (SELECT * FROM PartnerTypes)
BEGIN
    INSERT INTO PartnerTypes (TypeName, Description) VALUES
    ('Розничный магазин', 'Магазины, продающие товары конечным потребителям'),
    ('Оптовый поставщик', 'Компании, занимающиеся оптовой торговлей'),
    ('Интернет-магазин', 'Онлайн-платформы для продажи товаров'),
    ('Дистрибьютор', 'Компании, распространяющие товары по регионам'),
    ('Сервисная компания', 'Компании, предоставляющие услуги по установке и обслуживанию');
    PRINT 'Добавлены тестовые типы партнеров';
END

-- Проверяем структуру таблицы Partners
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Partners'
ORDER BY ORDINAL_POSITION;

PRINT 'Проверка завершена!';
