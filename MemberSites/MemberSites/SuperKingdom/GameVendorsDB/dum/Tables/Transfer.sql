CREATE TABLE [dum].[Transfer] (
    [ID]            BIGINT        IDENTITY (1, 1) NOT NULL,
    [AccountName]   NVARCHAR (50) NULL,
    [SiteName]      NVARCHAR (50) NULL,
    [MemberCode]    NVARCHAR (50) NULL,
    [CurrencyCode]  NVARCHAR (3)  NULL,
    [Amount]        MONEY         NULL,
    [StatusCode]    NVARCHAR (50) NULL,
    [DirectionType] NVARCHAR (50) NULL,
    [RefID]         BIGINT        NULL,
    [CreatedDate]   DATETIME      NULL,
    [CreatedBy]     NVARCHAR (50) NULL,
    [UpdatedDate]   DATETIME      NULL,
    [UpdatedBy]     NVARCHAR (50) NULL,
    CONSTRAINT [PK_Transfer] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Transfer_Direction] FOREIGN KEY ([DirectionType]) REFERENCES [dum].[Direction] ([Type]),
    CONSTRAINT [FK_Transfer_Member1] FOREIGN KEY ([AccountName], [SiteName], [MemberCode]) REFERENCES [dum].[Member] ([AccountName], [SiteName], [MemberCode]),
    CONSTRAINT [FK_Transfer_Status] FOREIGN KEY ([StatusCode]) REFERENCES [dum].[Status] ([Code])
);

