CREATE view [dbo].[SiteMemberSummaryView]
with  schemabinding
as 


select 
  isnull(SiteName, '') SiteName
, SUM(cast(case when active=1 then 1 else 0 end as bigint)) TotalActive
, SUM(cast(case when locked=1 then 1 else 0 end as bigint)) TotalLocked
, COUNT_BIG(*) TotalMember
from 
  dbo.Member
Group by 
  isnull(SiteName, '')
GO
CREATE UNIQUE CLUSTERED INDEX [idx_SiteMemberSummaryView]
    ON [dbo].[SiteMemberSummaryView]([SiteName] ASC);

