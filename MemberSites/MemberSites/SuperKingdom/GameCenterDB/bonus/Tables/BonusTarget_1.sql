CREATE TABLE [bonus].[BonusTarget] (
    [BonusRuleID]        INT             NOT NULL,
    [GivingRate]         DECIMAL (18, 2) NULL,
    [MinAccept]          MONEY           CONSTRAINT [DF_bn_BonusTarget_MinAccept] DEFAULT ((1)) NULL,
    [MaxGiving]          MONEY           CONSTRAINT [DF_bn_BonusTarget_MaxGiving] DEFAULT ((5000)) NULL,
    [BonusReleaseTypeID] INT             NULL,
    [ReleaseValue]       DECIMAL (18, 2) NULL,
    [ApplyTime]          INT             NULL,
    [CurrencyCode]       NVARCHAR (3)    NOT NULL,
    CONSTRAINT [PK_BonusTarget] PRIMARY KEY CLUSTERED ([BonusRuleID] ASC, [CurrencyCode] ASC),
    CONSTRAINT [FK_BonusTarget_BonusReleaseType] FOREIGN KEY ([BonusReleaseTypeID]) REFERENCES [bonus].[BonusReleaseType] ([ID]),
    CONSTRAINT [FK_BonusTarget_BonusRule] FOREIGN KEY ([BonusRuleID]) REFERENCES [bonus].[BonusRule] ([ID]),
    CONSTRAINT [FK_BonusTarget_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code])
);

