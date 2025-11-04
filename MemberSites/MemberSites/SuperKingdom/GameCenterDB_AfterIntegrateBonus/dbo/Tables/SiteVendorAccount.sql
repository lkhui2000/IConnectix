CREATE TABLE [dbo].[SiteVendorAccount] (
    [SiteName]          NVARCHAR (50) NOT NULL,
    [VendorAccountName] NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_SiteVendorAccount_1] PRIMARY KEY CLUSTERED ([SiteName] ASC, [VendorAccountName] ASC),
    CONSTRAINT [FK_SiteVendorAccount_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name]),
    CONSTRAINT [FK_SiteVendorAccount_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name])
);


GO
CREATE TRIGGER dbo.TR_SiteVendorAccount_SiteVendorAccountLog_Insert
   ON  dbo.SiteVendorAccount
   AFTER Insert
AS 
BEGIN

	SET NOCOUNT ON;


INSERT INTO [dbo].[SiteVendorAccountLog]
           ([SiteName]
           ,[VendorAccountName]
           ,[StartDate]
           ,[EndDate])

SELECT
  i.[SiteName]
, i.[VendorAccountName]
, cast(DATEADD(minute, isnull(va.TimezoneOffset, 0) + ISNULL(va.FiscalTimeOffset, 0), GETUTCDATE() ) as Date)
, null
From inserted i
  inner join VendorAccount va on va.Name = i.VendorAccountName


END

GO

CREATE TRIGGER [dbo].[TR_SiteVendorAccount_SiteVendorAccountLog_Delete]
   ON  [dbo].[SiteVendorAccount]
   AFTER Delete
AS 
BEGIN

	SET NOCOUNT ON;


--select () from deleted 

declare @siteName nvarchar(50) 
declare @vendorAccountName nvarchar(50)


Declare c Cursor Local For 
select d.SiteName, d.VendorAccountName from deleted d

Open c 
Fetch next from c 
into @siteName, @vendorAccountName

WHILE @@FETCH_STATUS=0
Begin

  Update [dbo].[SiteVendorAccountLog]
  Set [EndDate] = DATEADD(minute, (va.TimezoneOffset + va.FiscalTimeOffset), GETUTCDATE())
  From [dbo].[VendorAccount] va 
  where 1=1
    and va.Name = @vendorAccountName
    and [EndDate] is null
    and [SiteName]=@siteName
	and [VendorAccountName]=@vendorAccountName

	Fetch next from c 
	into @siteName, @vendorAccountName
End

Close c
Deallocate c
      





END
