CREATE TABLE [p365].[TransferLog] (
    [ID]              BIGINT           IDENTITY (1, 1) NOT NULL,
    [TransferID]      INT              NULL,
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
    CONSTRAINT [PK_TransactionLog] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_TransferLog_Transfer] FOREIGN KEY ([TransferID]) REFERENCES [p365].[Transfer] ([ID])
);


GO
ALTER TABLE [p365].[TransferLog] NOCHECK CONSTRAINT [FK_TransferLog_Transfer];



