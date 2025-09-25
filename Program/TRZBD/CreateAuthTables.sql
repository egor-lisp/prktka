-- Скрипт для создания таблиц авторизации и ролей
-- Выполните этот скрипт в SQL Server Management Studio

USE MasterPol_PartnersDB;
GO

-- Создание таблицы ролей
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Roles]') AND type in (N'U'))
BEGIN
    CREATE TABLE Roles (
        RoleID INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(50) NOT NULL UNIQUE,
        Description NVARCHAR(200),
        CreatedDate DATETIME2 DEFAULT GETDATE()
    );
    PRINT 'Таблица Roles создана';
END
ELSE
BEGIN
    PRINT 'Таблица Roles уже существует';
END

-- Создание таблицы пользователей
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE Users (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        RoleID INT NOT NULL,
        PartnerID INT NULL, -- Для партнеров - ссылка на их запись в Partners
        Email NVARCHAR(100),
        Phone NVARCHAR(20),
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 DEFAULT GETDATE(),
        LastLogin DATETIME2 NULL,
        
        FOREIGN KEY (RoleID) REFERENCES Roles(RoleID),
        FOREIGN KEY (PartnerID) REFERENCES Partners(PartnerID)
    );
    PRINT 'Таблица Users создана';
END
ELSE
BEGIN
    PRINT 'Таблица Users уже существует';
END

-- Добавляем роли если их нет
IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'Admin')
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES 
    ('Admin', 'Администратор - полный доступ к системе');
END

IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'Manager')
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES 
    ('Manager', 'Менеджер - управление партнерами и продажами');
END

IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'Supplier')
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES 
    ('Supplier', 'Поставщик - просмотр заказов и поставок');
END

IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'Partner')
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES 
    ('Partner', 'Партнер - просмотр своих данных и заказов');
END

-- Добавляем тестовых пользователей
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, Password, FullName, RoleID, Email, IsActive) 
    VALUES ('admin', 'admin123', 'Администратор системы', 1, 'admin@masterpol.ru', 1);
END

IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'manager')
BEGIN
    INSERT INTO Users (Username, Password, FullName, RoleID, Email, IsActive) 
    VALUES ('manager', 'manager123', 'Иванов Иван Иванович', 2, 'manager@masterpol.ru', 1);
END

IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'supplier')
BEGIN
    INSERT INTO Users (Username, Password, FullName, RoleID, Email, IsActive) 
    VALUES ('supplier', 'supplier123', 'Петров Петр Петрович', 3, 'supplier@masterpol.ru', 1);
END

IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'partner')
BEGIN
    -- Сначала создаем партнера если его нет
    IF NOT EXISTS (SELECT * FROM Partners WHERE PartnerName = 'Тестовый партнер')
    BEGIN
        INSERT INTO Partners (PartnerName, PartnerTypeID, Rating, LegalAddress, DirectorName, Phone, Email)
        VALUES ('Тестовый партнер', 1, 85, 'г. Москва, ул. Тестовая, д. 1', 'Сидоров Сидор Сидорович', '+7 (495) 123-45-67', 'test@partner.ru');
    END
    
    -- Получаем ID созданного партнера
    DECLARE @PartnerID INT = (SELECT TOP 1 PartnerID FROM Partners WHERE PartnerName = 'Тестовый партнер');
    
    -- Создаем пользователя-партнера
    INSERT INTO Users (Username, Password, FullName, RoleID, PartnerID, Email, IsActive) 
    VALUES ('partner', 'partner123', 'Сидоров Сидор Сидорович', 4, @PartnerID, 'partner@test.ru', 1);
END

-- Показываем созданных пользователей
PRINT 'Созданные пользователи:';
SELECT 
    u.Username,
    u.FullName,
    r.RoleName,
    u.Email,
    u.IsActive,
    CASE WHEN u.PartnerID IS NOT NULL THEN p.PartnerName ELSE 'Нет' END as PartnerName
FROM Users u
INNER JOIN Roles r ON u.RoleID = r.RoleID
LEFT JOIN Partners p ON u.PartnerID = p.PartnerID
ORDER BY u.RoleID;

PRINT 'Создание таблиц авторизации завершено!';
PRINT '';
PRINT 'Тестовые учетные записи:';
PRINT 'Администратор: admin / admin123';
PRINT 'Менеджер: manager / manager123';
PRINT 'Поставщик: supplier / supplier123';
PRINT 'Партнер: partner / partner123';
