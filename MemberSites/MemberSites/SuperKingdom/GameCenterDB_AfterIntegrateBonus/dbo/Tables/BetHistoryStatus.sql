CREATE TABLE [dbo].[BetHistoryStatus] (
    [Code]  NVARCHAR (50)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_BetHistoryStatus] PRIMARY KEY CLUSTERED ([Code] ASC)
);

