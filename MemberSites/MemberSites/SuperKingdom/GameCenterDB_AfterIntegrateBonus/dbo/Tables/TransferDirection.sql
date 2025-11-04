CREATE TABLE [dbo].[TransferDirection] (
    [Code]  NVARCHAR (10) NOT NULL,
    [Name]  NVARCHAR (50) NULL,
    [Names] NVARCHAR (50) NULL,
    CONSTRAINT [PK_TransferDirection] PRIMARY KEY CLUSTERED ([Code] ASC)
);

