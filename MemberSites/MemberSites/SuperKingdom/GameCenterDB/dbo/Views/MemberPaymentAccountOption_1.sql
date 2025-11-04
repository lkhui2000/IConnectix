CREATE view [dbo].[MemberPaymentAccountOption]
as 

select 
  m.ID MemberID
, o.ID SitePaymentAccountOptionID
, o.SiteName
, o.PaymentAccountID
, o.PaymentTypeCode
, o.CurrencyCode
, o.AmountMin
, o.AmountMax
, o.Active
, o.IsDefault 
from 
  SitePaymentAccountOption o
, Member m
where 1=1
  and o.IsDefault = 1
  and o.Active = 1
  and o.SiteName = m.SiteName

Union 

select 
  m.ID MemberID
, o.ID SitePaymentAccountOptionID
, o.SiteName
, o.PaymentAccountID
, o.PaymentTypeCode
, o.CurrencyCode
, o.AmountMin
, o.AmountMax
, o.Active
, o.IsDefault 
from 
  Member m 
  inner join MemberSitePaymentAccountOption mo on m.ID = mo.MemberID 
  inner join SitePaymentAccountOption o on o.ID = mo.SitePaymentAccountOptionID
where 1=1
  and o.IsDefault != 1
  and o.Active = 1
  and o.SiteName = m.SiteName