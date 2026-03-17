CREATE TABLE [SecurityManagement].[UserGroup] (
    [Id]   INT            IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (255) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    UNIQUE NONCLUSTERED ([Name] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_UserGroup_Name]
    ON [SecurityManagement].[UserGroup]([Name] ASC);

