CREATE proc [bonus].[BonusJob_MemberBonusDailyBetHistory_Step1]
as 

declare @BetHisTimeStamp timestamp
select @BetHisTimeStamp = @@DBTS

if exists (select top 1 * from GameCenterDB.bonus.JobVersion_MemberBonusDailyBetHistory withwith (nolock) where DBName = 'GameCenterDB' and WorkName = 'BonusJob_MemberBonusDailyBetHistory' and WorkDone = 1)
begin
	update	GameCenterDB.bonus.JobVersion_MemberBonusDailyBetHistory
	set		LastBetHisVersion = NextBetHisVersion,
			NextBetHisVersion = @BetHisTimeStamp,
			UpdatedDate = getdate(),
			WorkDone = 0
	where	DBName = 'GameCenterDB' and WorkName = 'BonusJob_MemberBonusDailyBetHistory'
end


