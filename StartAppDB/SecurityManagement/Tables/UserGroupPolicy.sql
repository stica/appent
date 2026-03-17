CREATE TABLE [SecurityManagement].[UserGroupPolicy] (
    [Id]          INT IDENTITY (1, 1) NOT NULL,
    [PolicyId]    INT NOT NULL,
    [UserGroupId] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_UserGroupPolicy_Policy] FOREIGN KEY ([PolicyId]) REFERENCES [SecurityManagement].[Policy] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserGroupPolicy_UserGroup] FOREIGN KEY ([UserGroupId]) REFERENCES [SecurityManagement].[UserGroup] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [UQ_UserGroupPolicy] UNIQUE NONCLUSTERED ([PolicyId] ASC, [UserGroupId] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_UserGroupPolicy_UserGroupId]
    ON [SecurityManagement].[UserGroupPolicy]([UserGroupId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_UserGroupPolicy_PolicyId]
    ON [SecurityManagement].[UserGroupPolicy]([PolicyId] ASC);

