CREATE PROCEDURE [bonus].[BonusJob_ReleasingMemberBonusbyBatch]	
AS 


	declare @systemDate datetime 
	set @systemDate = GETDATE()
	
	-- Step 1 : Auto update status to release for Member Bonus (1 = Turnover Rate, 2 = Number Of Game Played)
	update  bn
	set 	BonusStatusID = 6,
			UpdatedBy = 'System Job',
			UpdatedDate = @systemDate
	from	GameCenterDB.bonus.MemberBonus bn (nolock)
			inner join GameCenterDB.bonus.BonusRule (nolock) bnr on bnr.ID =  bn.BonusRuleID
			inner join GameCenterDB.bonus.BonusTarget (nolock) bnt on bnr.id = bnt.BonusRuleID  and bn.CurrencyCode =  bnt.CurrencyCode
			inner join 
			(
				select 	
					MemberBonusID as ID
					,isnull(sum([Turnover]),0) BetAmount
					,isnull(sum([NumberOfGamePlayed]),0) BetCount
				from GameCenterDB.bonus.MemberBonusDailyBetHistory with(nolock)
				group by MemberBonusID
			) bet on bet.ID = bn.ID
	where	bn.BonusStatusID = 3
			and bnt.BonusReleaseTypeID in (1,2)
			and (case bnt.BonusReleaseTypeID when 1 then bn.TurnoverToMeet else  bnt.ReleaseValue end) <=  (case bnt.BonusReleaseTypeID 
																											when 1 then isnull(BetAmount,0) 
																											when 2 then isnull(BetCount,0) end)
				


