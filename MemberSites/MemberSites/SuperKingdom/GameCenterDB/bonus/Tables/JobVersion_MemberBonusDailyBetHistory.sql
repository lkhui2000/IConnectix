CREATE TABLE [bonus].[JobVersion_MemberBonusDailyBetHistory] (
    [DBName]            NVARCHAR (50) NOT NULL,
    [WorkName]          NVARCHAR (50) NOT NULL,
    [LastBetHisVersion] BINARY (8)    NULL,
    [NextBetHisVersion] BINARY (8)    NULL,
    [DateFrom]          NVARCHAR (8)  NULL,
    [DateTo]            NVARCHAR (8)  NULL,
    [IsManual]          BIT           NULL,
    [UpdatedDate]       DATETIME      NULL,
    [WorkDone]          BIT           NULL,
    CONSTRAINT [PK_JobVersion_BonusJob_MemberBonusDailyBetHistory] PRIMARY KEY CLUSTERED ([DBName] ASC, [WorkName] ASC)
);

