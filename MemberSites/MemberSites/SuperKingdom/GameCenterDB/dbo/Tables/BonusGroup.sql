CREATE TABLE [dbo].[BonusGroup] (
    [ID]           INT            IDENTITY (1, 1) NOT NULL,
    [Name]         NVARCHAR (50)  NULL,
    [Names]        NVARCHAR (MAX) NULL,
    [CurrencyCode] NVARCHAR (3)   NULL,
    [SiteName]     NVARCHAR (50)  NULL,
    [Active]       NCHAR (10)     NULL,
    [MaxApplyTime] INT            NULL,
    [OnceATime]    BIT            NULL,
    [DateBegin]    DATETIME       NULL,
    [DateEnd]      DATETIME       NULL,
    [CreatedDate]  DATETIME       NULL,
    [CreatedBy]    NVARCHAR (50)  NULL,
    [UpdatedDate]  DATETIME       NULL,
    [UpdatedBy]    NVARCHAR (50)  NULL,
    CONSTRAINT [PK_BonusGroup] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_BonusGroup_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_BonusGroup_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name])
);

