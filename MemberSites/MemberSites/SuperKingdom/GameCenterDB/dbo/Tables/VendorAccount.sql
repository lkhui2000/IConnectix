CREATE TABLE [dbo].[VendorAccount] (
    [Name]                 NVARCHAR (50)  NOT NULL,
    [VendorCode]           NVARCHAR (50)  NULL,
    [Active]               BIT            NULL,
    [Remarks]              NVARCHAR (MAX) NULL,
    [SupportWebSite]       BIT            NULL,
    [SupportMobile]        BIT            NULL,
    [IsGameAccount]        BIT            NULL,
    [IsMemberTransferable] BIT            NULL,
    [IsMemberViewable]     BIT            NULL,
    [TimezoneOffset]       INT            NULL,
    [FiscalTimeOffset]     INT            NULL,
    CONSTRAINT [PK_VendorAccount_1] PRIMARY KEY CLUSTERED ([Name] ASC),
    CONSTRAINT [FK_VendorAccount_Timezone] FOREIGN KEY ([TimezoneOffset]) REFERENCES [dbo].[Timezone] ([Offset]),
    CONSTRAINT [FK_VendorAccount_Vendor] FOREIGN KEY ([VendorCode]) REFERENCES [dbo].[Vendor] ([Code])
);


GO
CREATE TRIGGER [dbo].[TR_VendorAccount_SiteVendorAccount_Insert]
   ON  [dbo].[VendorAccount]
   AFTER INSERT
AS 
BEGIN


	SET NOCOUNT ON;
	insert into SiteVendorAccount 
	select 
	  s.Name
	, i.Name
	from 
	  inserted i
	, Site s
	where 1=1
	  and i.VendorCode = 'HOST'

END
