CREATE TABLE [SecurityManagement].[User] (
    [Id]                        INT            IDENTITY (1, 1) NOT NULL,
    [FirstName]                 NVARCHAR (100) NOT NULL,
    [LastName]                  NVARCHAR (100) NOT NULL,
    [UserName]                  NVARCHAR (100) NOT NULL,
    [Password]                  NVARCHAR (500) NOT NULL,
    [PhoneNumber]               NVARCHAR (50)  NULL,
    [IsConfirmed]               BIT            DEFAULT ((0)) NOT NULL,
    [IsAdmin]                   BIT            DEFAULT ((0)) NOT NULL,
    [ChangePasswordOnNextLogin] BIT            NULL,
    [CityId]                    INT            NULL,
    [CountryId]                 INT            NULL,
    [DateCreated]               DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    [IsEnabled]                 BIT            DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    UNIQUE NONCLUSTERED ([UserName] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_User_CityId]
    ON [SecurityManagement].[User]([CityId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_User_IsEnabled]
    ON [SecurityManagement].[User]([IsEnabled] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_User_UserName]
    ON [SecurityManagement].[User]([UserName] ASC);

