CREATE TABLE [dbo].[MemberBonus] (
    [ID]                    INT             IDENTITY (1, 1) NOT NULL,
    [MemberID]              INT             NULL,
    [BonusID]               INT             NULL,
    [AmountApply]           MONEY           NULL,
    [AmountGiven]           MONEY           NULL,
    [MemberBonusStatusCode] NVARCHAR (10)   NULL,
    [RateOffer]             DECIMAL (18, 2) NULL,
    [RateTurnover]          DECIMAL (18, 2) NULL,
    [VendorAccountName]     NVARCHAR (50)   NULL,
    [MemberTransferID]      BIGINT          NULL,
    [CreatedDate]           DATETIME        NULL,
    [CreatedBy]             NVARCHAR (50)   NULL,
    [UpdatedDate]           DATETIME        NULL,
    [UpdatedBy]             NVARCHAR (50)   NULL,
    CONSTRAINT [PK_MemberBonus] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_MemberBonus_Bonus] FOREIGN KEY ([BonusID]) REFERENCES [dbo].[Bonus] ([ID]),
    CONSTRAINT [FK_MemberBonus_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_MemberBonus_MemberBonusStatus] FOREIGN KEY ([MemberBonusStatusCode]) REFERENCES [dbo].[MemberBonusStatus] ([Code]),
    CONSTRAINT [FK_MemberBonus_MemberTransfer] FOREIGN KEY ([MemberTransferID]) REFERENCES [dbo].[MemberTransfer] ([ID]),
    CONSTRAINT [FK_MemberBonus_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name])
);

