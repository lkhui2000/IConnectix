CREATE PROCEDURE [bonus].[BonusStatusAction]    
	 @bonusStatusID int = 1
 AS 

	select 
		* 
	into #tempBonusStatus
	from 
		bonus.BonusStatus with(nolock)

	declare @rowID int 
	set @rowID = 1

	select 
		@rowID rowID
		, id ActionID
		, name ActionName
	from 
		#tempBonusStatus
	where
		id = @bonusStatusID

	union 

	select
		rowID
		, a.actionid ActionID
		, b.name ActionName
	from(
		select Data actionid ,ROW_NUMBER() over (order by (select 0))+1  rowID
		from dbo.Split(
		(select 
			action
		from 
			#tempBonusStatus
		where
			id = @bonusStatusID
			)
			,',') 
	)a
	inner join #tempBonusStatus (nolock) b on a.actionid=id
	order by rowID



