IF DB_ID('ProductManagerDB') IS NULL
BEGIN
    CREATE DATABASE ProductManagerDB;
END
GO

USE ProductManagerDB;
GO

IF OBJECT_ID('dbo.Products', 'U') IS NOT NULL
    DROP TABLE dbo.Products;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL
    DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    Email        NVARCHAR(100) NULL,
    Role         NVARCHAR(20)  NOT NULL DEFAULT 'User' CHECK (Role IN ('Admin', 'User')),
    PasswordHash NVARCHAR(200) NOT NULL,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.Products
(
    ProductId   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100)  NOT NULL,
    Category    NVARCHAR(60)   NOT NULL,
    Price       DECIMAL(10, 2) NOT NULL CHECK (Price > 0),
    Quantity    INT            NOT NULL CHECK (Quantity >= 0),
    DateAdded   DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

INSERT INTO dbo.Users (FullName, Username, Email, Role, PasswordHash)
VALUES
    ('Demo Admin', 'admin', 'admin@example.com', 'Admin', 'YWl1Yl9kZW1vX3NhbHRfMQ==:e9q+lsg7hql3KQ0fYT97aYdEbQAFZ1H7brNlQd8E0Ec='),
    ('Sadia Rahman', 'sadia', 'sadia@example.com', 'User', 'YWl1Yl9kZW1vX3NhbHRfMg==:iwUK7ZQvSF3B9xX64fg8hlcQnDgz6GSO7pj0kZCX+Dg=');
GO

INSERT INTO dbo.Products (ProductName, Category, Price, Quantity)
VALUES
    ('Mechanical Keyboard K2', 'Electronics', 4500.00, 18),
    ('Wireless Optical Mouse', 'Electronics', 850.00, 42),
    ('A4 Copy Paper (500 Sheets)', 'Stationery', 520.00, 60),
    ('Blue Gel Pen Pack (12 pcs)', 'Stationery', 180.00, 95),
    ('USB-C Hub 6-in-1', 'Accessories', 1650.00, 25),
    ('Laptop Stand Aluminum', 'Accessories', 1250.00, 30),
    ('Stainless Steel Water Bottle', 'Lifestyle', 650.00, 40),
    ('LED Desk Lamp', 'Home Office', 1450.00, 15);
GO

SELECT UserId, FullName, Username, Email, Role, CreatedAt FROM dbo.Users;
SELECT * FROM dbo.Products;
GO