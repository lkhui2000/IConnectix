CREATE TABLE [dbo].[Adjustment] (
    [ID]                   BIGINT         IDENTITY (1, 1) NOT NULL,
    [SiteName]             NVARCHAR (50)  NOT NULL,
    [MemberID]             INT            NOT NULL,
    [CurrencyCode]         NVARCHAR (3)   NOT NULL,
    [Amount]               MONEY          NOT NULL,
    [AdjustmentStatusCode] NVARCHAR (10)  NOT NULL,
    [Remarks]              NVARCHAR (MAX) NULL,
    [RefTableName]         NVARCHAR (50)  NULL,
    [RefID]                BIGINT         NULL,
    [CreatedDate]          DATETIME       NULL,
    [CreatedBy]            NVARCHAR (50)  NULL,
    [UpdatedDate]          DATETIME       NULL,
    [UpdatedBy]            NVARCHAR (50)  NULL,
    CONSTRAINT [PK_Adjustment] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Adjustment_AdjustmentStatus] FOREIGN KEY ([AdjustmentStatusCode]) REFERENCES [dbo].[AdjustmentStatus] ([Code]),
    CONSTRAINT [FK_Adjustment_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_Adjustment_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_Adjustment_RefTable] FOREIGN KEY ([RefTableName]) REFERENCES [dbo].[RefTable] ([Name]) NOT FOR REPLICATION,
    CONSTRAINT [FK_Adjustment_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name])
);


GO
CREATE TRIGGER [dbo].[TR_Adjustment_MemberBalanceTransaction_Update]
   ON  dbo.Adjustment
   AFTER UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


--declare @lastStatus nvarchar(10)
--select @lastStatus = d.AdjustmentStatusCode from deleted d

declare @reverseCreditAccount nvarchar(50)
declare @reverseDebitAccount nvarchar(50)

declare @creditAccount nvarchar(50)
declare @debitAccount nvarchar(50)

declare @createdDate datetime
declare @createdBy nvarchar(50)


select 
  @debitAccount  = case when i.Amount>0 then 'MAIN' else 'ADJUSTMENT' end
, @creditAccount = case when i.Amount>0 then 'ADJUSTMENT' else 'MAIN' end 
, @createdDate = isnull(i.UpdatedDate, GETUTCDATE())
, @createdBy = i.UpdatedBy
from 
  inserted i


select 
  @reverseDebitAccount  = case when d.Amount<=0 then 'MAIN' else 'ADJUSTMENT' end
, @reverseCreditAccount = case when d.Amount<=0 then 'ADJUSTMENT' else 'MAIN' end 
from 
  deleted d



-- Reverse the previous insert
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
, @reverseDebitAccount
, @reverseCreditAccount
, ABS(i.Amount)
, 'Adjustment'
, i.ID
, @createdDate
, 0
, @createdDate
, @createdBy
 from 
  deleted i
where 1=1
  and i.AdjustmentStatusCode = 'Approved'


-- Re-insert new update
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
, @debitAccount
, @creditAccount
, ABS(i.Amount)
, 'Adjustment'
, i.ID
, @createdDate
, 0
, @createdDate
, @createdBy
 from 
  inserted i
where 1=1
  and i.AdjustmentStatusCode = 'Approved'

END

GO
CREATE TRIGGER [dbo].[TR_Adjustment_MemberBalanceTransaction_Insert]
   ON  dbo.Adjustment
   AFTER INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


declare @creditAccount nvarchar(50)
declare @debitAccount nvarchar(50)
declare @createdDate datetime
declare @createdBy nvarchar(50)


select 
  @debitAccount  = case when i.Amount>0 then 'MAIN' else 'ADJUSTMENT' end
, @creditAccount = case when i.Amount>0 then 'ADJUSTMENT' else 'MAIN' end 
, @createdDate = isnull(i.CreatedDate, GETUTCDATE())
, @createdBy = i.CreatedBy
 from 
  inserted i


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
, @debitAccount
, @creditAccount
, ABS(i.Amount)
, 'Adjustment'
, i.ID
, @createdDate
, 0
, @createdDate
, @createdBy
 from 
  inserted i
where 1=1
  and i.AdjustmentStatusCode = 'Approved'



END

GO
CREATE TRIGGER [dbo].[TR_Adjustment_MemberBalanceTransaction_Delete]
   ON  dbo.Adjustment
   AFTER DELETE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


declare @creditAccount nvarchar(50)
declare @debitAccount nvarchar(50)

declare @createdDate datetime
declare @createdBy nvarchar(50)

select 
  @debitAccount  = case when i.Amount<=0 then 'MAIN' else 'ADJUSTMENT' end
, @creditAccount = case when i.Amount<=0 then 'ADJUSTMENT' else 'MAIN' end 
, @createdDate = GETUTCDATE()
, @createdBy = null
 from 
  deleted i


-- Reverse previous update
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
, @debitAccount
, @creditAccount
, ABS(i.Amount)
, 'Adjustment'
, i.ID
, @createdDate
, 0
, @createdDate
, @createdBy
 from 
  deleted i
where 1=1
  and i.AdjustmentStatusCode = 'Approved'

END
