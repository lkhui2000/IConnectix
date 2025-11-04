CREATE TABLE [dbo].[AdjustmentStatus] (
    [Code]  NVARCHAR (10)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AdjustmentStatus] PRIMARY KEY CLUSTERED ([Code] ASC)
);

