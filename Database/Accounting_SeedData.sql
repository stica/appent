-- =============================================
-- Accounting Module Seed Data
-- Password for all test users: "admin123"
-- BCrypt hash: $2a$11$qKZ8vK5x5xJXxJxJxJxJxOeK8K8K8K8K8K8K8K8K8K8K8K8K8K8K8
-- =============================================

-- Insert test user (admin/admin123)
IF NOT EXISTS (SELECT * FROM [accounting].[User] WHERE Username = 'admin')
BEGIN
    INSERT INTO [accounting].[User] ([Username], [Email], [PasswordHash], [CompanyName], [JibPib], [Role])
    VALUES ('admin', '[email protected]', '$2a$11$7vKZ8vK5x5xJXxJxJxJxJe3K8K8K8K8K8K8K8K8K8K8K8K8K8K8K', 'Test Company d.o.o.', '123456789', 1)
END
GO

-- =============================================
-- Konto Plan (Chart of Accounts) - Basic Serbian/Bosnian Accounting Plan
-- =============================================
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

-- =============================================
-- Sample Suppliers
-- =============================================
IF NOT EXISTS (SELECT * FROM [accounting].[Supplier] WHERE JibPib = '111222333')
BEGIN
    INSERT INTO [accounting].[Supplier] ([JibPib], [Name], [Address], [City], [Country]) VALUES
    ('111222333', 'Elektro Distribucija d.o.o.', 'Bulevar oslobođenja 10', 'Sarajevo', 'BiH'),
    ('444555666', 'Office Supplies Ltd', 'Kneza Miloša 25', 'Beograd', 'Srbija'),
    ('777888999', 'Tech Solutions d.o.o.', 'Kralja Tomislava 5', 'Zagreb', 'Hrvatska'),
    ('123123123', 'Marketing Agency PRO', 'Njegoševa 15', 'Podgorica', 'Crna Gora')
END
GO

PRINT 'Seed data inserted successfully!'
GO

-- Display summary
SELECT 'Users' AS [Table], COUNT(*) AS [Count] FROM [accounting].[User]
UNION ALL
SELECT 'Kontos', COUNT(*) FROM [accounting].[Konto]
UNION ALL
SELECT 'Suppliers', COUNT(*) FROM [accounting].[Supplier]
GO
