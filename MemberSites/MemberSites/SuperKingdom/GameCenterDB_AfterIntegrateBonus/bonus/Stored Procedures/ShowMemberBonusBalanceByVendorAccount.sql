CREATE  PROCEDURE [bonus].[ShowMemberBonusBalanceByVendorAccount]   
	 @memberId int = 0,
	 @currencyCode as varchar(3) = ''

as 

	select 
		mb.memberId
		, VendorAccountName
		, sum( mb.bonusgiven) As BonusBalance
	from bonus.MemberBonus mb with(nolock)
	inner join bonus.BonusRule br with(nolock) on mb.BonusRuleID = br.ID
	where 
		mb.BonusStatusID in (3,6)
		and mb.memberId = @memberId
		and mb.CurrencyCode = @currencyCode
	group by 
		memberId
		, VendorAccountName

	union all

	select 
		mb.memberId
		, 'Total'
		, sum( mb.bonusgiven) As BonusBalance
	from bonus.MemberBonus mb with(nolock)
	inner join bonus.BonusRule br with(nolock) on mb.BonusRuleID = br.ID
	where 
		mb.BonusStatusID in (3,6)
		and mb.memberId = @memberId
		and mb.CurrencyCode = @currencyCode
	group by 
		memberId


