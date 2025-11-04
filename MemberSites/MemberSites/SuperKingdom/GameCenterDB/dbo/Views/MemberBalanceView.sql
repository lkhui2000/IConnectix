



CREATE view [dbo].[MemberBalanceView]
with schemabinding  
as 

select 
  t.SiteName
, t.MemberID     
, t.CurrencyCode
, case when e.Name='Debit' then VendorAccountNameDebit else VendorAccountNameCredit end VendorAccountName     
, SUM(case when e.Name='Debit' then isnull(Amount,0) else isnull(Amount,0)*-1 end) Amount
, COUNT_BIG(*) RecordCount
from 
  [dbo].[MemberBalanceTransaction] t
, [dbo].[AccountEntry] e
where 1=1
  and (case when e.Name='Debit' then t.VendorAccountNameDebit  else t.VendorAccountNameCredit end ) is not null
Group by 
  t.SiteName
, t.MemberID     
, t.CurrencyCode
, case when e.Name='Debit' then VendorAccountNameDebit else VendorAccountNameCredit end      




GO
CREATE UNIQUE CLUSTERED INDEX [idx_MemberBalanceView]
    ON [dbo].[MemberBalanceView]([SiteName] ASC, [MemberID] ASC, [CurrencyCode] ASC, [VendorAccountName] ASC);

