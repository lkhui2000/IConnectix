CREATE Proc [bonus].[ReleasingMemberBonuses]
(
  @memberId int = 0
, @currencyCode nvarchar(100)=''
)
as 
		declare @systemDate datetime
		set @systemDate = getdate()
		
		update bn
		set 	BonusStatusID = 6,
				UpdatedBy = 'System',
				UpdatedDate = @systemDate
		from MemberBonus (nolock) bn
		inner join BonusRule (nolock) bnr on bnr.ID =  bn.BonusRuleID
		inner join BonusTarget (nolock) bnt on bnr.id = bnt.BonusRuleID  and bn.CurrencyCode =  bnt.CurrencyCode
		inner join BonusReleaseType (nolock) bnrt on bnrt.ID = bnt.BonusReleaseTypeID
		left join		
		(
			select 	
				MemberBonusID as ID
				,isnull(sum([Turnover]),0) TurnOver
				,isnull(sum([NumberOfGamePlayed]),0) NumberOfGamePlayed
			from [GameCenterDB].[bonus].[MemberBonusDailyBetHistory] (nolock)
			group by MemberBonusID
		)bet on bet.ID = bn.ID
		where bn.memberId  = @memberId
			and bn.CurrencyCode = @currencyCode
			and BonusStatusID = 3
			and (case BonusReleaseTypeID when 1 then bn.TurnoverToMeet else  bnt.ReleaseValue end) <=  case BonusReleaseTypeID 
																											when 1 then isnull(TurnOver,0) 
																											when 2 then isnull(NumberOfGamePlayed,0) end


