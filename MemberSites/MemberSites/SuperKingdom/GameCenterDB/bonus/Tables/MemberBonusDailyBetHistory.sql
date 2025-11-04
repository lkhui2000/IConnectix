CREATE TABLE [bonus].[MemberBonusDailyBetHistory] (
    [DateLabel]          INT           NOT NULL,
    [MemberBonusID]      INT           NOT NULL,
    [Turnover]           MONEY         NULL,
    [NumberOfGamePlayed] INT           NULL,
    [UpdatedDate]        DATETIME      NULL,
    [CreatedDate]        DATETIME      NULL,
    [WinBetCount]        INT           NULL,
    [WinTurnOver]        MONEY         NULL,
    [LoseBetCount]       INT           NULL,
    [LoseTurnOver]       MONEY         NULL,
    [DrawBetCount]       INT           NULL,
    [DrawTurnOver]       MONEY         NULL,
    [VendorAccountName]  NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_MemberBonusBonusDailyBetHistory_pr] PRIMARY KEY CLUSTERED ([DateLabel] ASC, [MemberBonusID] ASC, [VendorAccountName] ASC)
);


GO
CREATE NONCLUSTERED INDEX [PBonusID_readBetAmtBetCnt_idx]
    ON [bonus].[MemberBonusDailyBetHistory]([MemberBonusID] DESC)
    INCLUDE([Turnover], [NumberOfGamePlayed]);

