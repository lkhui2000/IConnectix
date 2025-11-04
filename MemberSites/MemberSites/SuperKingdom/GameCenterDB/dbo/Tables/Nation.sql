CREATE TABLE [dbo].[Nation] (
    [Code]  NVARCHAR (3)   NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Nation] PRIMARY KEY CLUSTERED ([Code] ASC)
);

