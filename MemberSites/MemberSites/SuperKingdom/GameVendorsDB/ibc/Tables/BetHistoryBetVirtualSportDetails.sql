CREATE TABLE [ibc].[BetHistoryBetVirtualSportDetails] (
    [ID]               BIGINT          IDENTITY (1, 1) NOT NULL,
    [AccountName]      NVARCHAR (50)   NOT NULL,
    [JObject]          NVARCHAR (MAX)  NOT NULL,
    [CreatedDate]      DATETIME        NOT NULL,
    [trans_id]         BIGINT          NOT NULL,
    [vender_member_id] NVARCHAR (50)   NULL,
    [transaction_time] DATETIME        NULL,
    [ticket_status]    NVARCHAR (50)   NULL,
    [winlost_amount]   DECIMAL (12, 2) NULL,
    [after_amount]     DECIMAL (12, 2) NULL,
    [currency]         INT             NULL,
    [winlost_datetime] DATETIME        NULL,
    [version_key]      BIGINT          NULL,
    CONSTRAINT [PK_BetHistoryBetVirtualSportDetails] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Account] FOREIGN KEY ([AccountName]) REFERENCES [ibc].[Account] ([AccountName]),
    CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Currency] FOREIGN KEY ([currency]) REFERENCES [ibc].[Currency] ([CurrencyID]),
    CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Member] FOREIGN KEY ([vender_member_id]) REFERENCES [ibc].[Member] ([VendorMemberID])
);


GO
ALTER TABLE [ibc].[BetHistoryBetVirtualSportDetails] NOCHECK CONSTRAINT [FK_BetHistoryBetVirtualSportDetails_Currency];

