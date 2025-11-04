CREATE View SitePaymentAccountDailySummaryView
with schemabinding
as
select
  SiteName 
, PaymentAccountID
, PaymentStatusCode
, CurrencyCode
, Cast(TransactionDate as date) TransactionDate
, Sum(isnull(Fee,0)) TotalFee 
, Sum(isnull(Amount,0)) TotalAmount
, Sum(isnull(Amount,0)-isnull(Fee,0)) TotalNetAmount
, COUNT_BIG(*) TotalRecord
from 
  dbo.Payment
Group by
  SiteName
, PaymentAccountID
, PaymentStatusCode
, CurrencyCode
, Cast(TransactionDate as date)



GO
CREATE UNIQUE CLUSTERED INDEX [idx_SitePaymentAccountDailySummaryView]
    ON [dbo].[SitePaymentAccountDailySummaryView]([SiteName] ASC, [PaymentAccountID] ASC, [PaymentStatusCode] ASC, [CurrencyCode] ASC, [TransactionDate] ASC);

