CREATE TABLE [accounting].[User] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [Username]     NVARCHAR (100) NOT NULL,
    [Email]        NVARCHAR (255) NOT NULL,
    [PasswordHash] NVARCHAR (500) NOT NULL,
    [CompanyName]  NVARCHAR (255) NOT NULL,
    [JibPib]       NVARCHAR (50)  NOT NULL,
    [Role]         INT            DEFAULT ((2)) NOT NULL,
    [CreatedAt]    DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    [UpdatedAt]    DATETIME2 (7)  NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    UNIQUE NONCLUSTERED ([Email] ASC),
    UNIQUE NONCLUSTERED ([Username] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_User_JibPib]
    ON [accounting].[User]([JibPib] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_User_Email]
    ON [accounting].[User]([Email] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_User_Username]
    ON [accounting].[User]([Username] ASC);

