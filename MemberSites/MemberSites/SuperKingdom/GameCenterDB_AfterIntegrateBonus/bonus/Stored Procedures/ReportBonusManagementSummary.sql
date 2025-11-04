CREATE PROCEDURE [bonus].[ReportBonusManagementSummary]    
(
	  @bonusname nvarchar(100)  
	, @bonuscategoryID int   
	, @vendorAccountName nvarchar(50) 
	, @currencyCode  nvarchar(3) 
	, @datefrom datetime 
	, @dateto datetime 
	, @groupbyValue nvarchar(20)  
	, @isGroupby bit    
	, @orderbyValue nvarchar(20) 
	, @isAsc bit   
)
AS     

	select *
	from (
		select 
			  case when @isGroupby = 1 and (@groupbyValue <> 'bnid') then '0' else bn.ID end ID
			, case when @isGroupby = 1 and (@groupbyValue <> 'bnid') then '*' else bn.name end [Bonus Name]
			, case when @isGroupby = 1 and (@groupbyValue = 'bnid') then '*'  else  bnpb.CurrencyCode end Currency
			, case when @isGroupby = 1 and (@groupbyValue = 'bntp' or @groupbyValue = 'curr') then '*' else bn.VendorAccountName end [Vendor Account]
			, case when @isGroupby = 1 and (@groupbyValue = 'prod' or @groupbyValue = 'curr') then '*' else bnc.name end [Bonus Category]
			, case when @isGroupby = 1 and (@groupbyValue = 'bnid') and @orderbyValue = 'tRun'  then bn.datefrom  when @isGroupby = 0 then  bn.datefrom  else  '1900-01-01' end [Start Date]
			, case when @isGroupby = 1 and (@groupbyValue = 'bnid') and @orderbyValue = 'tRun'  then bn.dateto when @isGroupby = 0 then  bn.dateto else  '1900-01-01' end [End Date]
			, case when @isGroupby = 1 and (@groupbyValue <> '' or @groupbyValue is not null)  then '0.00' else bncs.minaccept end [Min Amount Apply]
			, Sum(isnull(bnpb.TotalAmountApply,0)) [Total Amount Apply]
			, Sum(isnull(bnpb.TotalPayout,0)) [Total Payout]
			, Sum(isnull(bnpb.TotalApplicant,0)) [Total Applicant]
			, case when @isGroupby = 1 and (@groupbyValue <> '' or @groupbyValue is not null) and @groupbyValue <> 'bnid' then '1900-01-01' else bn.CreatedDate end [Bonus Create Date]
		from BonusRule (nolock) bn
		inner join BonusCategory (nolock) bnc on bn.BonusCategoryID = bnc.id
		left join BonusTarget (nolock) bncs on bn.id = bncs.BonusRuleID
		left join 
		(
			select 
				  BonusRuleID
				, CurrencyCode
				, count(a.MemberID) TotalApplicant
				, sum(BonusGiven) TotalPayout
				, sum(ApplyAmount) TotalAmountApply
			from bonus.MemberBonus (nolock) a
			group by 
				  BonusRuleID
				  , CurrencyCode
		)bnpb on 
			bn.ID =  bnpb.BonusRuleID
			and bnpb.CurrencyCode =  bncs.CurrencyCode
			 
		where 	  
				
			(@bonusname = '' or @bonusname = bn.name)
			and (@groupbyValue = 'bnid' or (@groupbyValue != 'bnid' and bnpb.CurrencyCode != ''))
			and (@bonuscategoryID = 0 or @bonuscategoryID = bn.BonusCategoryID)
			and (@vendorAccountName = '' or @vendorAccountName = bn.VendorAccountName)
			and (@currencyCode = '' or @currencyCode = bncs.CurrencyCode)
			and(
			(
				@orderbyValue = 'tRun' 
				and(
				(@datefrom between bn.DateFrom and bn.DateTo)
				or 
				(@dateto between bn.DateFrom and bn.DateTo)
				or
				(bn.DateFrom between @datefrom and @dateto)
				or 
				(bn.DateTo between @datefrom and @dateto)
				)
			)
			or
			( 
				@orderbyValue <> 'tRun' 
				and(
				(
					@datefrom = '' or @datefrom <= bn.CreatedDate
				) 
				and (
					@dateto = '' or dateadd(day,1,@dateto) >= bn.CreatedDate
					)
				)
			)
			)
		group by
			  case when  @isGroupby = 1 and (@groupbyValue <> 'bnid') then '0' else bn.ID end
			, case when @isGroupby = 1 and (@groupbyValue = 'bnid') then '*'  else  bnpb.CurrencyCode end
			, case when  @isGroupby = 1 and (@groupbyValue = 'bntp' or @groupbyValue = 'curr') then '*' else bn.VendorAccountName end
			, case when  @isGroupby = 1 and (@groupbyValue = 'prod' or @groupbyValue = 'curr') then '*' else bnc.name end
			, case when  @isGroupby = 1 and (@groupbyValue <> 'bnid') then '*' else bn.name end
			, case when @isGroupby = 1 and (@groupbyValue = 'bnid') and @orderbyValue = 'tRun' then bn.datefrom 
				when @isGroupby = 0 then  bn.datefrom   
				else '1900-01-01' end
			, case when @isGroupby = 1 and (@groupbyValue = 'bnid') and @orderbyValue = 'tRun' then bn.dateto 
				when @isGroupby = 0 then  bn.dateto  
				else '1900-01-01' end
			, case when  @isGroupby = 1 and (@groupbyValue <> '' or @groupbyValue is not null) then '0.00' else bncs.minaccept end
			, case when @isGroupby = 1 and (@groupbyValue <> '' or @groupbyValue is not null) and @groupbyValue <> 'bnid' then '1900-01-01' else bn.CreatedDate end
	) summ
		order by 
			  case when @orderbyValue = 'tAma' and @isAsc = 1  then summ.[Total Amount Apply] end asc
			, case when @orderbyValue = 'tPay' and @isAsc = 1 then summ.[Total Payout] end asc
			, case when @orderbyValue = 'tApp' and @isAsc = 1  then summ.[Total Applicant] end asc
			, case when @orderbyValue = 'tAma' and @isAsc = 0  then summ.[Total Amount Apply]  end desc
			, case when @orderbyValue = 'tPay' and @isAsc = 0  then summ.[Total Payout] end desc
			, case when @orderbyValue = 'tApp' and @isAsc = 0  then summ.[Total Applicant] end desc
			, case when @orderbyValue = 'tOrd' and @isAsc = 1  then summ.[Bonus Create Date] end asc
			, case when @orderbyValue = 'tOrd' and @isAsc = 0  then summ.[Bonus Create Date]end desc
			, case when @orderbyValue = 'tRun' and @isAsc = 1  then summ.[Start Date] end asc
			, case when @orderbyValue = 'tRun' and @isAsc = 0  then summ.[Start Date] end desc
