CREATE PROCEDURE [bonus].[ShowBonusHistory]    

    @memberId int = 0,
	@currencyCode varchar(3) = '',
	@vendorAccountName varchar(20) = 0,
	@StartDate datetime ='',
	@EndDate datetime = ''
as
		select 
		  bn.ID [BonusRuleID]
		, bnpb.ID [PlayerBonusID]
		, bnpb.BonusGiven [BonusGiven]
		, case when bnpb.AppliedDate is null then bnpb.CreatedDate else bnpb.AppliedDate end [AppliedDate]
		, bnpb.ExpiredDate [ExpiredDate]
		, bnpb.UpdatedDate [UpdatedDate] 
		, bnrt.Name [ReleaseType]
		, VendorAccountName [Account]
		, case bncs.BonusReleaseTypeID 
			when 0 then '-'
				when 1 then convert(nvarchar(20), case when BonusStatusID in (2,3,4,7,8) 
						then (
							case when bnpb.TurnoverToMeet <= isnull(TurnOver,0) 
							then convert(money,bnpb.TurnoverToMeet) 
							else convert(money,isnull(TurnOver,0)) end) 
						when BonusStatusID in (5,6) 
						then convert(money,bnpb.TurnoverToMeet)
						when BonusStatusID = 1 then convert(money,0.00) end ,1) +'/' + convert(nvarchar(20),bnpb.TurnoverToMeet,1)
				when 2 then convert(nvarchar(20), case when BonusStatusID in (2,3,4,7,8) 
						then (
							case when convert(decimal(18),bncs.ReleaseValue) <= isnull(NumberOfGamePlayed,0) 
							then convert(decimal(18),bncs.ReleaseValue) 
							else isnull(NumberOfGamePlayed,0) end) 
						when BonusStatusID in (5,6) 
						then convert(decimal(18),bncs.ReleaseValue) 
						when BonusStatusID = 1 then 0 end ,1) +'/'+ convert(nvarchar(20),convert(decimal(18),bncs.ReleaseValue),1 )
		  end [ReleaseTypeValue]
				, case bnpb.BonusStatusID
			when 6 then convert(bit, 1)
			else convert(bit,0) end
			[IsClaimable]
		, bns.Name [Status]
		, bnpb.BonusStatusID [BonusStatusID]
		 ,bnc.id [BonusCategoryID]
		, case bncs.BonusReleaseTypeID 
			when 0 then 0
			when 1 then bnpb.TurnoverToMeet
			else bncs.ReleaseValue
		  end [ReleaseTValue]
		  , bncs.BonusReleaseTypeID [BonusReleaseTypeID]
	from GameCenterDB.bonus.BonusRule (nolock) bn
	    inner join GameCenterDB.bonus.BonusCategory (nolock) bnc on bn.BonusCategoryID = bnc.id
		inner join GameCenterDB.bonus.BonusTarget (nolock) bncs on bn.id = bncs.BonusRuleID
		inner join GameCenterDB.bonus.MemberBonus (nolock) bnpb on	bn.ID =  bnpb.BonusRuleID and bnpb.CurrencyCode =  bncs.CurrencyCode
		inner join GameCenterDB.bonus.BonusStatus (nolock) bns on bnpb.BonusStatusID = bns.ID
		inner join GameCenterDB.bonus.BonusReleaseType (nolock) bnrt on bnrt.ID = bncs.BonusReleaseTypeID
		left join
		(
			select	
					MemberBonusID as ID
					, ISNULL(SUM(Turnover), 0) Turnover
					, ISNULL(SUM(NumberOfGamePlayed), 0) NumberOfGamePlayed
			from	MemberBonus bn (nolock)
					inner join GameCenterDB.bonus.[MemberBonusDailyBetHistory] bet (nolock) on bet.MemberBonusID = bn.ID
			where	BonusStatusID in (2,3,4,7,8)
			group by MemberBonusID
		)mdbh on bnpb.ID = mdbh.ID
	where 1 = 1 	 
		and	(@memberId = 0 or bnpb.memberId = @memberId)
		and (@CurrencyCode = '' or @CurrencyCode = bnpb.CurrencyCode)
		and ((@StartDate <= Case When bnpb.AppliedDate is null then bnpb.CreatedDate else bnpb.AppliedDate end )
		or (@StartDate <= bnpb.ExpiredDate) OR @StartDate = '')
		and ((@EndDate >= Case When bnpb.AppliedDate is null then bnpb.CreatedDate else bnpb.AppliedDate end )
		or (@EndDate >= bnpb.ExpiredDate)or @EndDate = '')
		and (@vendorAccountName = '' or bn.VendorAccountName = @vendorAccountName)
	Order by case when bnpb.AppliedDate is null then bnpb.CreatedDate else bnpb.AppliedDate end desc


