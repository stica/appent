CREATE TABLE [accounting].[KufEntry] (
    [Id]        INT            IDENTITY (1, 1) NOT NULL,
    [InvoiceId] INT            NOT NULL,
    [UserId]    INT            NOT NULL,
    [EntryDate] DATETIME2 (7)  NOT NULL,
    [Status]    INT            DEFAULT ((1)) NOT NULL,
    [Notes]     NVARCHAR (MAX) NULL,
    [CreatedAt] DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    [UpdatedAt] DATETIME2 (7)  NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_KufEntry_Invoice] FOREIGN KEY ([InvoiceId]) REFERENCES [accounting].[Invoice] ([Id]),
    CONSTRAINT [FK_KufEntry_User] FOREIGN KEY ([UserId]) REFERENCES [accounting].[User] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_KufEntry_EntryDate]
    ON [accounting].[KufEntry]([EntryDate] DESC);


GO
CREATE NONCLUSTERED INDEX [IX_KufEntry_Status]
    ON [accounting].[KufEntry]([Status] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_KufEntry_InvoiceId]
    ON [accounting].[KufEntry]([InvoiceId] ASC);

