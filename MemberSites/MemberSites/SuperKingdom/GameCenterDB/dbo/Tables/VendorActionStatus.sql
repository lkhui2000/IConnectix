CREATE TABLE [dbo].[VendorActionStatus] (
    [Code]  NVARCHAR (10)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_VendorActionStatus] PRIMARY KEY CLUSTERED ([Code] ASC)
);

