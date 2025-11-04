CREATE TABLE [dbo].[Bank] (
    [Code]   NVARCHAR (10)  NOT NULL,
    [Name]   NVARCHAR (50)  NULL,
    [Names]  NVARCHAR (MAX) NULL,
    [Active] BIT            NULL,
    [Remark] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Bank] PRIMARY KEY CLUSTERED ([Code] ASC)
);

