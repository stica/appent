-- =============================================
-- Accounting Module Database Schema
-- =============================================

-- Create schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'accounting')
BEGIN
    EXEC('CREATE SCHEMA accounting')
END
GO

-- =============================================
-- User Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[accounting].[User]') AND type in (N'U'))
BEGIN
    CREATE TABLE [accounting].[User]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Username] NVARCHAR(100) NOT NULL UNIQUE,
        [Email] NVARCHAR(255) NOT NULL UNIQUE,
        [PasswordHash] NVARCHAR(500) NOT NULL,
        [CompanyName] NVARCHAR(255) NOT NULL,
        [JibPib] NVARCHAR(50) NOT NULL,
        [Role] INT NOT NULL DEFAULT 2, -- 1=Admin, 2=User, 3=Accountant
        [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2(7) NULL
    )

    CREATE INDEX IX_User_Username ON [accounting].[User]([Username])
    CREATE INDEX IX_User_Email ON [accounting].[User]([Email])
    CREATE INDEX IX_User_JibPib ON [accounting].[User]([JibPib])
END
GO

-- =============================================
-- Supplier Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[accounting].[Supplier]') AND type in (N'U'))
BEGIN
    CREATE TABLE [accounting].[Supplier]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [JibPib] NVARCHAR(50) NOT NULL UNIQUE,
        [Name] NVARCHAR(255) NOT NULL,
        [Address] NVARCHAR(500) NULL,
        [City] NVARCHAR(100) NULL,
        [Country] NVARCHAR(100) NULL,
        [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2(7) NULL
    )

    CREATE INDEX IX_Supplier_JibPib ON [accounting].[Supplier]([JibPib])
    CREATE INDEX IX_Supplier_Name ON [accounting].[Supplier]([Name])
END
GO

-- =============================================
-- Konto (Chart of Accounts) Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[accounting].[Konto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [accounting].[Konto]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Code] NVARCHAR(20) NOT NULL UNIQUE,
        [Name] NVARCHAR(255) NOT NULL,
        [Category] NVARCHAR(100) NULL,
        [IsFrequentlyUsed] BIT NOT NULL DEFAULT 0,
        [UsageCount] INT NOT NULL DEFAULT 0,
        [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2(7) NULL
    )

    CREATE INDEX IX_Konto_Code ON [accounting].[Konto]([Code])
    CREATE INDEX IX_Konto_Category ON [accounting].[Konto]([Category])
    CREATE INDEX IX_Konto_UsageCount ON [accounting].[Konto]([UsageCount] DESC)
END
GO

-- =============================================
-- Invoice Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[accounting].[Invoice]') AND type in (N'U'))
BEGIN
    CREATE TABLE [accounting].[Invoice]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] INT NOT NULL,
        [UploadId] NVARCHAR(100) NULL,

        -- Supplier Information
        [SupplierId] INT NULL,
        [SupplierJibPib] NVARCHAR(50) NOT NULL,
        [SupplierName] NVARCHAR(255) NOT NULL,
        [SupplierAddress] NVARCHAR(500) NULL,
        [SupplierCity] NVARCHAR(100) NULL,
        [SupplierCountry] NVARCHAR(100) NULL,

        -- Customer Information
        [CustomerJibPib] NVARCHAR(50) NOT NULL,
        [CustomerName] NVARCHAR(255) NOT NULL,
        [CustomerAddress] NVARCHAR(500) NULL,
        [CustomerCity] NVARCHAR(100) NULL,
        [CustomerCountry] NVARCHAR(100) NULL,

        -- Dates
        [IssueDate] DATETIME2(7) NOT NULL,
        [BookingDate] DATETIME2(7) NOT NULL,
        [DueDate] DATETIME2(7) NULL,

        -- Totals
        [Subtotal] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [VatTotal] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Total] DECIMAL(18,2) NOT NULL DEFAULT 0,

        [Status] INT NOT NULL DEFAULT 1, -- 1=Draft, 2=Pending, 3=Approved, 4=Rejected, 5=Booked
        [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2(7) NULL,

        CONSTRAINT FK_Invoice_User FOREIGN KEY ([UserId]) REFERENCES [accounting].[User]([Id]),
        CONSTRAINT FK_Invoice_Supplier FOREIGN KEY ([SupplierId]) REFERENCES [accounting].[Supplier]([Id])
    )

    CREATE INDEX IX_Invoice_UserId ON [accounting].[Invoice]([UserId])
    CREATE INDEX IX_Invoice_Status ON [accounting].[Invoice]([Status])
    CREATE INDEX IX_Invoice_IssueDate ON [accounting].[Invoice]([IssueDate] DESC)
    CREATE INDEX IX_Invoice_SupplierJibPib ON [accounting].[Invoice]([SupplierJibPib])
END
GO

-- =============================================
-- LineItem Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[accounting].[LineItem]') AND type in (N'U'))
BEGIN
    CREATE TABLE [accounting].[LineItem]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [InvoiceId] INT NOT NULL,
        [KontoId] INT NULL,
        [KontoCode] NVARCHAR(20) NOT NULL,
        [KontoName] NVARCHAR(255) NOT NULL,
        [Description] NVARCHAR(500) NULL,
        [Amount] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Vat] DECIMAL(5,2) NOT NULL DEFAULT 0, -- Percentage
        [VatAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Total] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2(7) NULL,

        CONSTRAINT FK_LineItem_Invoice FOREIGN KEY ([InvoiceId]) REFERENCES [accounting].[Invoice]([Id]) ON DELETE CASCADE,
        CONSTRAINT FK_LineItem_Konto FOREIGN KEY ([KontoId]) REFERENCES [accounting].[Konto]([Id])
    )

    CREATE INDEX IX_LineItem_InvoiceId ON [accounting].[LineItem]([InvoiceId])
    CREATE INDEX IX_LineItem_KontoId ON [accounting].[LineItem]([KontoId])
END
GO

-- =============================================
-- KufEntry Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[accounting].[KufEntry]') AND type in (N'U'))
BEGIN
    CREATE TABLE [accounting].[KufEntry]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [InvoiceId] INT NOT NULL,
        [UserId] INT NOT NULL,
        [EntryDate] DATETIME2(7) NOT NULL,
        [Status] INT NOT NULL DEFAULT 1, -- 1=Pending, 2=Submitted, 3=Approved, 4=Rejected
        [Notes] NVARCHAR(MAX) NULL,
        [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2(7) NULL,

        CONSTRAINT FK_KufEntry_Invoice FOREIGN KEY ([InvoiceId]) REFERENCES [accounting].[Invoice]([Id]),
        CONSTRAINT FK_KufEntry_User FOREIGN KEY ([UserId]) REFERENCES [accounting].[User]([Id])
    )

    CREATE INDEX IX_KufEntry_InvoiceId ON [accounting].[KufEntry]([InvoiceId])
    CREATE INDEX IX_KufEntry_Status ON [accounting].[KufEntry]([Status])
    CREATE INDEX IX_KufEntry_EntryDate ON [accounting].[KufEntry]([EntryDate] DESC)
END
GO

PRINT 'Accounting schema created successfully!'
GO
