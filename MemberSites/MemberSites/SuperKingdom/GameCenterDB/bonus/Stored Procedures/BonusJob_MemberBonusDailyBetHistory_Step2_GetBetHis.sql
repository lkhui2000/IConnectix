CREATE proc [bonus].[BonusJob_MemberBonusDailyBetHistory_Step2_GetBetHis]
(
	@BetHisTimeStamp timestamp = null,
	@IsManual bit = 0,
	@DateFrom nvarchar(8) = '',
	@DateTo nvarchar(8) = ''
) 
AS
	-- Step 1: Get Member Turnover data and data verdion
	select	CONVERT(nvarchar(8), DATEADD(MINUTE, 480 ,bh.BetDate), 112) DateLabel,
			bm.ID MemberBonusID
	into	#tempBetVersion
	from	GameCenterDB.bonus.MemberBonus bm with (nolock)  
			inner join GameCenterDB.bonus.BonusRule br with (nolock)  on br.ID =  bm.BonusRuleID
			inner join GameCenterDB.bonus.BonusTarget bt with (nolock) on bt.BonusRuleID = br.ID and bt.CurrencyCode = bm.CurrencyCode
			inner join GameCenterDB..BetHistory bh with (nolock) on bh.MemberID = bm.id and bh.VendorAccountName = br.VendorAccountName and bh.Active = 1
	where	bm.BonusStatusID in (3,8)
			and bt.BonusReleaseTypeID in (1, 2)
			and
			(
				(@IsManual = 0 and (@BetHisTimeStamp is not null and bh.Version >= @BetHisTimeStamp))
				or
				(@IsManual = 1 and (CONVERT(nvarchar(8), DATEADD(MINUTE, 480, bh.BetDate), 112) between @DateFrom and @DateTo))
			)
			and bh.BetHistoryStatusCode in ('WIN', 'WON', 'LOSE', 'LOSS')
			and DATEADD(MINUTE, -480, bh.BetDate) between bm.AppliedDate  and getdate()
	group by	
			CONVERT(nvarchar(8), DATEADD(MINUTE,  480 ,bh.BetDate), 112),
			bm.ID

	-- Step 2: Summarize Member Bonus Turnover
	select	
			CONVERT(nvarchar(8), DATEADD(MINUTE,  480 ,bh.BetDate), 112) DateLabel,
			bm.ID MemberBonusID,
			SUM(ISNULL(bh.BetAmount, 0)) betAmount,
			COUNT(ISNULL(bm.memberId,0)) NumberOfGamePlayed,
			COUNT(case when bh.BetHistoryStatusCode = 'WON' or bh.BetHistoryStatusCode='WIN' then bh.BetHistoryStatusCode   end) as WinBetCount,
			sum(isnull((case when bh.BetHistoryStatusCode = 'WON' or bh.BetHistoryStatusCode='WIN' then bh.BetAmount end),0)) as WinTurnOver,
			COUNT(case when bh.BetHistoryStatusCode = 'LOSE' or bh.BetHistoryStatusCode='LOSS' then bh.BetHistoryStatusCode   end) as LoseBetCount,
			sum(isnull((case when bh.BetHistoryStatusCode = 'LOSE' or bh.BetHistoryStatusCode='LOSS' then bh.BetAmount end),0)) as LoseTurnOver,
			br.VendorAccountName
	into	#tempBetHis
	from	GameCenterDB.bonus.MemberBonus bm with(nolock)  
			inner join GameCenterDB.bonus.BonusRule br with(nolock)  on br.ID =  bm.BonusRuleID
			inner join GameCenterDB.bonus.BonusTarget bt with(nolock) on bt.BonusRuleID = br.ID and bt.CurrencyCode = bm.CurrencyCode
			inner join GameCenterDB..BetHistory bh with(nolock) on bh.MemberID = bm.id and bh.VendorAccountName = br.VendorAccountName and bh.Active = 1
			left join #tempBetVersion t on t.DateLabel = CONVERT(nvarchar(8), DATEADD(MINUTE, 480, bh.BetDate), 112) and t.MemberBonusID = bm.ID
	where	bm.BonusStatusID in (3,8)
			and bt.BonusReleaseTypeID in (1, 2)
			and
			(
				(@IsManual = 0 and (@BetHisTimeStamp is not null and bh.Version >= @BetHisTimeStamp))
				or
				(@IsManual = 1 and (CONVERT(nvarchar(8), DATEADD(MINUTE, 480, bh.BetDate), 112) between @DateFrom and @DateTo))
			)
			and bh.BetHistoryStatusCode in ('WIN', 'WON', 'LOSE', 'LOSS')
			and DATEADD(MINUTE, -480, bh.BetDate) between bm.AppliedDate  and getdate()
	group by	bm.ID,
				CONVERT(nvarchar(8), DATEADD(MINUTE, 480, bh.BetDate), 112),
				br.VendorAccountName
				

	merge MemberBonusDailyBetHistory as targetBet
	using (select * from #tempBetHis) 
	as sourceBet on targetBet.DateLabel = sourceBet.DateLabel and targetBet.MemberBonusID = sourceBet.MemberBonusID and targetBet.VendorAccountName = sourceBet.VendorAccountName
	WHEN not MATCHED THEN
		insert 
		(
			[DateLabel]
			,[MemberBonusID]
			,[Turnover]
			,[NumberOfGamePlayed]
			,[UpdatedDate]
			,[CreatedDate]
			,[WinBetCount]
			,[WinTurnOver]
			,[LoseBetCount]
			,[LoseTurnOver]
			,[VendorAccountName]
		)
		values
		(
			sourceBet.DateLabel
			,sourceBet.MemberBonusID
			,sourceBet.betAmount
			,sourceBet.NumberOfGamePlayed
			,GETDATE()
			,GETDATE()
			,sourceBet.WinBetCount
			,sourceBet.WinTurnOver
			,sourceBet.LoseBetCount
			,sourceBet.LoseTurnOver
			,sourceBet.VendorAccountName
		)
		WHEN MATCHED THEN
		update 
		set		
			Turnover = sourceBet.betAmount
			,NumberOfGamePlayed = sourceBet.NumberOfGamePlayed
			,UpdatedDate = GETDATE()
			,WinBetCount= sourceBet.WinBetCount
			,WinTurnOver = sourceBet.WinTurnOver
			,LoseBetCount = sourceBet.LoseBetCount
			,LoseTurnOver = sourceBet.LoseTurnOver;

	
	--PRINT 'Update Outdated Records'
	
	--update	mdbh
	--set		mdbh.Turnover = tb.betAmount,
	--		mdbh.NumberOfGamePlayed = tb.NumberOfGamePlayed,
	--		mdbh.UpdatedDate = GETDATE(),
	--		mdbh.WinBetCount= tb.WinBetCount,
	--		mdbh.WinTurnOver = tb.WinTurnOver,
	--		mdbh.LoseBetCount = tb.LoseBetCount,
	--		mdbh.LoseTurnOver = tb.LoseTurnOver
	--from	#tempBetHis tb
	--		inner join MemberBonusDailyBetHistory mdbh with (nolock) on
	--			mdbh.DateLabel = tb.DateLabel
	--			and mdbh.MemberBonusID = tb.MemberBonusID
	--			and mdbh.VendorAccountName = tb.VendorAccountName
				
	
	---- Insert New Records
	--PRINT 'Insert New Records'
	
	--insert into MemberBonusDailyBetHistory
	--(
	--	[DateLabel]
	--	,[MemberBonusID]
 --     ,[Turnover]
 --     ,[NumberOfGamePlayed]
 --     ,[UpdatedDate]
 --     ,[CreatedDate]
 --     ,[WinBetCount]
 --     ,[WinTurnOver]
 --     ,[LoseBetCount]
 --     ,[LoseTurnOver]
 --     ,[VendorAccountName]
	--)
	--select	tb.DateLabel,
	--		tb.MemberBonusID,
	--		tb.betAmount,
	--		tb.NumberOfGamePlayed,
	--		GETDATE(),
	--		GETDATE(),
	--		tb.WinBetCount,
	--		tb.WinTurnOver,
	--		tb.LoseBetCount,
	--		tb.LoseTurnOver,
	--		tb.VendorAccountName
	--from	#tempBetHis tb
	--		left join MemberBonusDailyBetHistory mdbh with (nolock) on
	--			mdbh.DateLabel = tb.DateLabel
	--			and mdbh.MemberBonusID = tb.MemberBonusID
	--			and mdbh.VendorAccountName = tb.VendorAccountName
	--where	mdbh.DateLabel is null
	
	
	--drop temp table
	drop table #tempBetHis
	drop table #tempBetVersion