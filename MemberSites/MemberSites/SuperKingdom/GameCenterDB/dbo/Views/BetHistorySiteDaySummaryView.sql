CREATE view [dbo].[BetHistorySiteDaySummaryView]
as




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

