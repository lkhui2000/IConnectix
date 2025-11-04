CREATE TABLE [dbo].[PaymentAccountFee] (
    [ID]               INT             IDENTITY (1, 1) NOT NULL,
    [PaymentAccountID] INT             NOT NULL,
    [CurrencyCode]     NVARCHAR (3)    NULL,
    [BankCode]         NVARCHAR (10)   NULL,
    [FeeType]          NVARCHAR (50)   NOT NULL,
    [FeeRate]          DECIMAL (18, 5) NULL,
    [FeeAmount]        MONEY           NULL,
    [AmountMin]        MONEY           NULL,
    [AmountMax]        MONEY           NULL,
    [Active]           BIT             NOT NULL,
    [CreatedDate]      DATETIME        NULL,
    [CreatedBy]        NVARCHAR (50)   NULL,
    [UpdatedDate]      DATETIME        NULL,
    [UpdatedBy]        NVARCHAR (50)   NULL,
    CONSTRAINT [PK_GatewayAccountFee] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_PaymentAccountFee_Bank] FOREIGN KEY ([BankCode]) REFERENCES [dbo].[Bank] ([Code]) NOT FOR REPLICATION,
    CONSTRAINT [FK_PaymentAccountFee_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]) NOT FOR REPLICATION,
    CONSTRAINT [FK_PaymentAccountFee_Fee] FOREIGN KEY ([FeeType]) REFERENCES [dbo].[Fee] ([Type]),
    CONSTRAINT [FK_PaymentAccountFee_PaymentAccount] FOREIGN KEY ([PaymentAccountID]) REFERENCES [dbo].[PaymentAccount] ([ID])
);

