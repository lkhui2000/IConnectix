CREATE TABLE [dum].[Account] (
    [Name]        NVARCHAR (50) NOT NULL,
    [CreatedBy]   NVARCHAR (50) NULL,
    [CreatedDate] DATETIME      NULL,
    [UpdatedBy]   NVARCHAR (50) NULL,
    [UpdatedDate] DATETIME      NULL,
    CONSTRAINT [PK_Account] PRIMARY KEY CLUSTERED ([Name] ASC)
);

