CREATE PROCEDURE  [bonus].[ShowMemberAvailableBonuses]
     @memberId int = 0
   , @siteName nvarchar(50) = null
   , @accountName nvarchar(50) = null
   , @currencyCode nvarchar(3) = null
   , @languageCode nvarchar(20) = null
as
	
	Select 
		  bntt.Title 
		  , bntt.[URL] as TermandConditionURL
		  , GivingRate
		  , MaxGiving
		  , MinAccept
		  , bnr.ID  as BonusRuleID
	from  BonusRule bnr with(nolock) 
	inner join BonusTitle bntt with(nolock)  ON bnr.ID = bntt.BonusRuleID 
	inner join BonusTarget bnt with(nolock)  ON bnr.ID = bnt.BonusRuleID 
	left join 
	(
		  SELECT 
				memberId
				, CurrencyCode
				, BonusRuleID
				, COUNT(ISNULL(BonusRuleID,0)) TotalBonusApplied
		  from MemberBonus bn with(nolock) 
		  WHERE memberId = @memberId
		  and BonusStatusID NOT IN (1,2,7)
		  GROUP BY  
				memberId
				, CurrencyCode
				, BonusRuleID
	)tba ON tba.BonusRuleID = bnr.ID and tba.CurrencyCode = bnt.CurrencyCode
	left join 
	(
		  select 
				 CurrencyCode
				, count(isnull(BonusRuleID,0)) AppliedTime
				, VendorAccountName
		  from BonusRule br with(nolock) 
		  inner join MemberBonus bn with(nolock)  on br.ID = bn.BonusRuleID
		   where BonusCategoryID = 2
		   and memberId = @memberId
			and bn.BonusStatusID not in (1,2,7)
		  group by 
				 CurrencyCode
				, VendorAccountName
	)sb on sb.CurrencyCode = bnt.CurrencyCode  and sb.VendorAccountName = bnr.VendorAccountName
	where 
		  getdate() between bnr.Datefrom and bnr.DateTo
		  and bnr.VendorAccountName = @accountName
		  and bntt.LanguageCode = @LanguageCode
		  and bnt.CurrencyCode = @CurrencyCode
		  and bnr.SiteName = @siteName
		  and (BonusCategoryID != 2 OR IsNull(sb.AppliedTime, 0) < 1)
		  and bnr.Active = 1
		  and (ISNULL(TotalBonusApplied ,0) < bnt.ApplyTime)

