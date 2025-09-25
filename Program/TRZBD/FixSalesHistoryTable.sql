-- Скрипт для исправления таблицы SalesHistory
-- Проверяет и добавляет недостающие столбцы

USE MasterPol_PartnersDB;
GO

-- Проверяем, существует ли таблица SalesHistory
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'SalesHistory')
BEGIN
    PRINT 'Таблица SalesHistory существует. Проверяем структуру...';
    
    -- Проверяем, есть ли столбец SalePrice
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'SalesHistory' AND COLUMN_NAME = 'SalePrice')
    BEGIN
        PRINT 'Столбец SalePrice отсутствует. Добавляем...';
        ALTER TABLE SalesHistory ADD SalePrice DECIMAL(10,2) NOT NULL DEFAULT 0.0;
        PRINT 'Столбец SalePrice добавлен.';
    END
    ELSE
    BEGIN
        PRINT 'Столбец SalePrice уже существует.';
    END
    
    -- Проверяем, есть ли столбец Quantity
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'SalesHistory' AND COLUMN_NAME = 'Quantity')
    BEGIN
        PRINT 'Столбец Quantity отсутствует. Добавляем...';
        ALTER TABLE SalesHistory ADD Quantity INT NOT NULL DEFAULT 1;
        PRINT 'Столбец Quantity добавлен.';
    END
    ELSE
    BEGIN
        PRINT 'Столбец Quantity уже существует.';
    END
    
    -- Проверяем, есть ли столбец SaleDate
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'SalesHistory' AND COLUMN_NAME = 'SaleDate')
    BEGIN
        PRINT 'Столбец SaleDate отсутствует. Добавляем...';
        ALTER TABLE SalesHistory ADD SaleDate DATETIME2 NOT NULL DEFAULT GETDATE();
        PRINT 'Столбец SaleDate добавлен.';
    END
    ELSE
    BEGIN
        PRINT 'Столбец SaleDate уже существует.';
    END
    
    -- Проверяем, есть ли столбец PartnerID
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'SalesHistory' AND COLUMN_NAME = 'PartnerID')
    BEGIN
        PRINT 'Столбец PartnerID отсутствует. Добавляем...';
        ALTER TABLE SalesHistory ADD PartnerID INT NOT NULL;
        PRINT 'Столбец PartnerID добавлен.';
    END
    ELSE
    BEGIN
        PRINT 'Столбец PartnerID уже существует.';
    END
    
    -- Проверяем, есть ли столбец ProductID
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'SalesHistory' AND COLUMN_NAME = 'ProductID')
    BEGIN
        PRINT 'Столбец ProductID отсутствует. Добавляем...';
        ALTER TABLE SalesHistory ADD ProductID INT NOT NULL;
        PRINT 'Столбец ProductID добавлен.';
    END
    ELSE
    BEGIN
        PRINT 'Столбец ProductID уже существует.';
    END
    
    -- Показываем текущую структуру таблицы
    PRINT 'Текущая структура таблицы SalesHistory:';
    SELECT 
        COLUMN_NAME as 'Имя столбца',
        DATA_TYPE as 'Тип данных',
        IS_NULLABLE as 'Может быть NULL',
        COLUMN_DEFAULT as 'Значение по умолчанию'
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'SalesHistory'
    ORDER BY ORDINAL_POSITION;
    
END
ELSE
BEGIN
    PRINT 'Таблица SalesHistory не существует. Создаем...';
    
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
    
    PRINT 'Таблица SalesHistory создана.';
END

-- Добавляем тестовые данные, если таблица пустая
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'SalesHistory')
BEGIN
    IF NOT EXISTS (SELECT * FROM SalesHistory)
    BEGIN
        PRINT 'Добавляем тестовые данные в SalesHistory...';
        
        -- Проверяем, есть ли партнеры
        IF EXISTS (SELECT * FROM Partners)
        BEGIN
            -- Проверяем, есть ли продукты
            IF EXISTS (SELECT * FROM Products)
            BEGIN
                INSERT INTO SalesHistory (PartnerID, ProductID, SaleDate, Quantity, SalePrice)
                SELECT TOP 5
                    p.PartnerID,
                    pr.ProductID,
                    DATEADD(DAY, -RAND() * 365, GETDATE()) as SaleDate,
                    CAST(RAND() * 100 + 1 AS INT) as Quantity,
                    CAST(RAND() * 1000 + 100 AS DECIMAL(10,2)) as SalePrice
                FROM Partners p
                CROSS JOIN Products pr
                ORDER BY NEWID();
                
                PRINT 'Тестовые данные добавлены.';
            END
            ELSE
            BEGIN
                PRINT 'Нет продуктов для создания тестовых данных.';
            END
        END
        ELSE
        BEGIN
            PRINT 'Нет партнеров для создания тестовых данных.';
        END
    END
    ELSE
    BEGIN
        PRINT 'Таблица SalesHistory уже содержит данные.';
    END
END

PRINT 'Скрипт завершен.';
