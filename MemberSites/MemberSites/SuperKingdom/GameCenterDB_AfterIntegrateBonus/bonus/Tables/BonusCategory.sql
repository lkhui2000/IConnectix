CREATE TABLE [bonus].[BonusCategory] (
    [ID]     INT           NOT NULL,
    [Name]   VARCHAR (100) NULL,
    [Active] BIT           NULL,
    CONSTRAINT [PK_BonusCategory] PRIMARY KEY CLUSTERED ([ID] ASC)
);

