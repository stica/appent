CREATE TABLE [SecurityManagement].[UserUserGroup] (
    [Id]          INT IDENTITY (1, 1) NOT NULL,
    [UserId]      INT NOT NULL,
    [UserGroupId] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_UserUserGroup_User] FOREIGN KEY ([UserId]) REFERENCES [SecurityManagement].[User] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserUserGroup_UserGroup] FOREIGN KEY ([UserGroupId]) REFERENCES [SecurityManagement].[UserGroup] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [UQ_UserUserGroup] UNIQUE NONCLUSTERED ([UserId] ASC, [UserGroupId] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_UserUserGroup_UserGroupId]
    ON [SecurityManagement].[UserUserGroup]([UserGroupId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_UserUserGroup_UserId]
    ON [SecurityManagement].[UserUserGroup]([UserId] ASC);

