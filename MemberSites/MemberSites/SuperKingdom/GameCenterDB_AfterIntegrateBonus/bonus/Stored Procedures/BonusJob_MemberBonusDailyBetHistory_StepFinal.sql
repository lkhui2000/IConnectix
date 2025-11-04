CREATE proc [bonus].[BonusJob_MemberBonusDailyBetHistory_StepFinal]
as 

	update	GameCenterDB.bonus.JobVersion_MemberBonusDailyBetHistory
	set		UpdatedDate = GETDATE()
			, WorkDone = 1
	where	DBName = 'GameCenterDB' and WorkName = 'BonusJob_MemberBonusDailyBetHistory'



