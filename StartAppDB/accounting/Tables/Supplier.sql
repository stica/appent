CREATE TABLE [accounting].[Supplier] (
    [Id]        INT            IDENTITY (1, 1) NOT NULL,
    [JibPib]    NVARCHAR (50)  NOT NULL,
    [Name]      NVARCHAR (255) NOT NULL,
    [Address]   NVARCHAR (500) NULL,
    [City]      NVARCHAR (100) NULL,
    [Country]   NVARCHAR (100) NULL,
    [CreatedAt] DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    [UpdatedAt] DATETIME2 (7)  NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    UNIQUE NONCLUSTERED ([JibPib] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_Supplier_Name]
    ON [accounting].[Supplier]([Name] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Supplier_JibPib]
    ON [accounting].[Supplier]([JibPib] ASC);

