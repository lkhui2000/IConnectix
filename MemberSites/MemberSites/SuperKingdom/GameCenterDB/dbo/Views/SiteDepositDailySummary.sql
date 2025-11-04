CREATE view [dbo].[SiteDepositDailySummary]
as 

select 
  d.Date TransactionDate
, d.SiteName
, d.CurrencyCode
, d.PaymentAccountID
, d.DateID
, d.MonthID
, isnull(i.TotalAmount, 0) TotalAmount
, isnull(i.TotalFee, 0) TotalFee
, isnull(i.TotalRecord, 0) TotalRecord
From 
  (	select 
	  s.SiteName
	--, s.TransactionDate
	, s.PaymentAccountID
	, s.CurrencyCode
	, s.DateID
	, SUM(case when s.PaymentStatusCode in ('Done', 'Approved') then s.TotalAmount else 0 end ) TotalAmount
	, SUM(case when s.PaymentStatusCode in ('Done', 'Approved') then s.TotalFee else 0 end ) TotalFee
	, SUM(case when s.PaymentStatusCode in ('Done', 'Approved') then s.TotalRecord else 0 end ) TotalRecord
	from 
	  SitePaymentDaySummaryView(noexpand) s
	where 1=1
	  and s.PaymentTypeCode = 'FundIn'
	Group by 
	  s.SiteName
	--, s.TransactionDate
	, s.PaymentAccountID
	, s.CurrencyCode
	, s.DateID
  ) i
  right outer join (
	select 
      d.ID DateID
    , d.ID/100 MonthID
	, d.Date
	, s.Name SiteName
	, pac.CurrencyCode CurrencyCode
	, pa.ID PaymentAccountID 
	from 
	  dbo.Site s 
	  inner join dbo.SitePaymentAccount spa on spa.SIteName = s.Name  
	  inner join dbo.PaymentAccount pa on pa.ID = spa.PaymentAccountID
	  inner join dbo.PaymentAccountCurrency pac on pac.PaymentAccountID = pa.ID
	, dim.Date d
	where 1=1
	  and pa.SupportFundIn = 1
	  and d.Date <= DATEADD(minute, pa.TimezoneOffset, Getutcdate())
	  and d.Date >= pa.CreatedDate
  ) d on d.SiteName = i.SiteName and d.DateID=i.DateID and d.CurrencyCode =i.CurrencyCode and d.PaymentAccountID = i.PaymentAccountID
where 1=1


