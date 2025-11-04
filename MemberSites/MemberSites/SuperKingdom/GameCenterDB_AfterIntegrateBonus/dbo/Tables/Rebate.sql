CREATE TABLE [dbo].[Rebate] (
    [ID]                   BIGINT          IDENTITY (1, 1) NOT NULL,
    [SiteName]             NVARCHAR (50)   NOT NULL,
    [MemberID]             INT             NOT NULL,
    [CurrencyCode]         NVARCHAR (3)    NOT NULL,
    [Remarks]              NVARCHAR (MAX)  NULL,
    [RebateTypeCode]       NVARCHAR (50)   NOT NULL,
    [VendorAccountName]    NVARCHAR (50)   NULL,
    [DateFrom]             DATETIME        NULL,
    [DateTo]               DATETIME        NULL,
    [Rate]                 DECIMAL (18, 5) NULL,
    [AmountEligible]       MONEY           NULL,
    [AmountAutoCalculated] MONEY           NULL,
    [AmountGiven]          MONEY           NULL,
    [RebateStatusCode]     NVARCHAR (50)   NOT NULL,
    [CreatedDate]          DATETIME        NULL,
    [CreatedBy]            NVARCHAR (50)   NULL,
    [UpdatedDate]          DATETIME        NULL,
    [UpdatedBy]            NVARCHAR (50)   NULL,
    CONSTRAINT [PK_Rebate] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Rebate_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_Rebate_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_Rebate_RebateStatus] FOREIGN KEY ([RebateStatusCode]) REFERENCES [dbo].[RebateStatus] ([Code]),
    CONSTRAINT [FK_Rebate_RebateType] FOREIGN KEY ([RebateTypeCode]) REFERENCES [dbo].[RebateType] ([Code]),
    CONSTRAINT [FK_Rebate_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name]),
    CONSTRAINT [FK_Rebate_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name])
);


GO
CREATE TRIGGER [dbo].[TR_Rebate_MemberBalanceTransaction_Insert]
   ON  dbo.Rebate
   AFTER Insert
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;



declare @updatedby nvarchar(50)
declare @updatedDate datetime

select 
  @updatedby = i.CreatedBy
, @updatedDate = ISNULL(i.CreatedDate, GETUTCDATE())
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
SELECT [SiteName]
      ,[MemberID]
      ,[CurrencyCode]
	  ,'MAIN'
	  ,'REBATE'
      ,[AmountGiven]
      ,'Rebate'
	  ,[ID]
	  ,@updatedDate
	  ,0
	  ,@updatedDate
      ,@updatedby
  FROM inserted
where 1=1
  and [RebateStatusCode] = 'Approved'


END

GO
CREATE TRIGGER [dbo].[TR_Rebate_MemberBalanceTransaction_Update]
   ON  dbo.Rebate
   AFTER Update
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here




declare @updatedby nvarchar(50)
declare @updatedDate datetime

select 
  @updatedby = i.UpdatedBy
, @updatedDate = i.UpdatedDate
from 
  inserted i


-- Undo previous inserted if previous 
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
SELECT [SiteName]
      ,[MemberID]
      ,[CurrencyCode]
	  ,'REBATE'
	  ,'MAIN'
      ,[AmountGiven]
      ,'Rebate'
	  ,[ID]
	  ,@updatedDate
	  ,0
	  ,@updatedDate
      ,@updatedby
  FROM deleted
where 1=1
  and [RebateStatusCode] = 'Approved'



-- Redo  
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
SELECT [SiteName]
      ,[MemberID]
      ,[CurrencyCode]
	  ,'MAIN'
	  ,'REBATE'
      ,[AmountGiven]
      ,'Rebate'
	  ,[ID]
	  ,@updatedDate
	  ,0
	  ,@updatedDate
      ,@updatedby
  FROM inserted
where 1=1
  and [RebateStatusCode] = 'Approved'


END

GO
Create TRIGGER [dbo].[TR_Rebate_MemberBalanceTransaction_Delete]
   ON  dbo.Rebate
   AFTER Delete
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here




declare @updatedby nvarchar(50)
declare @updatedDate datetime

select 
  @updatedby = i.UpdatedBy
, @updatedDate = i.UpdatedDate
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
SELECT [SiteName]
      ,[MemberID]
      ,[CurrencyCode]
	  ,'REBATE'
	  ,'MAIN'
      ,[AmountGiven]
      ,'Rebate'
	  ,[ID]
	  ,@updatedDate
	  ,0
	  ,@updatedDate
      ,@updatedby
  FROM deleted
where 1=1
  and [RebateStatusCode] = 'Approved'






END
