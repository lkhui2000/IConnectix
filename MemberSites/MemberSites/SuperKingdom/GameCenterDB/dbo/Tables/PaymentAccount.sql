CREATE TABLE [dbo].[PaymentAccount] (
    [ID]                  INT           IDENTITY (1, 1) NOT NULL,
    [Name]                NVARCHAR (50) NULL,
    [Active]              BIT           NULL,
    [PaymentProviderCode] NVARCHAR (50) NULL,
    [TimezoneOffset]      INT           NULL,
    [SupportFundIn]       BIT           NULL,
    [SupportFundOut]      BIT           NULL,
    [CreatedDate]         DATETIME      NULL,
    [CreatedBy]           NVARCHAR (50) NULL,
    [UpdatedDate]         DATETIME      NULL,
    [UpdatedBy]           NVARCHAR (50) NULL,
    CONSTRAINT [PK_PaymentAccount] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_PaymentAccount_PaymentProvider] FOREIGN KEY ([PaymentProviderCode]) REFERENCES [dbo].[PaymentProvider] ([Code]),
    CONSTRAINT [FK_PaymentAccount_Timezone] FOREIGN KEY ([TimezoneOffset]) REFERENCES [dbo].[Timezone] ([Offset])
);



