CREATE TABLE [bonus].[BonusRule] (
    [ID]                INT            IDENTITY (1, 1) NOT NULL,
    [SiteName]          NVARCHAR (50)  NULL,
    [BonusCategoryID]   INT            NULL,
    [Name]              NVARCHAR (100) NULL,
    [VendorAccountName] NVARCHAR (50)  NULL,
    [ExpiryDay]         INT            NULL,
    [DateFrom]          DATETIME       NULL,
    [DateTo]            DATETIME       NULL,
    [CreatedBy]         NVARCHAR (50)  NULL,
    [CreatedDate]       DATETIME       NULL,
    [UpdatedBy]         NVARCHAR (50)  NULL,
    [UpdatedDate]       DATETIME       NULL,
    [Active]            BIT            NULL,
    CONSTRAINT [PK_BonusRule] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_BonusRule_BonusCategory] FOREIGN KEY ([BonusCategoryID]) REFERENCES [bonus].[BonusCategory] ([ID]),
    CONSTRAINT [FK_BonusRule_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name]),
    CONSTRAINT [FK_BonusRule_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name])
);



