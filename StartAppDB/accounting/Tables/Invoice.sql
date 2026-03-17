CREATE TABLE [accounting].[Invoice] (
    [Id]              INT             IDENTITY (1, 1) NOT NULL,
    [UserId]          INT             NOT NULL,
    [UploadId]        NVARCHAR (100)  NULL,
    [SupplierId]      INT             NULL,
    [SupplierJibPib]  NVARCHAR (50)   NOT NULL,
    [SupplierName]    NVARCHAR (255)  NOT NULL,
    [SupplierAddress] NVARCHAR (500)  NULL,
    [SupplierCity]    NVARCHAR (100)  NULL,
    [SupplierCountry] NVARCHAR (100)  NULL,
    [CustomerJibPib]  NVARCHAR (50)   NOT NULL,
    [CustomerName]    NVARCHAR (255)  NOT NULL,
    [CustomerAddress] NVARCHAR (500)  NULL,
    [CustomerCity]    NVARCHAR (100)  NULL,
    [CustomerCountry] NVARCHAR (100)  NULL,
    [IssueDate]       DATETIME2 (7)   NOT NULL,
    [BookingDate]     DATETIME2 (7)   NOT NULL,
    [DueDate]         DATETIME2 (7)   NULL,
    [Subtotal]        DECIMAL (18, 2) DEFAULT ((0)) NOT NULL,
    [VatTotal]        DECIMAL (18, 2) DEFAULT ((0)) NOT NULL,
    [Total]           DECIMAL (18, 2) DEFAULT ((0)) NOT NULL,
    [Status]          INT             DEFAULT ((1)) NOT NULL,
    [CreatedAt]       DATETIME2 (7)   DEFAULT (getutcdate()) NOT NULL,
    [UpdatedAt]       DATETIME2 (7)   NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Invoice_Supplier] FOREIGN KEY ([SupplierId]) REFERENCES [accounting].[Supplier] ([Id]),
    CONSTRAINT [FK_Invoice_User] FOREIGN KEY ([UserId]) REFERENCES [accounting].[User] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_Invoice_SupplierJibPib]
    ON [accounting].[Invoice]([SupplierJibPib] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Invoice_IssueDate]
    ON [accounting].[Invoice]([IssueDate] DESC);


GO
CREATE NONCLUSTERED INDEX [IX_Invoice_Status]
    ON [accounting].[Invoice]([Status] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Invoice_UserId]
    ON [accounting].[Invoice]([UserId] ASC);

