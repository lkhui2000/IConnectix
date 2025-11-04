



CREATE view [bonus].[MemberBonusSummaryInner]
with schemabinding
as

			select 
				  BonusRuleID
				, a.ID MemberBonusID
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
			from bonus.MemberBonus a
			inner join bonus.BonusStatus b on a.BonusStatusID = b.ID
			group by 
				  BonusRuleID
				  , a.ID
				  , CurrencyCode
				  , SiteName