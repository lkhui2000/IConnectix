


CREATE view [dbo].[BetHistoryMemberDailySummary]
as


select  
  dim.DateID
, dim.SiteName
, dim.MemberID
, dim.CurrencyCode
, dim.VendorAccountName
, cast(left(cast(dim.DateID as nvarchar), 6) as int) MonthID
, dim.Date TransactionDate
, isnull(v.BetAmount, 0) BetAmount
, isnull(v.WonLoss, 0) WonLoss
, isnull(v.TotalRecord, 0) TotalRecord
from 
   dbo.BetHistoryDaySummaryView(noexpand) v
   full outer join (
	select 
	  d.ID DateID
    , d.Date
	, s.Name SiteName
	, m.ID MemberID
	, m.CurrencyCode CurrencyCode
	, va.Name VendorAccountName
	from 
	  dbo.Member m 
	  inner join dbo.Site s on s.Name = m.SiteName 
	  inner join dbo.SiteVendorAccount sva on sva.SiteName = m.SiteName  
	  inner join dbo.VendorAccount va on va.Name = sva.VendorAccountName
	, dim.Date d
	where 1=1
	  and d.Date >= cast(m.CreatedDate as Date) and d.Date <= cast( DATEADD(minute, s.TimezoneOffset, getutcdate()) as date)
	  and va.IsGameAccount = 1
	  --and m.ID = 1
   ) dim on dim.DateID = v.DateID 
        and dim.SiteName = v.SiteName
		and dim.MemberID = v.MemberID
		and dim.CurrencyCode = v.CurrencyCode
		and dim.VendorAccountName = v.VendorAccountName





