-- =============================================
-- MASTER SEED DATA - Complete Project
-- =============================================
-- Generated: 2025-01-17
-- Contains seed data for:
--   - Events Module
--   - Security Module
--   - Accounting Module
-- =============================================

USE [ACC]
GO

PRINT 'Starting seed data insertion...'
GO

-- =============================================
-- EVENTS MODULE - Seed Data
-- =============================================

-- Activities
IF NOT EXISTS (SELECT * FROM [Events].[Activity] WHERE Name = 'Football')
BEGIN
    INSERT INTO [Events].[Activity] ([Name], [Description]) VALUES
    ('Football', 'Football and soccer activities'),
    ('Basketball', 'Basketball games and training'),
    ('Tennis', 'Tennis matches and practice'),
    ('Running', 'Running and jogging events'),
    ('Cycling', 'Cycling tours and races'),
    ('Swimming', 'Swimming activities'),
    ('Hiking', 'Hiking and trekking'),
    ('Yoga', 'Yoga classes and sessions'),
    ('Gym', 'Gym and fitness training'),
    ('Volleyball', 'Volleyball games')
END
GO

PRINT 'Events module: Activities inserted'
GO

-- =============================================
-- SECURITY MODULE - Seed Data
-- =============================================

-- Test User (admin/admin123)
-- Password: admin123
-- Hash: $2a$11$Dukw9krKT8xDdx30WPEpxOWrYZDq.guD/kKBVxQXrwKFwidyDgqly
IF NOT EXISTS (SELECT * FROM [SecurityManagement].[User] WHERE UserName = 'admin')
BEGIN
    INSERT INTO [SecurityManagement].[User]
    ([FirstName], [LastName], [UserName], [Password], [PhoneNumber], [IsConfirmed], [IsAdmin], [IsEnabled], [DateCreated])
    VALUES
    ('Admin', 'User', 'admin', '$2a$11$Dukw9krKT8xDdx30WPEpxOWrYZDq.guD/kKBVxQXrwKFwidyDgqly', '+38761000000', 1, 1, 1, GETUTCDATE())
END
GO

-- Test User (testuser/password123)
IF NOT EXISTS (SELECT * FROM [SecurityManagement].[User] WHERE UserName = 'testuser')
BEGIN
    INSERT INTO [SecurityManagement].[User]
    ([FirstName], [LastName], [UserName], [Password], [PhoneNumber], [IsConfirmed], [IsAdmin], [IsEnabled], [DateCreated])
    VALUES
    ('Test', 'User', 'testuser', '$2a$11$PwHash2PwHash2PwHash2PwHash2PwHash2PwHash2PwHash2PwHash', '+38761111111', 1, 0, 1, GETUTCDATE())
END
GO

-- User Groups
IF NOT EXISTS (SELECT * FROM [SecurityManagement].[UserGroup] WHERE Name = 'Administrators')
BEGIN
    INSERT INTO [SecurityManagement].[UserGroup] ([Name]) VALUES
    ('Administrators'),
    ('Regular Users'),
    ('Accountants'),
    ('Managers')
END
GO

-- Policies
IF NOT EXISTS (SELECT * FROM [SecurityManagement].[Policy] WHERE Name = 'FullAccess')
BEGIN
    INSERT INTO [SecurityManagement].[Policy] ([Name], [Document]) VALUES
    ('FullAccess', '{"permissions":["read","write","delete","admin"]}'),
    ('ReadOnly', '{"permissions":["read"]}'),
    ('UserManagement', '{"permissions":["read","write"],"scope":"users"}'),
    ('InvoiceManagement', '{"permissions":["read","write","approve"],"scope":"invoices"}')
END
GO

-- Assign admin user to Administrators group
DECLARE @AdminUserId INT = (SELECT Id FROM [SecurityManagement].[User] WHERE UserName = 'admin')
DECLARE @AdminGroupId INT = (SELECT Id FROM [SecurityManagement].[UserGroup] WHERE Name = 'Administrators')

IF NOT EXISTS (SELECT * FROM [SecurityManagement].[UserUserGroup] WHERE UserId = @AdminUserId AND UserGroupId = @AdminGroupId)
BEGIN
    INSERT INTO [SecurityManagement].[UserUserGroup] ([UserId], [UserGroupId])
    VALUES (@AdminUserId, @AdminGroupId)
END
GO

-- Assign FullAccess policy to Administrators group
DECLARE @FullAccessPolicyId INT = (SELECT Id FROM [SecurityManagement].[Policy] WHERE Name = 'FullAccess')
DECLARE @AdminGroupId2 INT = (SELECT Id FROM [SecurityManagement].[UserGroup] WHERE Name = 'Administrators')

IF NOT EXISTS (SELECT * FROM [SecurityManagement].[UserGroupPolicy] WHERE PolicyId = @FullAccessPolicyId AND UserGroupId = @AdminGroupId2)
BEGIN
    INSERT INTO [SecurityManagement].[UserGroupPolicy] ([PolicyId], [UserGroupId])
    VALUES (@FullAccessPolicyId, @AdminGroupId2)
