CREATE TABLE [dbo].[Payment] (
    [ID]                  BIGINT                IDENTITY (1, 1) NOT NULL,
    [SiteName]            NVARCHAR (50)         NULL,
    [PaymentAccountID]    INT                   NULL,
    [MemberID]            INT                   NULL,
    [Amount]              MONEY                 NULL,
    [BankCode]            NVARCHAR (10)         NULL,
    [CurrencyCode]        NVARCHAR (3)          NULL,
    [PaymentTypeCode]     NVARCHAR (10)         NULL,
    [PaymentStatusCode]   NVARCHAR (10)         NULL,
    [Fee]                 MONEY                 NULL,
    [UID]                 UNIQUEIDENTIFIER      NULL,
    [ReturnURLFront]      NVARCHAR (200)        NULL,
    [ReturnURLBack]       NVARCHAR (200)        NULL,
    [MemberBankAccountID] INT                   NULL,
    [TransactionDate]     DATETIME              NULL,
    [ClientIP]            NVARCHAR (50)         NULL,
    [CreatedDate]         DATETIME              NULL,
    [CreatedBy]           NVARCHAR (50)         NULL,
    [UpdatedDate]         DATETIME              NULL,
    [UpdatedBy]           NVARCHAR (50)         NULL,
    [UpdateRemarks]       NVARCHAR (MAX) SPARSE NULL,
    CONSTRAINT [PK_Payment] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Payment_Bank] FOREIGN KEY ([BankCode]) REFERENCES [dbo].[Bank] ([Code]) NOT FOR REPLICATION,
    CONSTRAINT [FK_Payment_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_Payment_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_Payment_MemberBankAccount] FOREIGN KEY ([MemberBankAccountID]) REFERENCES [dbo].[MemberBankAccount] ([ID]) NOT FOR REPLICATION,
    CONSTRAINT [FK_Payment_PaymentAccount] FOREIGN KEY ([PaymentAccountID]) REFERENCES [dbo].[PaymentAccount] ([ID]),
    CONSTRAINT [FK_Payment_PaymentStatus] FOREIGN KEY ([PaymentStatusCode]) REFERENCES [dbo].[PaymentStatus] ([Code]),
    CONSTRAINT [FK_Payment_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name])
);






GO
CREATE TRIGGER [dbo].[TR_Payment_MemberBalanceTransaction_Insert]
   ON  [dbo].[Payment]
   AFTER INSERT
AS 
BEGIN

	SET NOCOUNT ON;

    -- Insert statements for trigger here

-- i.PaymentTypeCode = 'FundIn'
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
, 'MAIN'
, 'MEMBER'
, i.Amount
, 'Payment'
, i.ID
, ISNULL(i.CreatedDate, GETUTCDATE())
, 0
, i.CreatedDate
, i.CreatedBy
 from 
  inserted i
where 1=1
  and i.PaymentStatusCode = 'Done'
  and i.PaymentTypeCode = 'FundIn'


-- i.PaymentTypeCode = 'FundOut'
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
, CASE i.PaymentStatusCode WHEN 'Done' THEN 'MEMBER' WHEN 'Pending' THEN 'WITHDRAWING' ELSE 'MAIN' END  
, CASE i.PaymentStatusCode WHEN 'Done' THEN 'MAIN'   WHEN 'Pending' THEN 'MAIN'        ELSE 'MAIN' END  
, i.Amount
, 'Payment'
, i.ID
, ISNULL(i.CreatedDate, GETUTCDATE())
, 0
, i.CreatedDate
, i.CreatedBy
 from 
  inserted i
where 1=1
  and i.PaymentTypeCode = 'FundOut'
  and i.PaymentStatusCode != 'Failed'


END

GO
CREATE TRIGGER [dbo].[TR_Payment_MemberBalanceTransaction_Update]
   ON  [dbo].[Payment]
   AFTER UPDATE
