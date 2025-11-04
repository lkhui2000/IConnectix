CREATE View [dbo].[SiteMemberSummary]
as 

select 
  SiteName 
, TotalActive
, TotalLocked
, TotalMember
from 
  [dbo].[SiteMemberSummaryView](noexpand)