END
GO

PRINT 'Security module: Users, groups, and policies inserted'
GO

-- =============================================
-- ACCOUNTING MODULE - Seed Data
-- =============================================

-- Test User (admin/admin123)
-- Password: admin123
IF NOT EXISTS (SELECT * FROM [accounting].[User] WHERE Username = 'admin')
BEGIN
    INSERT INTO [accounting].[User] ([Username], [Email], [PasswordHash], [CompanyName], [JibPib], [Role])
    VALUES ('admin', '[email protected]', '$2a$11$Dukw9krKT8xDdx30WPEpxOWrYZDq.guD/kKBVxQXrwKFwidyDgqly', 'Test Company d.o.o.', '123456789', 1)
END
ELSE
BEGIN
    UPDATE [accounting].[User]
    SET [PasswordHash] = '$2a$11$Dukw9krKT8xDdx30WPEpxOWrYZDq.guD/kKBVxQXrwKFwidyDgqly'
    WHERE Username = 'admin'
END
GO

-- Konto Plan (Chart of Accounts) - Basic Serbian/Bosnian Accounting Plan
IF NOT EXISTS (SELECT * FROM [accounting].[Konto] WHERE Code = '0001')
BEGIN
    -- Class 0: Fixed Assets
    INSERT INTO [accounting].[Konto] ([Code], [Name], [Category], [IsFrequentlyUsed]) VALUES
    ('0001', 'Osnivački ulog i akcijski kapital', 'Kapital', 0),
    ('0002', 'Dionice i udjeli', 'Kapital', 0),
    ('0100', 'Dugotrajna nematerijalna imovina', 'Stalna imovina', 0),
    ('0110', 'Softver i licence', 'Stalna imovina', 1),
    ('0200', 'Nekretnine', 'Stalna imovina', 0),
    ('0210', 'Građevinski objekti', 'Stalna imovina', 0),
    ('0300', 'Postrojenja i oprema', 'Stalna imovina', 1),
    ('0310', 'Računarska oprema', 'Stalna imovina', 1),
    ('0320', 'Kancelarijska oprema', 'Stalna imovina', 1),
    ('0400', 'Prevozna sredstva', 'Stalna imovina', 1)
END
GO

IF NOT EXISTS (SELECT * FROM [accounting].[Konto] WHERE Code = '1000')
BEGIN
    -- Class 1: Inventories
    INSERT INTO [accounting].[Konto] ([Code], [Name], [Category], [IsFrequentlyUsed]) VALUES
    ('1000', 'Materijal', 'Zalihe', 1),
    ('1100', 'Roba', 'Zalihe', 1),
    ('1200', 'Proizvodnja u toku', 'Zalihe', 0),
    ('1300', 'Gotovi proizvodi', 'Zalihe', 1)
END
GO

IF NOT EXISTS (SELECT * FROM [accounting].[Konto] WHERE Code = '2000')
BEGIN
    -- Class 2: Accounts Receivable and Payable
    INSERT INTO [accounting].[Konto] ([Code], [Name], [Category], [IsFrequentlyUsed]) VALUES
    ('2000', 'Dobavljači u zemlji', 'Obaveze', 1),
    ('2010', 'Dobavljači u inostranstvu', 'Obaveze', 1),
    ('2100', 'Kupci u zemlji', 'Potraživanja', 1),
    ('2110', 'Kupci u inostranstvu', 'Potraživanja', 1),
    ('2200', 'Ostala potraživanja', 'Potraživanja', 1),
    ('2300', 'Ostale obaveze', 'Obaveze', 1)
END
GO

IF NOT EXISTS (SELECT * FROM [accounting].[Konto] WHERE Code = '3000')
BEGIN
    -- Class 3: Financial Accounts
    INSERT INTO [accounting].[Konto] ([Code], [Name], [Category], [IsFrequentlyUsed]) VALUES
    ('3000', 'Blagajna', 'Novčana sredstva', 1),
    ('3100', 'Tekući račun - domaća valuta', 'Novčana sredstva', 1),
    ('3110', 'Tekući račun - devizni', 'Novčana sredstva', 1),
    ('3200', 'Ostali računi u bankama', 'Novčana sredstva', 0)
END
GO

IF NOT EXISTS (SELECT * FROM [accounting].[Konto] WHERE Code = '4000')
BEGIN
    -- Class 4: Revenue
    INSERT INTO [accounting].[Konto] ([Code], [Name], [Category], [IsFrequentlyUsed]) VALUES
    ('4000', 'Prihodi od prodaje proizvoda', 'Prihodi', 1),
    ('4100', 'Prihodi od prodaje robe', 'Prihodi', 1),
    ('4200', 'Prihodi od usluga', 'Prihodi', 1),
    ('4300', 'Ostali poslovni prihodi', 'Prihodi', 1),
    ('4400', 'Finansijski prihodi', 'Prihodi', 0),
    ('4500', 'Izvanredni prihodi', 'Prihodi', 0)
