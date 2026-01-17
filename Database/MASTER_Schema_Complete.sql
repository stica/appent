-- =============================================
-- MASTER DATABASE SCHEMA - Complete Project
-- =============================================
-- Generated: 2025-01-17
-- Contains all schemas and tables for:
--   - Events Module
--   - Security Module
--   - Accounting Module
-- =============================================

USE [ACC]
GO

-- =============================================
-- SCHEMAS
-- =============================================

-- Events Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Events')
BEGIN
    EXEC('CREATE SCHEMA Events')
END
GO

-- Security Management Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'SecurityManagement')
BEGIN
    EXEC('CREATE SCHEMA SecurityManagement')
END
GO

-- Accounting Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'accounting')
BEGIN
    EXEC('CREATE SCHEMA accounting')
END
GO

PRINT 'Schemas created successfully!'
GO

-- =============================================
-- EVENTS MODULE TABLES
-- =============================================

-- Activity Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Events].[Activity]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Events].[Activity]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(255) NOT NULL,
        [Description] NVARCHAR(MAX) NULL
    )

    CREATE INDEX IX_Activity_Name ON [Events].[Activity]([Name])
END
GO

-- Event Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Events].[Event]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Events].[Event]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(255) NOT NULL,
        [OwnerId] INT NOT NULL,
        [ActivityId] INT NOT NULL,
        [Address] NVARCHAR(500) NULL,
        [Time] DATETIME2(7) NULL,
        [CityId] INT NULL,
        [CountryId] INT NULL,
        [IsOpenToEveryone] BIT NOT NULL DEFAULT 1,
        [MinimumPersons] INT NULL,
        [MaximumPersons] INT NULL,
        [Description] NVARCHAR(MAX) NULL,
        [ImagePath] NVARCHAR(500) NULL,
        [RepetitionType] INT NULL,
        [AmIAttending] BIT NOT NULL DEFAULT 0,

        CONSTRAINT FK_Event_Activity FOREIGN KEY ([ActivityId]) REFERENCES [Events].[Activity]([Id])
    )

    CREATE INDEX IX_Event_OwnerId ON [Events].[Event]([OwnerId])
    CREATE INDEX IX_Event_ActivityId ON [Events].[Event]([ActivityId])
    CREATE INDEX IX_Event_Time ON [Events].[Event]([Time] DESC)
    CREATE INDEX IX_Event_CityId ON [Events].[Event]([CityId])
END
GO

-- EventAttendee Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Events].[EventAttendee]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Events].[EventAttendee]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [EventId] INT NOT NULL,
        [UserId] INT NOT NULL,

        CONSTRAINT FK_EventAttendee_Event FOREIGN KEY ([EventId]) REFERENCES [Events].[Event]([Id]) ON DELETE CASCADE,
        CONSTRAINT UQ_EventAttendee UNIQUE ([EventId], [UserId])
    )

    CREATE INDEX IX_EventAttendee_EventId ON [Events].[EventAttendee]([EventId])
    CREATE INDEX IX_EventAttendee_UserId ON [Events].[EventAttendee]([UserId])
END
GO

-- EventRating Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Events].[EventRating]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Events].[EventRating]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] INT NOT NULL,
        [EventId] INT NOT NULL,
        [Rating] DECIMAL(3,2) NOT NULL CHECK ([Rating] >= 0 AND [Rating] <= 5),

        CONSTRAINT FK_EventRating_Event FOREIGN KEY ([EventId]) REFERENCES [Events].[Event]([Id]) ON DELETE CASCADE,
        CONSTRAINT UQ_EventRating UNIQUE ([UserId], [EventId])
    )

    CREATE INDEX IX_EventRating_EventId ON [Events].[EventRating]([EventId])
    CREATE INDEX IX_EventRating_UserId ON [Events].[EventRating]([UserId])
END
GO

