CREATE TABLE [accounting].[LineItem] (
    [Id]          INT             IDENTITY (1, 1) NOT NULL,
    [InvoiceId]   INT             NOT NULL,
    [KontoId]     INT             NULL,
    [KontoCode]   NVARCHAR (20)   NOT NULL,
    [KontoName]   NVARCHAR (255)  NOT NULL,
    [Description] NVARCHAR (500)  NULL,
    [Amount]      DECIMAL (18, 2) DEFAULT ((0)) NOT NULL,
    [Vat]         DECIMAL (5, 2)  DEFAULT ((0)) NOT NULL,
    [VatAmount]   DECIMAL (18, 2) DEFAULT ((0)) NOT NULL,
    [Total]       DECIMAL (18, 2) DEFAULT ((0)) NOT NULL,
    [CreatedAt]   DATETIME2 (7)   DEFAULT (getutcdate()) NOT NULL,
    [UpdatedAt]   DATETIME2 (7)   NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_LineItem_Invoice] FOREIGN KEY ([InvoiceId]) REFERENCES [accounting].[Invoice] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_LineItem_Konto] FOREIGN KEY ([KontoId]) REFERENCES [accounting].[Konto] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_LineItem_KontoId]
    ON [accounting].[LineItem]([KontoId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_LineItem_InvoiceId]
    ON [accounting].[LineItem]([InvoiceId] ASC);

