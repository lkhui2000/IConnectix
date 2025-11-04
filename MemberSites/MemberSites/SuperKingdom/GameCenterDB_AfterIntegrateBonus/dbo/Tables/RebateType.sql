CREATE TABLE [dbo].[RebateType] (
    [Code]  NVARCHAR (50)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_RebateType] PRIMARY KEY CLUSTERED ([Code] ASC)
);

