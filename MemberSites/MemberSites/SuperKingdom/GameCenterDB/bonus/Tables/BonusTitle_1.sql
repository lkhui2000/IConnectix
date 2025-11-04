CREATE TABLE [bonus].[BonusTitle] (
    [BonusRuleID]  INT            NOT NULL,
    [LanguageCode] NVARCHAR (10)  NOT NULL,
    [Title]        NVARCHAR (100) NULL,
    [URL]          NVARCHAR (300) NULL,
    CONSTRAINT [PK_BonusTitle] PRIMARY KEY CLUSTERED ([BonusRuleID] ASC, [LanguageCode] ASC),
    CONSTRAINT [FK_BonusTitle_BonusRule] FOREIGN KEY ([BonusRuleID]) REFERENCES [bonus].[BonusRule] ([ID]),
    CONSTRAINT [FK_BonusTitle_Language] FOREIGN KEY ([LanguageCode]) REFERENCES [dbo].[Language] ([Code])
);

