CREATE TABLE [dbo].[VendorAccountMember] (
    [VendorAccountName] NVARCHAR (50) NOT NULL,
    [MemberID]          INT           NOT NULL,
    CONSTRAINT [PK_VendorAccountMember] PRIMARY KEY CLUSTERED ([VendorAccountName] ASC, [MemberID] ASC),
    CONSTRAINT [FK_VendorAccountMember_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_VendorAccountMember_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name])
);

