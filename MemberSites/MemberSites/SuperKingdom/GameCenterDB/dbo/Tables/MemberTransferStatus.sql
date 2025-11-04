CREATE TABLE [dbo].[MemberTransferStatus] (
    [Code]  NVARCHAR (10)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MemberTransferStatus] PRIMARY KEY CLUSTERED ([Code] ASC)
);

