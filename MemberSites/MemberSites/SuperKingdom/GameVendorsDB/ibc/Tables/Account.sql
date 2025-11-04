CREATE TABLE [ibc].[Account] (
    [AccountID]   NVARCHAR (50) NOT NULL,
    [AccountName] NVARCHAR (50) NOT NULL,
    [SecretKey]   NVARCHAR (50) NULL,
    [VersionKey]  BIGINT        NULL,
    CONSTRAINT [PK_Account_1] PRIMARY KEY CLUSTERED ([AccountID] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Account]
    ON [ibc].[Account]([AccountName] ASC);

