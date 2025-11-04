CREATE Proc [bonus].[BonusJob_MemberBonusDailyBetHistory_Step2]
as 



	declare @BetHisTimeStamp timestamp
	declare @ErrorMessage nvarchar(max) 
	declare @ErrorSeverity int
	declare @ErrorState int
	declare @IsManual bit
	declare @DateFrom nvarchar(8)
	declare @DateTo nvarchar(8)


	select  @BetHisTimeStamp = LastBetHisVersion,
			@IsManual = IsManual,
			@DateFrom = DateFrom,
			@DateTo = DateTo
	from	GameCenterDB.bonus.JobVersion_BonusJob_MemberBonusDailyBetHistory with(nolock)

	-- perform get BetHistory action
	exec GameCenterDB.bonus.BonusJob_MemberBonusDailyBetHistory_Step2_GetBetHis @BetHisTimeStamp, @IsManual, @DateFrom, @DateTo;


	if @@ERROR <> 0
	begin  
		set @ErrorMessage = 'BonusJob_MemberBonusDailyBetHistory_Step2_GetBetHis : ' + ERROR_MESSAGE()
		set @ErrorSeverity = ERROR_SEVERITY()
		set @ErrorState = ERROR_STATE()
		RAISERROR (@ErrorMessage,@ErrorSeverity,@ErrorState);
	end