CREATE TABLE [dbo].[RecordType] (
    [Code]  NVARCHAR (50)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_RecordType] PRIMARY KEY CLUSTERED ([Code] ASC)
);

