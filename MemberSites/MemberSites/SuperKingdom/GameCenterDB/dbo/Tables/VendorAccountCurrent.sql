CREATE TABLE [dbo].[VendorAccountCurrent] (
    [ID]                     BIGINT        IDENTITY (1, 1) NOT NULL,
    [VendorAccountName]      NVARCHAR (50) NULL,
    [MemberID]               INT           NULL,
    [RefID]                  NVARCHAR (50) NULL,
    [CurrencyCode]           NVARCHAR (3)  NULL,
    [BalanceStored]          MONEY         NULL,
    [BalanceLatest]          MONEY         NULL,
    [VendorActionStatusCode] NVARCHAR (10) NULL,
    [CreatedDate]            DATETIME      NULL,
    [CreatedBy]              NVARCHAR (50) NULL,
    [UpdatedDate]            DATETIME      NULL,
    [UpdatedBy]              NVARCHAR (50) NULL,
    CONSTRAINT [PK_VendorAccountCurrent] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_VendorAccountCurrent_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_VendorAccountCurrent_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_VendorAccountCurrent_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name]),
    CONSTRAINT [FK_VendorAccountCurrent_VendorActionStatus] FOREIGN KEY ([VendorActionStatusCode]) REFERENCES [dbo].[VendorActionStatus] ([Code])
);


GO
CREATE TRIGGER [dbo].[TR_VendorAccountCurrent_MemberBalanceTransaction_Insert]
   ON  [dbo].[VendorAccountCurrent]
   AFTER INSERT
AS 
BEGIN
	SET NOCOUNT ON;





-- Insert new Update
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
  m.SiteName
, i.MemberID
, i.CurrencyCode
, case when i.BalanceLatest - i.BalanceStored > 0 then i.VendorAccountName else 'WONORLOSE' end 
, case when i.BalanceLatest - i.BalanceStored > 0 then 'WONORLOSE' else i.VendorAccountName end 
, ABS(i.BalanceLatest - i.BalanceStored)
, 'VendorAccountCurrent'
, i.ID
, ISNULL(i.UpdatedDate, GETUTCDATE())
, 0
, ISNULL(i.UpdatedDate, GETUTCDATE())
, i.UpdatedBy
from 
  inserted i
  --inner join [dbo].[VendorAccount] a on a.ID = i.VendorAccountID
  inner join [dbo].[Member] m on m.ID = i.MemberID
where 1=1
  and i.VendorActionStatusCode = 'Done'
  and i.BalanceLatest - i.BalanceStored != 0
  













END

GO
CREATE TRIGGER [dbo].[TR_VendorAccountCurrent_MemberBalanceTransaction_Update]
   ON  [dbo].[VendorAccountCurrent]
   AFTER UPDATE
AS 
BEGIN
	SET NOCOUNT ON;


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
  m.SiteName
, d.MemberID
, d.CurrencyCode
, case when d.BalanceLatest - d.BalanceStored > 0 then 'WONORLOSE' else d.VendorAccountName end 
, case when d.BalanceLatest - d.BalanceStored > 0 then d.VendorAccountName else 'WONORLOSE' end 
, ABS(d.BalanceLatest - d.BalanceStored)
, 'VendorAccountCurrent'
, d.ID
, GETUTCDATE()
, 0
, GETUTCDATE()
, null
from 
  deleted d
  --inner join [dbo].[VendorAccount] a on a.ID = d.VendorAccountID
  inner join [dbo].[Member] m on m.ID = d.MemberID
where 1=1
  and d.VendorActionStatusCode = 'Done'
  and d.BalanceLatest - d.BalanceStored != 0



-- Insert new Update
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
  m.SiteName
, i.MemberID
, i.CurrencyCode
, case when i.BalanceLatest - i.BalanceStored > 0 then i.VendorAccountName else 'WONORLOSE' end 
, case when i.BalanceLatest - i.BalanceStored > 0 then 'WONORLOSE' else i.VendorAccountName end 
, ABS(i.BalanceLatest - i.BalanceStored)
, 'VendorAccountCurrent'
, i.ID
, ISNULL(i.UpdatedDate, GETUTCDATE())
, 0
, ISNULL(i.UpdatedDate, GETUTCDATE())
, i.UpdatedBy
from 
  inserted i
  --inner join [dbo].[VendorAccount] a on a.ID = i.VendorAccountID
  inner join [dbo].[Member] m on m.ID = i.MemberID
where 1=1
  and i.VendorActionStatusCode = 'Done'
  and i.BalanceLatest - i.BalanceStored != 0
  












END

GO
CREATE TRIGGER [dbo].[TR_VendorAccountCurrent_MemberBalanceTransaction_Delete]
   ON  [dbo].[VendorAccountCurrent]
   AFTER DELETE
AS 
BEGIN
	SET NOCOUNT ON;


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
  m.SiteName
, d.MemberID
, d.CurrencyCode
, case when d.BalanceLatest - d.BalanceStored > 0 then 'WONORLOSE' else d.VendorAccountName end 
, case when d.BalanceLatest - d.BalanceStored > 0 then d.VendorAccountName else 'WONORLOSE' end 
, ABS(d.BalanceLatest - d.BalanceStored)
, 'VendorAccountCurrent'
, d.ID
, GETUTCDATE()
, 0
, GETUTCDATE()
, null
from 
  deleted d
  --inner join [dbo].[VendorAccount] a on a.ID = d.VendorAccountID
  inner join [dbo].[Member] m on m.ID = d.MemberID
where 1=1
  and d.VendorActionStatusCode = 'Done'
  and d.BalanceLatest - d.BalanceStored != 0
















END
