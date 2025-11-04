CREATE TABLE [dbo].[Language] (
    [Code]  NVARCHAR (10)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (100) NULL,
    CONSTRAINT [PK_Language] PRIMARY KEY CLUSTERED ([Code] ASC)
);

