CREATE TABLE [dbo].[VendorAccountTransfer] (
    [ID]                     BIGINT        IDENTITY (1, 1) NOT NULL,
    [MemberID]               INT           NULL,
    [VendorAccountName]      NVARCHAR (50) NULL,
    [TransferDirectionCode]  NVARCHAR (10) NULL,
    [CurrencyCode]           NVARCHAR (3)  NULL,
    [MemberTransferID]       BIGINT        NULL,
    [Amount]                 MONEY         NULL,
    [VendorActionStatusCode] NVARCHAR (10) NULL,
    [CreatedDate]            DATETIME      NULL,
    [CreatedBy]              NVARCHAR (50) NULL,
    [UpdatedDate]            DATETIME      NULL,
    [UpdatedBy]              NVARCHAR (50) NULL,
    CONSTRAINT [PK_VendorAccountTransfer] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_VendorAccountTransfer_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_VendorAccountTransfer_Member] FOREIGN KEY ([MemberID]) REFERENCES [dbo].[Member] ([ID]),
    CONSTRAINT [FK_VendorAccountTransfer_MemberTransfer] FOREIGN KEY ([MemberTransferID]) REFERENCES [dbo].[MemberTransfer] ([ID]),
    CONSTRAINT [FK_VendorAccountTransfer_TransferDirection] FOREIGN KEY ([TransferDirectionCode]) REFERENCES [dbo].[TransferDirection] ([Code]),
    CONSTRAINT [FK_VendorAccountTransfer_VendorAccount] FOREIGN KEY ([VendorAccountName]) REFERENCES [dbo].[VendorAccount] ([Name]),
    CONSTRAINT [FK_VendorAccountTransfer_VendorActionStatus] FOREIGN KEY ([VendorActionStatusCode]) REFERENCES [dbo].[VendorActionStatus] ([Code])
);

