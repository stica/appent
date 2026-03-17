CREATE TABLE [accounting].[Konto] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [Code]             NVARCHAR (20)  NOT NULL,
    [Name]             NVARCHAR (255) NOT NULL,
    [Category]         NVARCHAR (100) NULL,
    [IsFrequentlyUsed] BIT            DEFAULT ((0)) NOT NULL,
    [UsageCount]       INT            DEFAULT ((0)) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    [UpdatedAt]        DATETIME2 (7)  NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    UNIQUE NONCLUSTERED ([Code] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_Konto_UsageCount]
    ON [accounting].[Konto]([UsageCount] DESC);


GO
CREATE NONCLUSTERED INDEX [IX_Konto_Category]
    ON [accounting].[Konto]([Category] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Konto_Code]
    ON [accounting].[Konto]([Code] ASC);

