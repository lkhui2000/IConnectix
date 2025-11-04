CREATE TABLE [dbo].[RefTable] (
    [Name]          NVARCHAR (50)  NOT NULL,
    [Names]         NVARCHAR (MAX) NULL,
    [SingularName]  NVARCHAR (50)  NULL,
    [PluralizeName] NVARCHAR (50)  NULL,
    CONSTRAINT [PK_RefTable] PRIMARY KEY CLUSTERED ([Name] ASC)
);

