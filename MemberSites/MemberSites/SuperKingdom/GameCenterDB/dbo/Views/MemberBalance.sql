CREATE view [dbo].[MemberBalance]
  
as 


select 
  va.SiteName SiteName
, m.ID MemberID
, m.CurrencyCode CurrencyCode
, va.VendorAccountName VendorAccountName  
, isnull(mb.Amount, 0) Amount
, isnull(mb.RecordCount, 0) RecordCount
from 
  Member m 
  inner join SiteVendorAccount va on va.SiteName = m.SiteName  
  full outer join MemberBalanceView(noexpand) mb on mb.SiteName = va.SiteName and mb.MemberID = m.ID and mb.VendorAccountName= va.VendorAccountName and mb.CurrencyCode = m.CurrencyCode

/*
SELECT isnull([SiteName], '') SiteName
      ,isnull([MemberID], 0) MemberID
      ,isnull([CurrencyCode], '') CurrencyCode
      ,isnull([VendorAccountName], '') VendorAccountName
      , Amount
      ,[RecordCount]
  FROM [dbo].[MemberBalanceView](noexpand)
  */