AS 
BEGIN

	SET NOCOUNT ON;


    -- Insert statements for trigger here

declare @lastStatus nvarchar(50) 
select @lastStatus = PaymentStatusCode  from deleted

-- FundIn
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
, CASE WHEN @lastStatus!='Done' and i.PaymentStatusCode='Done' THEN 'MAIN'   ELSE 'MEMBER' END 
, CASE WHEN @lastStatus!='Done' and i.PaymentStatusCode='Done' THEN 'MEMBER' ELSE 'MAIN' END 
, i.Amount
, 'Payment'
, i.ID
, ISNULL(i.UpdatedDate, GETUTCDATE())
, 0
, i.UpdatedDate
, i.UpdatedBy
 from 
  inserted i
where 1=1
  and i.PaymentStatusCode != @lastStatus
  and 'Done' in (i.PaymentStatusCode, @lastStatus)
  and i.PaymentTypeCode = 'FundIn'



-- FundOut with @lastStatus='Pending'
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
, CASE i.PaymentStatusCode WHEN 'Done' THEN 'MEMBER'      ELSE 'MAIN' END 
, 'WITHDRAWING'
, i.Amount
, 'Payment'
, i.ID
, ISNULL(i.UpdatedDate, GETUTCDATE())
, 0
, i.UpdatedDate
, i.UpdatedBy
 from 
  inserted i
where 1=1
  and i.PaymentStatusCode != @lastStatus
  and @lastStatus = 'Pending'
  and i.PaymentTypeCode = 'FundOut'

-- FundOut with @lastStatus='Failed'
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
, CASE i.PaymentStatusCode WHEN 'Done' THEN 'MEMBER' ELSE 'WITHDRAWING' END 
, 'MAIN'
, i.Amount
, 'Payment'
, i.ID
, ISNULL(i.UpdatedDate, GETUTCDATE())
, 0
, i.UpdatedDate
, i.UpdatedBy
 from 
  inserted i
where 1=1
  and i.PaymentStatusCode != @lastStatus
  and @lastStatus = 'Failed'
  and i.PaymentTypeCode = 'FundOut'  

-- FundOut with @lastStatus='Done'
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
, CASE i.PaymentStatusCode WHEN 'Pending' THEN 'WITHDRAWING' ELSE 'MAIN' END 
, 'MEMBER'
, i.Amount
, 'Payment'
, i.ID
, ISNULL(i.UpdatedDate, GETUTCDATE())
, 0
, i.UpdatedDate
, i.UpdatedBy
 from 
  inserted i
where 1=1
  and i.PaymentStatusCode != @lastStatus
  and @lastStatus = 'Done'
  and i.PaymentTypeCode = 'FundOut'  

END

GO
CREATE TRIGGER [dbo].[TR_Payment_MemberBalanceTransaction_Delete]
   ON  [dbo].[Payment]
   AFTER DELETE
AS 
BEGIN

	SET NOCOUNT ON;


    -- Insert statements for trigger here


-- FundIn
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
, 'MEMBER'
, 'MAIN'
, i.Amount
, 'Payment'
, i.ID
, GETUTCDATE()
, 0
, GETUTCDATE()
, null
 from 
  deleted i
where 1=1
  and i.PaymentTypeCode = 'FundIn'
  and i.PaymentStatusCode='Done'


-- FundOut 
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
, CASE i.PaymentStatusCode WHEN 'Pending' THEN 'MAIN'        WHEN 'Done' THEN 'MAIN'   ELSE 'MAIN' END 
, CASE i.PaymentStatusCode WHEN 'Pending' THEN 'WITHDRAWING' WHEN 'Done' THEN 'MEMBER' ELSE 'MAIN' END 
, i.Amount
, 'Payment'
, i.ID
, GETUTCDATE()
, 0
, GETUTCDATE()
, null
 from 
  deleted i
where 1=1
  and i.PaymentTypeCode = 'FundOut'

END
