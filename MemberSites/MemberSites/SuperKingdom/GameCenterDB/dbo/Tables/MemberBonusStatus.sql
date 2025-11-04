CREATE TABLE [dbo].[MemberBonusStatus] (
    [Code]  NVARCHAR (10)  NOT NULL,
    [Name]  NVARCHAR (50)  NULL,
    [Names] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MemberBonusStatus] PRIMARY KEY CLUSTERED ([Code] ASC)
);

