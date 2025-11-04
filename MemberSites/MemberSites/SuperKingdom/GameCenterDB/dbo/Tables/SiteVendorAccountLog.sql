CREATE TABLE [dbo].[SiteVendorAccountLog] (
    [ID]                INT           IDENTITY (1, 1) NOT NULL,
    [SiteName]          NVARCHAR (50) NULL,
    [VendorAccountName] NVARCHAR (50) NULL,
    [StartDate]         DATE          NULL,
    [EndDate]           DATE          NULL,
    CONSTRAINT [PK_SiteVendorAccountLog] PRIMARY KEY CLUSTERED ([ID] ASC)
);

