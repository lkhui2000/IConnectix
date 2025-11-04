CREATE PROCEDURE [bonus].[ReportMemberBonusInfo]    
(
	  @memberBonusID int
)
AS     
			select 
			m.Code [Membercode]
			, bn.ID [MemberBonusID]
			, bnr.ID [BonusID]
			, bn.CurrencyCode [CurrencyCode]
			, bn.remark Remark
			, bnr.VendorAccountName VendorAccountName
			, bnrt.Name ReleaseValueType
			, case BonusReleaseTypeID when 1 then bn.TurnoverToMeet else  bnt.ReleaseValue end ReleaseValue
			, convert(decimal(18,2),bn.BonusGiven) BonusGiven
			, bns.Name [Status]
			, bn.BonusStatusID [BonusStatusID]
			, bn.CreatedDate [MemberCreatedDate]
			, bn.MemberBalanceTransactionInID [ReferenceInID]
			, bn.MemberBalanceTransactionOutID [ReferenceOutID]
			, bn.ApplyAmount
			, bn.ExpiredDate
			, bnr.DateFrom
			, bnr.DateTo
			, bnr.ExpiryDay
			, bnr.BonusCategoryID
			, bnt.GivingRate
			, bnt.MinAccept
			, bnt.MaxGiving
			, bnt.BonusReleaseTypeID
			, bnt.ApplyTime [targetApplyTime]
			, bn.TurnoverToMeet
			, bn.AppliedDate
			, bn.UpdatedDate
			, bn.ApprovedDate
			, bn.CanceledDate
		into #tempBonus
		from MemberBonus bn with(nolock) 
		inner join BonusStatus bns with(nolock)  on bn.BonusStatusID = bns.ID
		inner join BonusRule bnr with(nolock)  on bnr.ID =  bn.BonusRuleID
		inner join BonusTarget bnt with(nolock)  on bnr.id = bnt.BonusRuleID  and bn.CurrencyCode =  bnt.CurrencyCode
		inner join BonusReleaseType bnrt with(nolock)  on bnrt.ID = bnt.BonusReleaseTypeID
		inner join Member m with(nolock) on m.ID = bn.MemberID
		where
			bn.ID = @memberBonusID
		
	if(exists (select * from #tempBonus where BonusReleaseTypeID in (1,2)))
	begin
		select 
			tb.[Membercode]
			, MemberBonusID
			, [BonusID]
			, CurrencyCode
			, remark
			, VendorAccountName
			, ReleaseValueType
			, ReleaseValue
			, BonusGiven
			, [Status]
			, [BonusStatusID]
			, [MemberCreatedDate]
			, ReferenceOutID
			, ReferenceInID
			, [ReferenceInID]
			, [ReferenceOutID]
			, ApplyAmount
			, ExpiredDate
			, DateFrom
			, DateTo
			, ExpiryDay
			, BonusCategoryID
			, GivingRate
			, MinAccept
			, MaxGiving
			, BonusReleaseTypeID
			, [targetApplyTime]
			, TurnoverToMeet
			, AppliedDate 
			, case BonusReleaseTypeID when 1 then isnull(TurnOver,0)
										when 2 then isnull(NumberOfGamePlayed,0)
										end [liveReleaseValue]
			, ReleaseValueType + ' : ' + case BonusReleaseTypeID 
										when 1 then convert(nvarchar(20), case when BonusStatusID in (2,3,4,7,8)
												then (
													case when TurnoverToMeet <= isnull(TurnOver,0) 
													then convert(money,TurnoverToMeet) 
													else convert(money,isnull(TurnOver,0)) end) 
												when BonusStatusID in (5,6) 
												then convert(money,TurnoverToMeet)
												when BonusStatusID = 1 then convert(money,0.00) end ,1) +'/' + convert(nvarchar(20),TurnoverToMeet,1)
										when 2 then convert(nvarchar(20), case when BonusStatusID in (2,3,4,7,8) 
												then (
													case when convert(decimal(18),ReleaseValue) <= isnull(NumberOfGamePlayed,0) 
													then convert(decimal(18),ReleaseValue) 
													else isnull(NumberOfGamePlayed,0) end) 
												when BonusStatusID in (5,6)  
												then convert(decimal(18),ReleaseValue) 
												when BonusStatusID = 1 then 0 end ,1) +'/'+ convert(nvarchar(20),convert(decimal(18),ReleaseValue),1 )
										end  [combineReleaseValue]
			, ApprovedDate
			, CanceledDate
			, UpdatedDate
		from #tempBonus tb
		left join (
			Select
				MemberBonusID as ID
				,isnull(sum([Turnover]),0) TurnOver
				,isnull(sum([NumberOfGamePlayed]),0) NumberOfGamePlayed
			from MemberBonus bn with(nolock) 
			inner join MemberBonusDailyBetHistory bet with(nolock) on bet.MemberBonusID = bn.ID
			where
				BonusStatusID in (2,3,4,7,8)
			group by
				MemberBonusID
		)mdbh on mdbh.ID = tb.MemberBonusID
	end
	

DROP TABLE #tempBonus

