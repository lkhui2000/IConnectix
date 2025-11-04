CREATE TABLE [dbo].[SitePaymentAccountOption] (
    [ID]               INT                   IDENTITY (1, 1) NOT NULL,
    [Name]             NVARCHAR (100)        NOT NULL,
    [SiteName]         NVARCHAR (50)         NOT NULL,
    [PaymentAccountID] INT                   NOT NULL,
    [PaymentTypeCode]  NVARCHAR (10)         NOT NULL,
    [CurrencyCode]     NVARCHAR (3)          NULL,
    [AmountMin]        MONEY                 NULL,
    [AmountMax]        MONEY                 NULL,
    [Active]           BIT                   CONSTRAINT [DF_SitePaymentAccountOption_Active] DEFAULT ((1)) NOT NULL,
    [IsDefault]        BIT                   CONSTRAINT [DF_SitePaymentAccountOption_IsDefault] DEFAULT ((0)) NOT NULL,
    [Remark]           NVARCHAR (MAX) SPARSE NULL,
    [CreatedDate]      DATETIME              NULL,
    [CreatedBy]        NVARCHAR (50)         NULL,
    [UpdatedDate]      DATETIME              NULL,
    [UpdatedBy]        NVARCHAR (50)         NULL,
    CONSTRAINT [PK_SitePaymentAccountOption] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_SitePaymentAccountOption_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_SitePaymentAccountOption_PaymentAccount] FOREIGN KEY ([PaymentAccountID]) REFERENCES [dbo].[PaymentAccount] ([ID]),
    CONSTRAINT [FK_SitePaymentAccountOption_PaymentType] FOREIGN KEY ([PaymentTypeCode]) REFERENCES [dbo].[PaymentType] ([Code]),
    CONSTRAINT [FK_SitePaymentAccountOption_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name])
);

