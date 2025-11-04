CREATE TABLE [dbo].[SitePaymentAccount] (
    [SIteName]         NVARCHAR (50) NOT NULL,
    [PaymentAccountID] INT           NOT NULL,
    CONSTRAINT [PK_SitePaymentAccount] PRIMARY KEY CLUSTERED ([SIteName] ASC, [PaymentAccountID] ASC),
    CONSTRAINT [FK_SitePaymentAccount_PaymentAccount] FOREIGN KEY ([PaymentAccountID]) REFERENCES [dbo].[PaymentAccount] ([ID]),
    CONSTRAINT [FK_SitePaymentAccount_Site] FOREIGN KEY ([SIteName]) REFERENCES [dbo].[Site] ([Name])
);

