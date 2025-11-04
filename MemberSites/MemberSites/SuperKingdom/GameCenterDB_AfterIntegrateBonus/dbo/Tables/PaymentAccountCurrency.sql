CREATE TABLE [dbo].[PaymentAccountCurrency] (
    [PaymentAccountID] INT          NOT NULL,
    [CurrencyCode]     NVARCHAR (3) NOT NULL,
    CONSTRAINT [PK_PaymentAccountCurrency] PRIMARY KEY CLUSTERED ([PaymentAccountID] ASC, [CurrencyCode] ASC),
    CONSTRAINT [FK_PaymentAccountCurrency_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]) ON DELETE CASCADE,
    CONSTRAINT [FK_PaymentAccountCurrency_PaymentAccount] FOREIGN KEY ([PaymentAccountID]) REFERENCES [dbo].[PaymentAccount] ([ID]) ON DELETE CASCADE
);

