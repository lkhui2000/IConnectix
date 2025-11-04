
CREATE view [dbo].[BetHistorySiteDailySummary]
as




select  
  dim.SiteName
, dim.CurrencyCode
, dim.VendorAccountName
, dim.MonthID MonthID
, dim.DateID DateID
, dim.Date TransactionDate
, isnull(v.BetAmount, 0) BetAmount
, isnull(v.WonLoss, 0) WonLoss
, isnull(v.TotalRecord, 0) TotalRecord
from 
   --dbo.BetHistorySiteDaySummaryView v
   (

	select 
	  v.SiteName
	, v.CurrencyCode
	, v.VendorAccountName
	, v.MonthID MonthID
	, v.DateID DateID
	, SUM(v.BetAmount) BetAmount
	, SUM(v.WonLoss) WonLoss
	, SUM(v.TotalRecord) TotalRecord
	from 
	  dbo.BetHistoryDaySummaryView(noexpand) v
	Group by
	  v.SiteName
	, v.CurrencyCode
	, v.VendorAccountName
	, v.MonthID 
	, v.DateID 

   ) v
   full outer join (
   

	select 
      d.ID DateID
    , d.ID/100 MonthID
	, d.Date
	, s.Name SiteName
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
        and dim.SiteName = v.SiteName
		and dim.CurrencyCode = v.CurrencyCode
		and dim.VendorAccountName = v.VendorAccountName


