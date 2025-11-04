CREATE PROCEDURE [bonus].[ReportMemberBonusSummary]    
(
	  @bonusId int = 0
	, @memberCode nvarchar(50) = ''
	, @bonusName nvarchar(100) = ''
	, @bonusCategoryId int  = 0 
	, @vendorAccountName nvarchar(50)  = ''
	, @currencyCode nvarchar(3) = ''
	, @siteName nvarchar(50) = ''
	, @dateFrom datetime  = ''
	, @dateTo datetime  = ''
	, @reportType varchar(25) = ''
)
AS     
		declare @memberId int = 0

		if(@memberCode <> '')
		begin
			select @memberId = ID
			from Member with(nolock)
			where  @memberCode = Code
		end

		select 
			  br.ID ID
			, br.name [Bonus Name]
			, bt.CurrencyCode [Currency]
			, br.VendorAccountName [Vendor Account]
			, br.SiteName [Site Name]
			, bc.name  [Bonus Category]
			, br.datefrom [Start Date]
			, br.dateto [End Date]
			, isnull([Pending],0) [Pending]
			, isnull([Canceled],0) [Canceled]
			, isnull([Running],0) [Running]
			, isnull([Release],0) [Release]
			, isnull([Manual Approve],0) [Manual Approve]
			, isnull([Approved],0) [Approved]
			, isnull([Expired],0) [Expired]
			, isnull([Require Review],0) [Require Review]
			, isnull([Total],0) [Total]
		from BonusRule (nolock) br
		inner join BonusCategory (nolock) bc on br.BonusCategoryID = bc.id
		inner join BonusTarget (nolock) bt on br.id = bt.BonusRuleID		
		inner join 
		(
			select 
				  BonusRuleID
				, CurrencyCode
				, SiteName
				, sum(case when BonusStatusID = 1 then 1 else 0 end) [Pending]
				, sum(case when BonusStatusID = 2 then 1 else 0 end) [Canceled]
				, sum(case when BonusStatusID = 3 then 1 else 0 end) [Running]
				, sum(case when BonusStatusID = 4 then 1 else 0 end) [Manual Approve]
				, sum(case when BonusStatusID = 6 then 1 else 0 end) [Release]
				, sum(case when BonusStatusID = 5 then 1 else 0 end) [Approved]
				, sum(case when BonusStatusID = 7 then 1 else 0 end) [Expired]
				, sum(case when BonusStatusID = 8 then 1 else 0 end) [Require Review]
				, count(BonusStatusID) [Total]
			from MemberBonus (nolock) a
			inner join BonusStatus (nolock) b on a.BonusStatusID = b.ID
			where 
				(@memberId = 0 or a.memberId = @memberId)
				and (@currencyCode = '' or @currencyCode = a.CurrencyCode)
				and (@reportType <>'' or @datefrom = '' or @datefrom <= a.CreatedDate) 
			    and (@reportType <>'' or @dateto = '' or dateadd(day,1,@dateto) >= a.CreatedDate)
			group by 
				  BonusRuleID
				  , CurrencyCode
				  , SiteName
		)bnpb on 
			br.ID =  bnpb.BonusRuleID
			and bnpb.CurrencyCode =  bt.CurrencyCode
			and br.SiteName = bnpb.SiteName
		where 
				(@bonusID = 0 or @bonusID  = br.ID)
			and	(@bonuscategoryID = 0 or @bonuscategoryID = br.BonusCategoryID)
			and	(@bonusname = '' or br.Name like '%' + @bonusname + '%')
			and (@siteName = '' or @siteName = br.siteName)
			and (@VendorAccountName = '' or @VendorAccountName = br.VendorAccountName)
			and (@CurrencyCode = '' or @CurrencyCode = bt.CurrencyCode)
			and (@reportType ='' or ((@reportType = 'trun' and (@datefrom  between br.DateFrom and br.DateTo or @dateto between br.DateFrom and br.DateTo)) or (@reportType = 'else' and br.CreatedDate between @datefrom and dateadd(day,1,@dateto))))
		order by br.CreatedDate desc

