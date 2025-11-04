



CREATE view [bonus].[MemberBonusSummary]
with schemabinding
as

		select 
			  br.ID BonusRuleID
			, bnpb.MemberBonusID
			, br.name [BonusName]
			, bt.CurrencyCode [CurrencyCode]
			, br.VendorAccountName [VendorAccountName]
			, br.SiteName [Site Name]
			, bc.name  [Bonus Category]
			, br.datefrom [Start Date]
			, br.dateto [End Date]
			, isnull([Pending],0) [Pending]
			, isnull([Canceled],0) [Canceled]
			, isnull([Running],0) [Serving]
			, isnull([Release],0) [Release]
			, isnull([Manual Approve],0) [Manual Approve]
			, isnull([Approved],0) [Served]
			, isnull([Expired],0) [Expired]
			, isnull([Require Review],0) [Require Review]
			, isnull([Total],0) [Total]
			, br.DateFrom
			, br.DateTo
		from bonus.BonusRule br
		inner join bonus.BonusCategory bc on br.BonusCategoryID = bc.id
		inner join bonus.BonusTarget bt on br.id = bt.BonusRuleID		
		inner join bonus.MemberBonusSummaryInner bnpb on br.ID =  bnpb.BonusRuleID and bnpb.CurrencyCode =  bt.CurrencyCode and br.SiteName = bnpb.SiteName