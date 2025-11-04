Create view [dbo].[BetHistoryVendorAccountDailySummary]
as




select  
  dim.VendorAccountName
, dim.CurrencyCode
, dim.MonthID MonthID
, dim.DateID DateID
, dim.Date TransactionDate
, isnull(v.BetAmount, 0) BetAmount
, isnull(v.WonLoss, 0) WonLoss
, isnull(v.TotalRecord, 0) TotalRecord
from 
   (

	select 
	  v.VendorAccountName  
	, v.CurrencyCode
	, v.MonthID MonthID
	, v.DateID DateID
	, SUM(v.BetAmount) BetAmount
	, SUM(v.WonLoss) WonLoss
	, SUM(v.TotalRecord) TotalRecord
	from 
	  dbo.BetHistoryDaySummaryView(noexpand) v
	Group by
	  v.VendorAccountName
	, v.CurrencyCode
	, v.MonthID 
	, v.DateID 

   ) v
   full outer join (
   

	select 
      d.ID DateID
    , d.ID/100 MonthID
	, d.Date
	, sc.CurrencyCode CurrencyCode
	, va.Name VendorAccountName
	from 
	  dbo.Site s 
	  inner join dbo.SiteCurrency sc on sc.SiteName = s.Name  
	  inner join dbo.SiteVendorAccount sva on sva.SiteName = s.Name  
	  inner join dbo.VendorAccount va on va.Name = sva.VendorAccountName
	, dim.Date d
	where 1=1
	  and va.IsGameAccount = 1
	  and d.Date <= DATEADD(minute, s.TimezoneOffset, Getutcdate())
	  

   ) dim on dim.DateID = v.DateID
        and dim.MonthID = v.MonthID
		and dim.CurrencyCode = v.CurrencyCode
		and dim.VendorAccountName = v.VendorAccountName


