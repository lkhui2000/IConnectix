CREATE TABLE [bonus].[MemberBonus] (
    [ID]                            BIGINT          IDENTITY (1, 1) NOT NULL,
    [BonusRuleID]                   INT             NOT NULL,
    [MemberID]                      INT             NOT NULL,
    [SiteName]                      NVARCHAR (50)   NULL,
    [BonusStatusID]                 INT             NULL,
    [BonusGiven]                    MONEY           NULL,
    [ApplyAmount]                   MONEY           NULL,
    [TurnoverToMeet]                MONEY           NULL,
    [Remark]                        NVARCHAR (2000) NULL,
    [CurrencyCode]                  NVARCHAR (3)    NULL,
    [MemberBalanceTransactionOutID] BIGINT          NULL,
    [MemberBalanceTransactionInID]  BIGINT          NULL,
    [ExpiredDate]                   DATETIME        NULL,
    [AppliedDate]                   DATETIME        NULL,
    [ApprovedDate]                  DATETIME        NULL,
    [CanceledDate]                  DATETIME        NULL,
    [CreatedDate]                   DATETIME        NULL,
    [CreatedBy]                     NVARCHAR (50)   NULL,
    [UpdatedDate]                   DATETIME        NULL,
    [UpdatedBy]                     NVARCHAR (50)   NULL,
    CONSTRAINT [PK_MemberBonus] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_MemberBonus_BonusRule] FOREIGN KEY ([BonusRuleID]) REFERENCES [bonus].[BonusRule] ([ID]),
    CONSTRAINT [FK_MemberBonus_BonusStatus] FOREIGN KEY ([BonusStatusID]) REFERENCES [bonus].[BonusStatus] ([ID]),
    CONSTRAINT [FK_MemberBonus_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_MemberBonus_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_MemberBonus_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name])
);




GO

CREATE TRIGGER [bonus].[TR_MemberBonus_MemberBalanceTransaction_InsertUpdate] ON  [bonus].[MemberBonus]
      AFTER INSERT,UPDATE
AS 

	SET NOCOUNT ON;

	declare @memberBonusId int = 0 
	declare @newBonusStatusId int = 0 
	declare @oldBonusStatusId int = 0 
	declare @accountDebit nvarchar(50) = ''
	declare @accountCredit nvarchar(50) = ''
	declare @transactioid int = 0

	SELECT 
		@oldBonusStatusId = BonusStatusID 
	FROM 
		deleted;

	select 
		@newBonusStatusId = BonusStatusID
		, @memberBonusId = Id
	from 
		inserted 
	--where 
	--	BonusStatusID In (3,5)

		--insert Table_1
		--select @oldBonusStatusId, @newBonusStatusId

		if(@oldBonusStatusId = @newBonusStatusId)
			return

		--0 new applied - done
		if(@oldBonusStatusId = 0 and @newBonusStatusId = 3)
		begin
			set @accountDebit = 'MEMBER BONUS'
			set @accountCredit= 'BONUS'
		end 

		--1 pending to running
		if(@oldBonusStatusId = 1 and @newBonusStatusId = 3)
		begin
			set @accountDebit = 'MEMBER BONUS'
			set @accountCredit= 'BONUS'
		end

		--3 running to cancel
		if(@oldBonusStatusId = 3 and @newBonusStatusId = 2)
		begin
			set @accountDebit = 'BONUS'
			set @accountCredit = 'MEMBER BONUS'
		end

		--3 running to manual approve
		if(@oldBonusStatusId = 3 and @newBonusStatusId = 4)
		begin

			set @accountDebit = 'MAIN'
			set @accountCredit = 'MEMBER BONUS'
		end

		--3 running to manual expired --prepare for future
		if(@oldBonusStatusId = 3 and @newBonusStatusId =7)
		begin
			set @accountDebit = 'MEMBER BONUS'
			set @accountCredit= 'BONUS'
		end 

		--6 release to approve -done
		if(@oldBonusStatusId = 6 and @newBonusStatusId = 5)
		begin
			set @accountDebit = 'MAIN'
			set @accountCredit = 'MEMBER BONUS'
		end 

		--6 release to manual approve
		if(@oldBonusStatusId = 6 and @newBonusStatusId = 4)
		begin
			set @accountDebit = 'MAIN'
			set @accountCredit = 'MEMBER BONUS'
		end 

		--8 review to running
		if(@oldBonusStatusId = 8 and @newBonusStatusId = 3)
		begin
			set @accountDebit = 'MEMBER BONUS'
			set @accountCredit= 'BONUS'
		end 

		--8 review to manual approve
		if(@oldBonusStatusId = 8 and @newBonusStatusId = 4)
		begin
			set @accountDebit = 'MAIN'
			set @accountCredit = 'MEMBER BONUS'
		end 



		if(@accountDebit = @accountCredit or @accountDebit = '' or @accountCredit = '')
			return
				
		INSERT INTO [dbo].[MemberBalanceTransaction]
			([SiteName]
			,[MemberID]
			,[CurrencyCode]
			,[VendorAccountNameDebit]
			,[VendorAccountNameCredit]
			,[Amount]
			,[RefTableName]
			,[RefID]
			,[TransactionDate]
			,[CarryForward]
			,[CreatedDate]
			,[CreatedBy])
		select 
			i.SiteName
			, i.MemberID
			, i.CurrencyCode
			, @accountDebit
			, @accountCredit
			, i.BonusGiven
			, 'MemberBonus'
			, i.ID
			, ISNULL(i.UpdatedDate, GETUTCDATE())
			, 0
			, i.UpdatedDate
			, i.UpdatedBy
		from 
			inserted i
		where 
			@accountDebit <> ''
			and @accountCredit <> ''

		set @transactioid = Scope_Identity()
		
		if(@oldBonusStatusId != @newBonusStatusId and @newBonusStatusId in (3,5) and (@transactioid is not null or @transactioid <> 0))
		begin 
			update MemberBonus
			set 
				MemberBalanceTransactionInID = case when @newBonusStatusId = 3 then @transactioid else MemberBalanceTransactionInID end
				, MemberBalanceTransactionOutID = case when @newBonusStatusId = 5 then @transactioid else MemberBalanceTransactionOutID end
			where ID = @memberBonusId
				  and @accountDebit <> ''
				  and @accountCredit <> ''
		end
GO


