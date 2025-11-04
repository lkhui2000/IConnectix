CREATE TABLE [p365].[Currency] (
    [Code]    NVARCHAR (50) NOT NULL,
    [Name]    NVARCHAR (50) NULL,
    [MapCode] NVARCHAR (50) NULL,
    CONSTRAINT [PK_Currency] PRIMARY KEY CLUSTERED ([Code] ASC)
);

