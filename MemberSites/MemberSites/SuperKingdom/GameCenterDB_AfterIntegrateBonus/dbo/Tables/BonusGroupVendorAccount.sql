CREATE TABLE [dbo].[BonusGroupVendorAccount] (
    [BonusGroupID]      INT           NOT NULL,
    [VendorAccountName] NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_BonusGroupVendorAccount] PRIMARY KEY CLUSTERED ([BonusGroupID] ASC, [VendorAccountName] ASC),
    CONSTRAINT [FK_BonusGroupVendorAccount_BonusGroup] FOREIGN KEY ([BonusGroupID]) REFERENCES [dbo].[BonusGroup] ([ID]),
    CONSTRAINT [FK_BonusGroupVendorAccount_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name])
);

