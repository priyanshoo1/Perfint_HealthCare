-- ============================================================================
-- SQL Server 2022 Database & Schema Creation Script
-- Application: Product and Component Management Application
-- ============================================================================

IF DB_ID(N'MedicalDeviceProductDB') IS NULL
BEGIN
    CREATE DATABASE MedicalDeviceProductDB;
END
GO

USE MedicalDeviceProductDB;
GO

-- Drop tables in dependency order if re-initializing
IF OBJECT_ID(N'dbo.Components', N'U') IS NOT NULL
    DROP TABLE dbo.Components;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL
    DROP TABLE dbo.Products;
GO

-- ============================================================================
-- Table: dbo.Products
-- ============================================================================
CREATE TABLE dbo.Products
(
    ProductId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    ProductCode NVARCHAR(50)      NOT NULL,
    ProductName NVARCHAR(150)     NOT NULL,
    Category    NVARCHAR(100)     NULL,
    Description NVARCHAR(500)     NULL,
    IsActive    BIT               NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
    CreatedAt   DATETIME2(3)      NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSUTCDATETIME()),
    UpdatedAt   DATETIME2(3)      NOT NULL CONSTRAINT DF_Products_UpdatedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT UQ_Products_ProductCode UNIQUE (ProductCode)
);
GO

CREATE INDEX IX_Products_ProductName ON dbo.Products (ProductName);
CREATE INDEX IX_Products_IsActive    ON dbo.Products (IsActive);
GO

-- ============================================================================
-- Table: dbo.Components
-- ============================================================================
CREATE TABLE dbo.Components
(
    ComponentId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Components PRIMARY KEY,
    ProductId     INT               NOT NULL,
    ComponentCode NVARCHAR(50)      NOT NULL,
    ComponentName NVARCHAR(150)     NOT NULL,
    Specification NVARCHAR(300)     NULL,
    Quantity      INT               NOT NULL CONSTRAINT CK_Components_Quantity CHECK (Quantity > 0),
    UnitCost      DECIMAL(18, 2)    NOT NULL CONSTRAINT CK_Components_UnitCost CHECK (UnitCost >= 0),
    UpdatedAt     DATETIME2(3)      NOT NULL CONSTRAINT DF_Components_UpdatedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT FK_Components_Products FOREIGN KEY (ProductId)
        REFERENCES dbo.Products (ProductId)
        ON DELETE CASCADE
);
GO

CREATE INDEX IX_Components_ProductId ON dbo.Components (ProductId);
GO
