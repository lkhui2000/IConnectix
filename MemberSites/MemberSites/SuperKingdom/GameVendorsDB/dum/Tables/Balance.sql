CREATE TABLE [dum].[Balance] (
    [ID]           BIGINT        IDENTITY (1, 1) NOT NULL,
    [AccountName]  NVARCHAR (50) NOT NULL,
    [SiteName]     NVARCHAR (50) NOT NULL,
    [MemberCode]   NVARCHAR (50) NOT NULL,
    [StatusCode]   NVARCHAR (50) NULL,
    [RefID]        BIGINT        NULL,
    [CurrencyCode] NVARCHAR (3)  NULL,
    [Amount]       MONEY         NULL,
    [CreatedDate]  DATETIME      NULL,
    [CreatedBy]    NVARCHAR (50) NULL,
    [UpdateDate]   DATETIME      NULL,
    [UpdateBy]     NVARCHAR (50) NULL,
    CONSTRAINT [PK_Balance_1] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Balance_Member1] FOREIGN KEY ([AccountName], [SiteName], [MemberCode]) REFERENCES [dum].[Member] ([AccountName], [SiteName], [MemberCode]),
    CONSTRAINT [FK_Balance_Status] FOREIGN KEY ([StatusCode]) REFERENCES [dum].[Status] ([Code])
);

