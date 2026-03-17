CREATE TABLE [SecurityManagement].[LoginSession] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [UserId]       INT            NOT NULL,
    [Created]      DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    [Expires]      DATETIME2 (7)  NOT NULL,
    [IpAddress]    NVARCHAR (50)  NULL,
    [RefreshToken] NVARCHAR (500) NOT NULL,
    [AccessToken]  NVARCHAR (MAX) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_LoginSession_User] FOREIGN KEY ([UserId]) REFERENCES [SecurityManagement].[User] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_LoginSession_Expires]
    ON [SecurityManagement].[LoginSession]([Expires] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_LoginSession_RefreshToken]
    ON [SecurityManagement].[LoginSession]([RefreshToken] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_LoginSession_UserId]
    ON [SecurityManagement].[LoginSession]([UserId] ASC);

