CREATE PROCEDURE [bonus].[ReportMemberBonusDetail]    
(
	  @bonusId int = 0
	, @memberCode nvarchar(50) = ''
	, @bonusName nvarchar(100) = ''
	, @bonusCategoryId int  = 0 
	, @vendorAccountName nvarchar(50)  = ''
	, @currencyCode nvarchar(3) = ''
	, @siteName nvarchar(50) = ''
	, @bonusstatusID int = 0
	, @dateFrom datetime  = ''
	, @dateTo datetime  = ''
	, @reportType varchar(25) = ''

)
AS     
	select 
		  br.ID ID
		, m.Code [Member Code]
		, br.name [Bonus Name]
		, bm.ID [MemberbonusId]
		, bm.CurrencyCode [Currency]
		, br.VendorAccountName [Vendor Account]
		, bc.name [Bonus Category]
		, br.SiteName [Site Name]
		, isnull(MemberBalanceTransactionInID,'') [Reference In ID]
		, isnull(MemberBalanceTransactionOutID,'') [Reference Out ID]
		, bt.GivingRate [Bonus Giving Rate]
		, case bt.BonusReleaseTypeID when 0 then '-' else brt.Name end [Release Type]
		, case bt.BonusReleaseTypeID when 0 then '-'
										when 1 then convert(nvarchar(20), case when BonusStatusID in (2,3,4,7,8)
												then (
													case when bm.TurnoverToMeet <= isnull(TurnOver,0) 
													then convert(money,bm.TurnoverToMeet) 
													else convert(money,isnull(TurnOver,0)) end) 
												when BonusStatusID in (5,6) 
												then convert(money,bm.TurnoverToMeet)
												when BonusStatusID = 1 then convert(money,0.00) end ,1) +'/' + convert(nvarchar(20),bm.TurnoverToMeet,1)
										when 2 then convert(nvarchar(20), case when BonusStatusID in (2,3,4,7,8) 
												then (
													case when convert(decimal(18),bt.ReleaseValue) <= isnull(NumberOfGamePlayed,0) 
													then convert(decimal(18),bt.ReleaseValue) 
													else isnull(NumberOfGamePlayed,0) end) 
												when BonusStatusID in (5,6) 
												then convert(decimal(18),bt.ReleaseValue) 
												when BonusStatusID = 1 then 0 end ,1) +'/'+ convert(nvarchar(20),convert(decimal(18),bt.ReleaseValue),1 )
										end [Release Type Value]
		, case bt.BonusReleaseTypeID 
							when 1 then convert(nvarchar(20),bm.TurnoverToMeet,1)
							when 2 then convert(nvarchar(20),convert(decimal(18),bt.ReleaseValue),1 )
							end [ReleaseTValue]								
		, bm.ApplyAmount [Apply Amount]
		, bm.BonusGiven [Bonus Given Amount]
		, bs.Name [Status]
		, bm.BonusStatusID [BonusStatusID]
		, bm.CreatedDate [Created Date]
		, bm.AppliedDate 
		, bm.ApprovedDate 
		, bm.CanceledDate 
		, bm.ExpiredDate
		, bt.BonusReleaseTypeID 
		, bm.UpdatedDate
	from BonusRule br with(nolock) 
	inner join BonusCategory bc with(nolock)  on br.BonusCategoryID = bc.id
	inner join BonusTarget bt with(nolock)  on br.id = bt.BonusRuleID
	inner join MemberBonus bm with(nolock)  on	br.ID =  bm.BonusRuleID and bm.CurrencyCode =  bt.CurrencyCode
	inner join BonusStatus bs with(nolock)  on bm.BonusStatusID = bs.ID
	inner join BonusReleaseType brt with(nolock)  on brt.ID = bt.BonusReleaseTypeID
	inner join Member m with(nolock) on m.ID = bm.MemberID
	inner join [Site] s with(nolock) on br.SiteName = s.Name
	left join 
	(
		select  MemberbonusId as ID
				, ISNULL(SUM(Turnover), 0) Turnover
				, ISNULL(SUM(NumberOfGamePlayed), 0) NumberOfGamePlayed
		from	MemberBonus bm with(nolock) 
				inner join MemberBonusDailyBetHistory bet with(nolock) on bet.MemberbonusId = bm.ID
		where	BonusStatusID in (2,3,4,7,8)
		group by MemberbonusId
	)mdbh on bm.ID = mdbh.ID
	where 
			(@bonusId = 0 or br.ID = @bonusId) 	 
		and	(@memberCode = '' or m.Code = @membercode)
		and	(@bonusName = '' or br.Name like '%' + @bonusName + '%')
		and	(@bonusCategoryId = 0 or @bonusCategoryId = br.BonusCategoryID)
		and (@siteName = '' or @siteName = br.siteName)
		and (@vendorAccountName = '' or @vendorAccountName = br.VendorAccountName)
		and (@currencyCode = '' or @currencyCode = bm.CurrencyCode)
		and ((@reportType = '' and ((@dateFrom = '' or @dateFrom <= bm.CreatedDate) 
		and (@dateTo = '' or dateadd(day,1,@dateTo) >= bm.CreatedDate)))
			or (@reportType = 'trun' and ((@dateFrom between br.DateFrom and br.DateTo ) or (@dateTo between br.DateFrom and br.DateTo)))
			or (@reportType = 'else' and (br.CreatedDate between @dateFrom and dateadd(day,1,@dateTo)))
			)
		
		and (@bonusstatusID = 0 or @bonusstatusID = bm.BonusStatusID)
	order by bm.CreatedDate desc

