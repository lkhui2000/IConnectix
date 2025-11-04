CREATE TABLE [dbo].[Fee] (
    [Type]        NVARCHAR (50)  NOT NULL,
    [Description] NVARCHAR (100) NULL,
    [Name]        NVARCHAR (50)  NULL,
    [Names]       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Fee] PRIMARY KEY CLUSTERED ([Type] ASC)
);

