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
BEGIN

	SET NOCOUNT ON;

	declare @memberBonusId int = 0 
	declare @bonusStatusId int = 0 
	declare @accountDebit nvarchar(50) = null
	declare @accountCredit nvarchar(50) = null

	select 
		@bonusStatusId = BonusStatusID
		, @memberBonusId = Id
	from 
		inserted 
	where 
		BonusStatusID In (3,5)


	if(@bonusStatusId in (3,5))
	begin

		if(@bonusStatusId = 3)
			begin
				set @accountDebit = 'BONUS'
				set @accountCredit = 'MEMBER BONUS'
			end

		if(@bonusStatusId = 5)
			begin
				set @accountDebit = 'MEMBER BONUS'
				set @accountCredit = 'MAIN'
			end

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
			@accountDebit is not null
			and @accountCredit is not null

		--SELECT @@IDENTITY 


		update MemberBonus
		set 
			MemberBalanceTransactionInID = case when @bonusStatusId = 3 then Scope_Identity() else MemberBalanceTransactionInID end
			, MemberBalanceTransactionOutID = case when @bonusStatusId = 5 then Scope_Identity() else MemberBalanceTransactionOutID end
		where ID = @memberBonusId




	end
END
GO
DISABLE TRIGGER [bonus].[TR_MemberBonus_MemberBalanceTransaction_InsertUpdate]
    ON [bonus].[MemberBonus];

