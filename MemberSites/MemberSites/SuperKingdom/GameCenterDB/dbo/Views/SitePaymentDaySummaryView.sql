CREATE view [dbo].[SitePaymentDaySummaryView]
with schemabinding
as 



select 
  p.SiteName
, p.CurrencyCode
, p.PaymentAccountID
, p.PaymentTypeCode
, p.PaymentStatusCode
, Cast(p.TransactionDate as date) TransactionDate
, Convert(nvarchar(8), p.TransactionDate, 112) DateID
, SUM(isnull(Amount,0)) TotalAmount  
, SUM(isnull(Fee,0))  TotalFee
, COUNT_BIG(*) TotalRecord
from 
  dbo.Payment p
  --inner join Site s on s.Name = p.SiteName
Group by 
  p.SiteName
, p.CurrencyCode
, p.PaymentAccountID
--, p.MemberID
, p.PaymentTypeCode
, p.PaymentStatusCode
, Cast(p.TransactionDate as date)
, Convert(nvarchar(8), p.TransactionDate, 112)

GO
CREATE UNIQUE CLUSTERED INDEX [idx_SitePaymentDaySummaryView]
    ON [dbo].[SitePaymentDaySummaryView]([SiteName] ASC, [CurrencyCode] ASC, [PaymentAccountID] ASC, [PaymentTypeCode] ASC, [PaymentStatusCode] ASC, [TransactionDate] ASC, [DateID] ASC);