-- FollowedActivity Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Events].[FollowedActivity]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Events].[FollowedActivity]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] INT NOT NULL,
        [ActivityId] INT NOT NULL,

        CONSTRAINT FK_FollowedActivity_Activity FOREIGN KEY ([ActivityId]) REFERENCES [Events].[Activity]([Id]),
        CONSTRAINT UQ_FollowedActivity UNIQUE ([UserId], [ActivityId])
    )

    CREATE INDEX IX_FollowedActivity_UserId ON [Events].[FollowedActivity]([UserId])
    CREATE INDEX IX_FollowedActivity_ActivityId ON [Events].[FollowedActivity]([ActivityId])
END
GO

PRINT 'Events module tables created successfully!'
GO

-- =============================================
-- SECURITY MODULE TABLES
-- =============================================

-- User Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SecurityManagement].[User]') AND type in (N'U'))
BEGIN
    CREATE TABLE [SecurityManagement].[User]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [FirstName] NVARCHAR(100) NOT NULL,
        [LastName] NVARCHAR(100) NOT NULL,
        [UserName] NVARCHAR(100) NOT NULL UNIQUE,
        [Password] NVARCHAR(500) NOT NULL,
        [PhoneNumber] NVARCHAR(50) NULL,
        [IsConfirmed] BIT NOT NULL DEFAULT 0,
        [IsAdmin] BIT NOT NULL DEFAULT 0,
        [ChangePasswordOnNextLogin] BIT NULL,
        [CityId] INT NULL,
        [CountryId] INT NULL,
        [DateCreated] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [IsEnabled] BIT NOT NULL DEFAULT 1
    )

    CREATE INDEX IX_User_UserName ON [SecurityManagement].[User]([UserName])
    CREATE INDEX IX_User_IsEnabled ON [SecurityManagement].[User]([IsEnabled])
    CREATE INDEX IX_User_CityId ON [SecurityManagement].[User]([CityId])
END
GO

-- LoginSession Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SecurityManagement].[LoginSession]') AND type in (N'U'))
BEGIN
    CREATE TABLE [SecurityManagement].[LoginSession]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] INT NOT NULL,
        [Created] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
        [Expires] DATETIME2(7) NOT NULL,
        [IpAddress] NVARCHAR(50) NULL,
        [RefreshToken] NVARCHAR(500) NOT NULL,
        [AccessToken] NVARCHAR(MAX) NOT NULL,

        CONSTRAINT FK_LoginSession_User FOREIGN KEY ([UserId]) REFERENCES [SecurityManagement].[User]([Id]) ON DELETE CASCADE
    )

    CREATE INDEX IX_LoginSession_UserId ON [SecurityManagement].[LoginSession]([UserId])
    CREATE INDEX IX_LoginSession_RefreshToken ON [SecurityManagement].[LoginSession]([RefreshToken])
    CREATE INDEX IX_LoginSession_Expires ON [SecurityManagement].[LoginSession]([Expires])
END
GO

-- Policy Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SecurityManagement].[Policy]') AND type in (N'U'))
BEGIN
    CREATE TABLE [SecurityManagement].[Policy]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(255) NOT NULL UNIQUE,
        [Document] NVARCHAR(MAX) NULL -- JSON document storage
    )

    CREATE INDEX IX_Policy_Name ON [SecurityManagement].[Policy]([Name])
END
GO

-- UserGroup Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SecurityManagement].[UserGroup]') AND type in (N'U'))
BEGIN
    CREATE TABLE [SecurityManagement].[UserGroup]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(255) NOT NULL UNIQUE
    )

    CREATE INDEX IX_UserGroup_Name ON [SecurityManagement].[UserGroup]([Name])
END
GO

