CREATE TABLE [dbo].[PaymentAccountBankCurrency] (
    [PaymentAccountID] INT           NOT NULL,
    [BankCode]         NVARCHAR (10) NOT NULL,
    [CurrencyCode]     NVARCHAR (3)  NOT NULL,
    CONSTRAINT [PK_PaymentAccountBankCurrency] PRIMARY KEY CLUSTERED ([PaymentAccountID] ASC, [BankCode] ASC, [CurrencyCode] ASC),
    CONSTRAINT [FK_PaymentAccountBankCurrency_Bank] FOREIGN KEY ([BankCode]) REFERENCES [dbo].[Bank] ([Code]),
    CONSTRAINT [FK_PaymentAccountBankCurrency_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_PaymentAccountBankCurrency_PaymentAccount] FOREIGN KEY ([PaymentAccountID]) REFERENCES [dbo].[PaymentAccount] ([ID])
);

