CREATE TABLE [dbo].[MemberBankAccount] (
    [ID]            INT           IDENTITY (1, 1) NOT NULL,
    [MemberID]      INT           NULL,
    [BankCode]      NVARCHAR (10) NULL,
    [CurrencyCode]  NVARCHAR (3)  NULL,
    [AccountName]   NVARCHAR (50) NULL,
    [AccountNumber] NVARCHAR (50) NULL,
    CONSTRAINT [PK_MemberBankAccount] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_MemberBankAccount_Bank] FOREIGN KEY ([BankCode]) REFERENCES [dbo].[Bank] ([Code]),
    CONSTRAINT [FK_MemberBankAccount_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_MemberBankAccount_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID])
);

