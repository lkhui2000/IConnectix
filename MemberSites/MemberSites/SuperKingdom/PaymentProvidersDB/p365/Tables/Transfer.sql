CREATE TABLE [p365].[Transfer] (
    [ID]              INT              IDENTITY (1, 1) NOT NULL,
    [AccountName]     NVARCHAR (50)    NULL,
    [Amount]          DECIMAL (18)     NULL,
    [CurrencyCode]    NVARCHAR (50)    NULL,
    [CustomerID]      NVARCHAR (50)    NULL,
    [RefID]           NVARCHAR (50)    NULL,
    [EncryptedSign]   NVARCHAR (50)    NULL,
    [TransactionDate] DATETIME         NULL,
    [BackReturnURL]   NVARCHAR (300)   NULL,
    [FrontReturnURL]  NVARCHAR (300)   NULL,
    [UID]             UNIQUEIDENTIFIER NULL,
    [Languague]       NVARCHAR (50)    NULL,
    [BankCode]        NVARCHAR (50)    NULL,
    [Remark]          NVARCHAR (MAX)   NULL,
    [DetailSubmit]    NVARCHAR (MAX)   NULL,
    [ResponseParam]   NVARCHAR (MAX)   NULL,
    [StatusCode]      NVARCHAR (50)    NULL,
    [StatusDesc]      NVARCHAR (50)    NULL,
    [ClientIP]        NVARCHAR (50)    NULL,
    [CreatedDate]     DATETIME         NULL,
    [CreatedBy]       NVARCHAR (50)    NULL,
    [UpdatedDate]     DATETIME         NULL,
    [UpdatedBy]       NVARCHAR (50)    NULL,
    CONSTRAINT [PK_Transaction] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Transaction_Account] FOREIGN KEY ([AccountName]) REFERENCES [p365].[Account] ([Name]),
    CONSTRAINT [FK_Transaction_Bank] FOREIGN KEY ([BankCode]) REFERENCES [p365].[Bank] ([Code]),
    CONSTRAINT [FK_Transaction_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [p365].[Currency] ([Code]),
    CONSTRAINT [FK_Transfer_Status] FOREIGN KEY ([StatusCode]) REFERENCES [p365].[Status] ([Code])
);


GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE TRIGGER [p365].[Transaction_TransactionLog_Update_Delete]
   ON  [p365].[Transfer]
   AFTER UPDATE, DELETE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	INSERT INTO [p365].[TransferLog]
           ([TransferID]
           ,[AccountName]
           ,[Amount]
           ,[CurrencyCode]
           ,[CustomerID]
           ,[RefID]
           ,[EncryptedSign]
           ,[TransactionDate]
           ,[BackReturnURL]
           ,[FrontReturnURL]
           ,[UID]
           ,[Languague]
           ,[BankCode]
           ,[Remark]
           ,[DetailSubmit]
           ,[ResponseParam]
           ,[StatusCode]
           ,[StatusDesc]
           ,[ClientIP]
           ,[CreatedDate]
           ,[CreatedBy]
           ,[UpdatedDate]
           ,[UpdatedBy])

SELECT [ID]
      ,[AccountName]
      ,[Amount]
      ,[CurrencyCode]
      ,[CustomerID]
      ,[RefID]
      ,[EncryptedSign]
      ,[TransactionDate]
      ,[BackReturnURL]
      ,[FrontReturnURL]
      ,[UID]
      ,[Languague]
      ,[BankCode]
      ,[Remark]
      ,[DetailSubmit]
      ,[ResponseParam]
      ,[StatusCode]
      ,[StatusDesc]
      ,[ClientIP]
      ,[CreatedDate]
      ,[CreatedBy]
      ,[UpdatedDate]
      ,[UpdatedBy]

  FROM deleted

    -- Insert statements for trigger here

END