-- UserGroupPolicy Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SecurityManagement].[UserGroupPolicy]') AND type in (N'U'))
BEGIN
    CREATE TABLE [SecurityManagement].[UserGroupPolicy]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [PolicyId] INT NOT NULL,
        [UserGroupId] INT NOT NULL,

        CONSTRAINT FK_UserGroupPolicy_Policy FOREIGN KEY ([PolicyId]) REFERENCES [SecurityManagement].[Policy]([Id]) ON DELETE CASCADE,
        CONSTRAINT FK_UserGroupPolicy_UserGroup FOREIGN KEY ([UserGroupId]) REFERENCES [SecurityManagement].[UserGroup]([Id]) ON DELETE CASCADE,
        CONSTRAINT UQ_UserGroupPolicy UNIQUE ([PolicyId], [UserGroupId])
    )

    CREATE INDEX IX_UserGroupPolicy_PolicyId ON [SecurityManagement].[UserGroupPolicy]([PolicyId])
    CREATE INDEX IX_UserGroupPolicy_UserGroupId ON [SecurityManagement].[UserGroupPolicy]([UserGroupId])
END
GO

-- UserUserGroup Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SecurityManagement].[UserUserGroup]') AND type in (N'U'))
BEGIN
    CREATE TABLE [SecurityManagement].[UserUserGroup]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] INT NOT NULL,
        [UserGroupId] INT NOT NULL,

        CONSTRAINT FK_UserUserGroup_User FOREIGN KEY ([UserId]) REFERENCES [SecurityManagement].[User]([Id]) ON DELETE CASCADE,
        CONSTRAINT FK_UserUserGroup_UserGroup FOREIGN KEY ([UserGroupId]) REFERENCES [SecurityManagement].[UserGroup]([Id]) ON DELETE CASCADE,
        CONSTRAINT UQ_UserUserGroup UNIQUE ([UserId], [UserGroupId])
    )

    CREATE INDEX IX_UserUserGroup_UserId ON [SecurityManagement].[UserUserGroup]([UserId])
    CREATE INDEX IX_UserUserGroup_UserGroupId ON [SecurityManagement].[UserUserGroup]([UserGroupId])
END
GO

PRINT 'Security module tables created successfully!'
GO

-- =============================================
-- ACCOUNTING MODULE TABLES
-- =============================================

-- User Table (Accounting)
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

-- Supplier Table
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

-- Konto (Chart of Accounts) Table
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

-- Invoice Table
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

-- LineItem Table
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

-- KufEntry Table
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

PRINT 'Accounting module tables created successfully!'
GO

-- =============================================
-- SUMMARY
-- =============================================

PRINT ''
PRINT '========================================='
PRINT 'DATABASE SCHEMA CREATION COMPLETE!'
PRINT '========================================='
PRINT ''
PRINT 'Schemas Created: 3'
PRINT '  - Events'
PRINT '  - SecurityManagement'
PRINT '  - accounting'
PRINT ''
PRINT 'Total Tables Created: 17'
PRINT ''
PRINT 'Events Module Tables: 5'
PRINT '  - Activity'
PRINT '  - Event'
PRINT '  - EventAttendee'
PRINT '  - EventRating'
PRINT '  - FollowedActivity'
PRINT ''
PRINT 'Security Module Tables: 6'
PRINT '  - User'
PRINT '  - LoginSession'
PRINT '  - Policy'
PRINT '  - UserGroup'
PRINT '  - UserGroupPolicy'
PRINT '  - UserUserGroup'
PRINT ''
PRINT 'Accounting Module Tables: 6'
PRINT '  - User'
PRINT '  - Supplier'
PRINT '  - Konto'
PRINT '  - Invoice'
PRINT '  - LineItem'
PRINT '  - KufEntry'
PRINT ''
PRINT '========================================='

-- Verify tables were created
SELECT
    s.name AS SchemaName,
    t.name AS TableName,
    (SELECT COUNT(*) FROM sys.columns WHERE object_id = t.object_id) AS ColumnCount
FROM
    sys.tables t
INNER JOIN
    sys.schemas s ON t.schema_id = s.schema_id
WHERE
    s.name IN ('Events', 'SecurityManagement', 'accounting')
ORDER BY
    s.name, t.name

GO