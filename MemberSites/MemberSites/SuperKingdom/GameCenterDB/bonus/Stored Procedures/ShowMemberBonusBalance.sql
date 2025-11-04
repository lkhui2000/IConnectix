Create  PROCEDURE [bonus].[ShowMemberBonusBalance]   
	 @memberId int = 0,
	 @currencyCode as varchar(3) = ''

as 
	select 
		b.memberId,
		sum(case when  b.BonusStatusID = 6 then b.bonusgiven else 0 end) As BonusGivenRelease,
		sum(case when  b.BonusStatusID != 6 then b.bonusgiven else 0 end) As BonusGivenLock
	from MemberBonus b (nolock)
	where 
		b.BonusStatusID in (3,6)
		and b.memberId = @memberId
		and b.CurrencyCode = @currencycode
	group by 
		memberId