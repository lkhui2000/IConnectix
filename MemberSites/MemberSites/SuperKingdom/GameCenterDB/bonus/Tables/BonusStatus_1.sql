CREATE TABLE [bonus].[BonusStatus] (
    [ID]     INT          NOT NULL,
    [Name]   VARCHAR (25) NULL,
    [Action] VARCHAR (10) NULL,
    [Active] BIT          NULL,
    CONSTRAINT [PK_BonusStatus] PRIMARY KEY CLUSTERED ([ID] ASC)
);

