CREATE TABLE [dbo].[BetHistory] (
    [ID]                   BIGINT        IDENTITY (1, 1) NOT NULL,
    [SiteName]             NVARCHAR (50) NOT NULL,
    [MemberID]             INT           NOT NULL,
    [CurrencyCode]         NVARCHAR (3)  NOT NULL,
    [VendorCode]           NVARCHAR (50) NOT NULL,
    [VendorAccountName]    NVARCHAR (50) NOT NULL,
    [RefID]                NVARCHAR (50) NULL,
    [BetAmount]            MONEY         NULL,
    [WonLoss]              MONEY         NULL,
    [BetHistoryStatusCode] NVARCHAR (50) NULL,
    [BetDate]              DATETIME      NULL,
    [TransactionDate]      DATETIME      NULL,
    [Active]               BIT           NULL,
    [RecordTypeCode]       NVARCHAR (50) NULL,
    [CreatedDate]          DATETIME      NULL,
    [CreatedBy]            NVARCHAR (50) NULL,
    [UpdatedDate]          DATETIME      NULL,
    [UpdatedBy]            NVARCHAR (50) NULL,
    [Version]              ROWVERSION    NULL,
    [DateID]               INT           NULL,
    [MonthID]              INT           NULL,
    CONSTRAINT [PK_BetHistory] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_BetHistory_BetHistoryStatus] FOREIGN KEY ([BetHistoryStatusCode]) REFERENCES [dbo].[BetHistoryStatus] ([Code]),
    CONSTRAINT [FK_BetHistory_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_BetHistory_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_BetHistory_RecordType] FOREIGN KEY ([RecordTypeCode]) REFERENCES [dbo].[RecordType] ([Code]),
    CONSTRAINT [FK_BetHistory_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name]),
    CONSTRAINT [FK_BetHistory_Vendor] FOREIGN KEY ([VendorCode]) REFERENCES [dbo].[Vendor] ([Code]),
    CONSTRAINT [FK_BetHistory_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name])
);



