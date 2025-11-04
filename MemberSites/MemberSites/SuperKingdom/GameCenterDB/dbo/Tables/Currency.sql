CREATE TABLE [dbo].[Currency] (
    [Code]   NVARCHAR (3)   NOT NULL,
    [Name]   VARCHAR (50)   NULL,
    [Names]  NVARCHAR (MAX) NULL,
    [Active] BIT            NULL,
    CONSTRAINT [PK_Currency] PRIMARY KEY CLUSTERED ([Code] ASC)
);

