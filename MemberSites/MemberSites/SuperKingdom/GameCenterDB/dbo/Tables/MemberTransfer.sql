CREATE TABLE [dbo].[MemberTransfer] (
    [ID]                       BIGINT        IDENTITY (1, 1) NOT NULL,
    [SiteName]                 NVARCHAR (50) NULL,
    [MemberID]                 INT           NULL,
    [CurrencyCode]             NVARCHAR (3)  NULL,
    [VendorAccountNameFrom]    NVARCHAR (50) NULL,
    [VendorAccountNameTo]      NVARCHAR (50) NULL,
    [Amount]                   MONEY         NULL,
    [MemberTransferStatusCode] NVARCHAR (10) NULL,
    [CreatedDate]              DATETIME      NULL,
    [CreatedBy]                NVARCHAR (50) NULL,
    [UpdatedDate]              DATETIME      NULL,
    [UpdatedBy]                NVARCHAR (50) NULL,
    CONSTRAINT [PK_MemberTransfer] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_MemberTransfer_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_MemberTransfer_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_MemberTransfer_MemberTransferStatus] FOREIGN KEY ([MemberTransferStatusCode]) REFERENCES [dbo].[MemberTransferStatus] ([Code]),
    CONSTRAINT [FK_MemberTransfer_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name]),
    CONSTRAINT [FK_MemberTransfer_VendorAccount] FOREIGN KEY ([VendorAccountNameFrom]) REFERENCES [dbo].[VendorAccount] ([Name]),
    CONSTRAINT [FK_MemberTransfer_VendorAccount1] FOREIGN KEY ([VendorAccountNameTo]) REFERENCES [dbo].[VendorAccount] ([Name])
);


GO


CREATE TRIGGER [dbo].[TR_MemberTransfer_MemberBalanceTransaction_InsertUpdate]
   ON  [dbo].[MemberTransfer]
   AFTER INSERT,UPDATE
AS 
BEGIN


	SET NOCOUNT ON;


Declare @accountCredit nvarchar(50)
Declare @accountDebit nvarchar(50)

select 
  @accountDebit  = isnull(case t.TransferDirectionCode when 'In' then t.VendorAccountName else null end, @accountDebit)
, @accountCredit = isnull(case t.TransferDirectionCode when 'In' then null else t.VendorAccountName end, @accountCredit)
from 
  inserted i 
  inner join VendorAccountTransfer t on t.MemberTransferID = i.ID
  --inner join VendorAccount a on a.Name = t.VendorAccountName
where 1=1
  and t.VendorActionStatusCode = 'Done'
Order by t.ID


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
, i.Amount
, 'MemberTransfer'
, i.ID
, ISNULL(i.UpdatedDate, GETUTCDATE())
, 0
, i.UpdatedDate
, i.UpdatedBy
 from 
  inserted i
where 1=1
  and MemberTransferStatusCode = 'Done' 
  and @accountDebit is not null
  and @accountCredit is not null




--select * from [dbo].[MemberTransferStatus]



  


END
