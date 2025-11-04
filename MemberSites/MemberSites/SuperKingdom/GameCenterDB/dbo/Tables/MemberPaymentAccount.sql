CREATE TABLE [dbo].[MemberPaymentAccount] (
    [MemberID]         INT NOT NULL,
    [PaymentAccountID] INT NOT NULL,
    CONSTRAINT [PK_MemberPaymentAccount] PRIMARY KEY CLUSTERED ([MemberID] ASC, [PaymentAccountID] ASC),
    CONSTRAINT [FK_MemberPaymentAccount_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_MemberPaymentAccount_PaymentAccount] FOREIGN KEY ([PaymentAccountID]) REFERENCES [dbo].[PaymentAccount] ([ID])
);

