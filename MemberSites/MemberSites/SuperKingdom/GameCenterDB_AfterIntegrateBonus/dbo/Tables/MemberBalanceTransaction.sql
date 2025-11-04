CREATE TABLE [dbo].[MemberBalanceTransaction] (
    [ID]                      BIGINT        IDENTITY (1, 1) NOT NULL,
    [SiteName]                NVARCHAR (50) NULL,
    [MemberID]                INT           NULL,
    [CurrencyCode]            NVARCHAR (3)  NULL,
    [VendorAccountNameDebit]  NVARCHAR (50) NULL,
    [VendorAccountNameCredit] NVARCHAR (50) NULL,
    [Amount]                  MONEY         NULL,
    [RefTableName]            NVARCHAR (50) NULL,
    [RefID]                   BIGINT        NULL,
    [TransactionDate]         DATETIME      NULL,
    [CarryForward]            BIT           CONSTRAINT [DF_MemberBalanceTransaction_CarryForward] DEFAULT ((0)) NULL,
    [CreatedDate]             DATETIME      NULL,
    [CreatedBy]               NVARCHAR (50) NULL,
    CONSTRAINT [PK_MemberBalanceTransaction] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_MemberBalanceTransaction_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_MemberBalanceTransaction_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_MemberBalanceTransaction_RefTable] FOREIGN KEY ([RefTableName]) REFERENCES [dbo].[RefTable] ([Name]) NOT FOR REPLICATION,
    CONSTRAINT [FK_MemberBalanceTransaction_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name]),
    CONSTRAINT [FK_MemberBalanceTransaction_VendorAccount] FOREIGN KEY ([VendorAccountNameDebit]) REFERENCES [dbo].[VendorAccount] ([Name]) NOT FOR REPLICATION,
    CONSTRAINT [FK_MemberBalanceTransaction_VendorAccount1] FOREIGN KEY ([VendorAccountNameCredit]) REFERENCES [dbo].[VendorAccount] ([Name]) NOT FOR REPLICATION
);

