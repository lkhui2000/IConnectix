CREATE TABLE [dbo].[PaymentProvider] (
    [Code]    NVARCHAR (50)  NOT NULL,
    [Remarks] NVARCHAR (MAX) NULL,
    [Active]  BIT            NULL,
    CONSTRAINT [PK_PaymentProvider] PRIMARY KEY CLUSTERED ([Code] ASC)
);

