CREATE TABLE [dbo].[PaymentStatus] (
    [Code]  NVARCHAR (10)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_PaymentStatus] PRIMARY KEY CLUSTERED ([Code] ASC)
);

