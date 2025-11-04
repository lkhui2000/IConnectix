CREATE TABLE [dum].[Member] (
    [AccountName]  NVARCHAR (50)  NOT NULL,
    [SiteName]     NVARCHAR (50)  NOT NULL,
    [MemberCode]   NVARCHAR (50)  NOT NULL,
    [UserName]     NVARCHAR (100) NULL,
    [CurrencyCode] NVARCHAR (3)   NULL,
    [CreatedDate]  DATETIME       NULL,
    [CreatedBy]    NVARCHAR (50)  NULL,
    [UpdatedDate]  DATETIME       NULL,
    [UpdatedBy]    NVARCHAR (50)  NULL,
    CONSTRAINT [PK_Member] PRIMARY KEY CLUSTERED ([AccountName] ASC, [SiteName] ASC, [MemberCode] ASC),
    CONSTRAINT [FK_Member_Account] FOREIGN KEY ([AccountName]) REFERENCES [dum].[Account] ([Name]),
    CONSTRAINT [FK_Member_Site] FOREIGN KEY ([SiteName]) REFERENCES [dum].[Site] ([Name])
);