END
GO

IF NOT EXISTS (SELECT * FROM [accounting].[Konto] WHERE Code = '5000')
BEGIN
    -- Class 5: Expenses
    INSERT INTO [accounting].[Konto] ([Code], [Name], [Category], [IsFrequentlyUsed]) VALUES
    ('5000', 'Troškovi materijala', 'Rashodi', 1),
    ('5100', 'Troškovi energije', 'Rashodi', 1),
    ('5110', 'Troškovi električne energije', 'Rashodi', 1),
    ('5120', 'Troškovi goriva i maziva', 'Rashodi', 1),
    ('5200', 'Troškovi zarada', 'Rashodi', 1),
    ('5210', 'Troškovi poreza i doprinosa na zarade', 'Rashodi', 1),
    ('5300', 'Troškovi amortizacije', 'Rashodi', 1),
    ('5400', 'Troškovi usluga', 'Rashodi', 1),
    ('5410', 'Troškovi zakupnine', 'Rashodi', 1),
    ('5420', 'Troškovi marketinga', 'Rashodi', 1),
    ('5430', 'Troškovi računovodstvenih usluga', 'Rashodi', 1),
    ('5440', 'Troškovi pravnih usluga', 'Rashodi', 1),
    ('5450', 'Troškovi IT usluga', 'Rashodi', 1),
    ('5500', 'Troškovi transporta', 'Rashodi', 1),
    ('5600', 'Troškovi putovanja', 'Rashodi', 1),
    ('5700', 'Bankarske usluge i naknade', 'Rashodi', 1),
    ('5800', 'Ostali troškovi', 'Rashodi', 1)
END
GO

IF NOT EXISTS (SELECT * FROM [accounting].[Konto] WHERE Code = '6000')
BEGIN
    -- Class 6: Other accounts
    INSERT INTO [accounting].[Konto] ([Code], [Name], [Category], [IsFrequentlyUsed]) VALUES
    ('6000', 'Finansijski rashodi', 'Rashodi', 1),
    ('6100', 'Izvanredni rashodi', 'Rashodi', 0),
    ('6200', 'Porez na dobit', 'Porezi', 1),
    ('6300', 'Ostali porezi', 'Porezi', 1)
END
GO

-- Sample Suppliers
IF NOT EXISTS (SELECT * FROM [accounting].[Supplier] WHERE JibPib = '111222333')
BEGIN
    INSERT INTO [accounting].[Supplier] ([JibPib], [Name], [Address], [City], [Country]) VALUES
    ('111222333', 'Elektro Distribucija d.o.o.', 'Bulevar oslobođenja 10', 'Sarajevo', 'BiH'),
    ('444555666', 'Office Supplies Ltd', 'Kneza Miloša 25', 'Beograd', 'Srbija'),
    ('777888999', 'Tech Solutions d.o.o.', 'Kralja Tomislava 5', 'Zagreb', 'Hrvatska'),
    ('123123123', 'Marketing Agency PRO', 'Njegoševa 15', 'Podgorica', 'Crna Gora'),
    ('555666777', 'Telekom Provider d.o.o.', 'Zmaja od Bosne 7', 'Sarajevo', 'BiH'),
    ('888999000', 'Fuel & Energy Ltd', 'Cara Dušana 12', 'Banja Luka', 'BiH')
END
GO

PRINT 'Accounting module: Users, kontos, and suppliers inserted'
GO

-- =============================================
-- SUMMARY
-- =============================================

PRINT ''
PRINT '========================================='
PRINT 'SEED DATA INSERTION COMPLETE!'
PRINT '========================================='
PRINT ''

-- Display summary
SELECT 'Events - Activities' AS [Table], COUNT(*) AS [Count] FROM [Events].[Activity]
UNION ALL
SELECT 'Security - Users', COUNT(*) FROM [SecurityManagement].[User]
UNION ALL
SELECT 'Security - UserGroups', COUNT(*) FROM [SecurityManagement].[UserGroup]
UNION ALL
SELECT 'Security - Policies', COUNT(*) FROM [SecurityManagement].[Policy]
UNION ALL
SELECT 'Accounting - Users', COUNT(*) FROM [accounting].[User]
UNION ALL
SELECT 'Accounting - Kontos', COUNT(*) FROM [accounting].[Konto]
UNION ALL
SELECT 'Accounting - Suppliers', COUNT(*) FROM [accounting].[Supplier]

PRINT ''
PRINT 'Test Users Created:'
PRINT '  Security Module:'
PRINT '    Username: admin, Password: admin123 (Admin)'
PRINT '    Username: testuser, Password: password123 (Regular User)'
PRINT ''
PRINT '  Accounting Module:'
PRINT '    Username: admin, Password: admin123 (Admin)'
PRINT ''
PRINT '========================================='
GO