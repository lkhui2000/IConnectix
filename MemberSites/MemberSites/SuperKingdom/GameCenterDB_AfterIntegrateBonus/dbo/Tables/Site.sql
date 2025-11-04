CREATE TABLE [dbo].[Site] (
    [Name]                         NVARCHAR (50)  NOT NULL,
    [TimezoneOffset]               INT            NULL,
    [GameVendorAnonmyousURLFormat] NVARCHAR (100) NULL,
    [GameVendorMemberURLFormat]    NVARCHAR (100) NULL,
    [FundOutFrontURLFormat]        NVARCHAR (100) NULL,
    [FundOutBackURLFormat]         NVARCHAR (100) NULL,
    [FundInFrontURLFormat]         NVARCHAR (100) NULL,
    [FundInBackURLFormat]          NVARCHAR (100) NULL,
    [UsingSSL]                     BIT            NULL,
    [GameVendorAccessURLFormat]    NVARCHAR (100) NULL,
    CONSTRAINT [PK_Site] PRIMARY KEY CLUSTERED ([Name] ASC),
    CONSTRAINT [FK_Site_Timezone] FOREIGN KEY ([TimezoneOffset]) REFERENCES [dbo].[Timezone] ([Offset])
);


GO
CREATE TRIGGER [dbo].[TR_Site_SiteVendorAccount_Insert]
   ON  [dbo].[Site]
   AFTER INSERT
AS 
BEGIN


	SET NOCOUNT ON;
	insert into SiteVendorAccount 
	select 
	  i.Name
	, v.Name
	from 
	  inserted i
	, VendorAccount v
	where 1=1
	  and v.VendorCode = 'HOST'

END