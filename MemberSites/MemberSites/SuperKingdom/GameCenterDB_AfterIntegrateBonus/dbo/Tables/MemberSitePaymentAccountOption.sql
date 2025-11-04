CREATE TABLE [dbo].[MemberSitePaymentAccountOption] (
    [MemberID]                   INT NOT NULL,
    [SitePaymentAccountOptionID] INT NOT NULL,
    CONSTRAINT [PK_MemberSitePaymentAccountOption] PRIMARY KEY CLUSTERED ([MemberID] ASC, [SitePaymentAccountOptionID] ASC),
    CONSTRAINT [FK_MemberSitePaymentAccountOption_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_MemberSitePaymentAccountOption_SitePaymentAccountOption] FOREIGN KEY ([SitePaymentAccountOptionID]) REFERENCES [dbo].[SitePaymentAccountOption] ([ID]) ON DELETE CASCADE
);

