CREATE TABLE [dbo].[RebateStatus] (
    [Code]  NVARCHAR (50)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_RebateStatus] PRIMARY KEY CLUSTERED ([Code] ASC)
);

