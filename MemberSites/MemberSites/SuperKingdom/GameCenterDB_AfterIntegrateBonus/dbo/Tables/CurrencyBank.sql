CREATE TABLE [dbo].[CurrencyBank] (
    [CurrencyCode] NVARCHAR (3)  NOT NULL,
    [BankCode]     NVARCHAR (10) NOT NULL,
    CONSTRAINT [PK_CurrencyBank] PRIMARY KEY CLUSTERED ([CurrencyCode] ASC, [BankCode] ASC),
    CONSTRAINT [FK_CurrencyBank_Bank] FOREIGN KEY ([BankCode]) REFERENCES [dbo].[Bank] ([Code]),
    CONSTRAINT [FK_CurrencyBank_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code])
);

