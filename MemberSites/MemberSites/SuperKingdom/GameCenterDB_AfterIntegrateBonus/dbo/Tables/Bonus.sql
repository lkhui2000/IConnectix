CREATE TABLE [dbo].[Bonus] (
    [ID]           INT             IDENTITY (1, 1) NOT NULL,
    [BonusGroupID] INT             NULL,
    [Name]         NVARCHAR (50)   NULL,
    [Names]        NVARCHAR (MAX)  NULL,
    [TermDetails]  NVARCHAR (MAX)  NULL,
    [DateBegin]    DATETIME        NULL,
    [DateEnd]      DATETIME        NULL,
    [AcceptMin]    MONEY           NULL,
    [AcceptMax]    MONEY           NULL,
    [Active]       BIT             NULL,
    [RateOffer]    DECIMAL (18, 2) NULL,
    [RateTurnover] DECIMAL (18, 2) NULL,
    [MaxOffer]     MONEY           NULL,
    [CreatedDate]  DATETIME        NULL,
    [CreatedBy]    NVARCHAR (50)   NULL,
    [UpdatedDate]  DATETIME        NULL,
    [UpdatedBy]    NVARCHAR (50)   NULL,
    CONSTRAINT [PK_Bonus] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Bonus_BonusGroup] FOREIGN KEY ([BonusGroupID]) REFERENCES [dbo].[BonusGroup] ([ID])
);

