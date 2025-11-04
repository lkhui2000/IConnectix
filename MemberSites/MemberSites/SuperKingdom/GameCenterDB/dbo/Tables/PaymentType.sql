CREATE TABLE [dbo].[PaymentType] (
    [Code]  NVARCHAR (10)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_PaymentType] PRIMARY KEY CLUSTERED ([Code] ASC)
);

