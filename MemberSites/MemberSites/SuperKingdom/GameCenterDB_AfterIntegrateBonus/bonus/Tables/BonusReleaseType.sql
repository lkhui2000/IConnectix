CREATE TABLE [bonus].[BonusReleaseType] (
    [ID]     INT          NOT NULL,
    [Name]   VARCHAR (50) NULL,
    [Active] BIT          NULL,
    CONSTRAINT [PK_BonusReleaseType] PRIMARY KEY CLUSTERED ([ID] ASC)
);

