CREATE view [dbo].[PaymentAccountFundInDailySummary]
as 

select 
  d.Date TransactionDate

, d.CurrencyCode
, d.PaymentAccountID
, d.DateID
, d.MonthID

, isnull(i.TotalDoneAmount, 0) TotalDoneAmount
, isnull(i.TotalDoneFee, 0) TotalDoneFee
, isnull(i.TotalDoneRecord, 0) TotalDoneRecord

, isnull(i.TotalApprovedAmount, 0) TotalApprovedAmount
, isnull(i.TotalApprovedFee, 0) TotalApprovedFee
, isnull(i.TotalApprovedRecord, 0) TotalApprovedRecord

, isnull(i.TotalPendingAmount, 0) TotalPendingAmount
, isnull(i.TotalPendingRecord, 0) TotalPendingRecord

, isnull(i.TotalCanceledAmount, 0) TotalCanceledAmount
, isnull(i.TotalCanceledRecord, 0) TotalCanceledRecord

, isnull(i.TotalFailedAmount, 0) TotalFailedAmount
, isnull(i.TotalFailedRecord, 0) TotalFailedRecord

, isnull(i.TotalRejectedAmount, 0) TotalRejectedAmount
, isnull(i.TotalRejectedRecord, 0) TotalRejectedRecord

From 
  (	select 
	  --s.TransactionDate
	  s.DateID
	, s.PaymentAccountID
	, s.CurrencyCode

	, SUM(case when s.PaymentStatusCode = 'Done' then s.TotalAmount else 0 end ) TotalDoneAmount
	, SUM(case when s.PaymentStatusCode = 'Done' then s.TotalFee else 0 end ) TotalDoneFee
	, SUM(case when s.PaymentStatusCode = 'Done' then s.TotalRecord else 0 end ) TotalDoneRecord
	, SUM(case when s.PaymentStatusCode = 'Approved' then s.TotalAmount else 0 end ) TotalApprovedAmount
	, SUM(case when s.PaymentStatusCode = 'Approved' then s.TotalFee else 0 end ) TotalApprovedFee
	, SUM(case when s.PaymentStatusCode = 'Approved' then s.TotalRecord else 0 end ) TotalApprovedRecord

	, SUM(case when s.PaymentStatusCode = 'Pending' then s.TotalAmount else 0 end ) TotalPendingAmount
	, SUM(case when s.PaymentStatusCode = 'Pending' then s.TotalRecord else 0 end ) TotalPendingRecord

	, SUM(case when s.PaymentStatusCode = 'Canceled' then s.TotalAmount else 0 end ) TotalCanceledAmount
	, SUM(case when s.PaymentStatusCode = 'Canceled' then s.TotalRecord else 0 end ) TotalCanceledRecord

	, SUM(case when s.PaymentStatusCode = 'Failed' then s.TotalAmount else 0 end ) TotalFailedAmount
	, SUM(case when s.PaymentStatusCode = 'Failed' then s.TotalRecord else 0 end ) TotalFailedRecord

	, SUM(case when s.PaymentStatusCode = 'Rejected' then s.TotalAmount else 0 end ) TotalRejectedAmount
	, SUM(case when s.PaymentStatusCode = 'Rejected' then s.TotalRecord else 0 end ) TotalRejectedRecord

	from 
	  SitePaymentDaySummaryView(noexpand) s
	where 1=1
	  and s.PaymentTypeCode = 'FundIn'
	Group by  
	  --s.TransactionDate
	  s.DateID
	, s.PaymentAccountID
	, s.CurrencyCode
  ) i
  right outer join (
	select 
      d.ID DateID
    , d.ID/100 MonthID
	, d.Date
	, pac.CurrencyCode CurrencyCode
	, pa.ID PaymentAccountID 
	from 
	  dbo.PaymentAccount pa 
	  inner join dbo.PaymentAccountCurrency pac on pac.PaymentAccountID = pa.ID
	, dim.Date d
	where 1=1
	  and pa.SupportFundIn = 1
	  and d.Date <= DATEADD(minute, pa.TimezoneOffset, Getutcdate())
	  and d.Date >= pa.CreatedDate
  ) d on d.DateID=i.DateID and d.CurrencyCode =i.CurrencyCode and d.PaymentAccountID = i.PaymentAccountID
where 1=1





