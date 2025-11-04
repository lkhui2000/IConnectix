CREATE TABLE [p365].[Account] (
    [Name]         NVARCHAR (50)  NOT NULL,
    [MerchantCode] NVARCHAR (50)  NULL,
    [SecurityCode] NVARCHAR (50)  NULL,
    [SubmitURL]    NVARCHAR (300) NULL,
    [CreatedBy]    NVARCHAR (50)  NULL,
    [CreatedDate]  DATETIME       NULL,
    [UpdatedBy]    NVARCHAR (50)  NULL,
    [UpdatedDate]  DATETIME       NULL,
    CONSTRAINT [PK_Account] PRIMARY KEY CLUSTERED ([Name] ASC)
);

