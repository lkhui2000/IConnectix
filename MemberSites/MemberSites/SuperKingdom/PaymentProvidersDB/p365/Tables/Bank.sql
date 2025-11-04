CREATE TABLE [p365].[Bank] (
    [Code]    NVARCHAR (50)  NOT NULL,
    [Name]    NVARCHAR (50)  NULL,
    [MapCode] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Bank] PRIMARY KEY CLUSTERED ([Code] ASC)
);

