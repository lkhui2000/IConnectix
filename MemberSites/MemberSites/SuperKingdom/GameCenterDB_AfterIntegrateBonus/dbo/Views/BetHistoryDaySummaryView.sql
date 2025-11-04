CREATE view [dbo].[BetHistoryDaySummaryView]
with schemabinding 
as


select 
  b.SiteName
, b.MemberID
, b.CurrencyCode
, b.VendorCode
, b.VendorAccountName
, cast(Convert(nvarchar(6), b.TransactionDate, 112) as int) MonthID
, cast(Convert(nvarchar(8), b.TransactionDate, 112) as int) DateID
, SUM(isnull(b.BetAmount,0)) BetAmount
, SUM(isnull(b.WonLoss,0)) WonLoss  
, COUNT_BIG(*) TotalRecord
from 
  dbo.BetHistory b
where 1=1
  and b.Active = 1
  and b.BetHistoryStatusCode in ('WON', 'LOSS','DRAW' )
Group by 
  b.SiteName
, b.MemberID
, b.CurrencyCode
, b.VendorCode
, b.VendorAccountName
, cast(Convert(nvarchar(6), b.TransactionDate, 112) as int) 
, cast(Convert(nvarchar(8), b.TransactionDate, 112) as int)

GO
CREATE UNIQUE CLUSTERED INDEX [idx_BetHistoryDaySummaryView]
    ON [dbo].[BetHistoryDaySummaryView]([SiteName] ASC, [MemberID] ASC, [CurrencyCode] ASC, [VendorCode] ASC, [VendorAccountName] ASC, [MonthID] ASC, [DateID] ASC) WITH (ALLOW_PAGE_LOCKS = OFF, ALLOW_ROW_LOCKS = OFF);

