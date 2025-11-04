CREATE TABLE [ibc].[CheckBalance] (
    [CheckBalanceID] BIGINT          IDENTITY (1, 1) NOT NULL,
    [RefID]          BIGINT          NOT NULL,
    [VendorMemberID] NVARCHAR (50)   NOT NULL,
    [Balance]        DECIMAL (12, 2) NULL,
    [Outstanding]    DECIMAL (12, 2) NULL,
    [CurrencyID]     INT             NULL,
    [ErrorCodeID]    INT             NULL,
    [CreatedDate]    DATETIME        NULL,
    [UpdatedDate]    DATETIME        NULL,
    CONSTRAINT [PK_CheckBalance] PRIMARY KEY CLUSTERED ([CheckBalanceID] ASC),
    CONSTRAINT [FK_CheckBalance_Currency] FOREIGN KEY ([CurrencyID]) REFERENCES [ibc].[Currency] ([CurrencyID]),
    CONSTRAINT [FK_CheckBalance_ErrorCode] FOREIGN KEY ([ErrorCodeID]) REFERENCES [ibc].[ErrorCode] ([ErrorCodeID]),
    CONSTRAINT [FK_CheckBalance_Member] FOREIGN KEY ([VendorMemberID]) REFERENCES [ibc].[Member] ([VendorMemberID])
);


GO
ALTER TABLE [ibc].[CheckBalance] NOCHECK CONSTRAINT [FK_CheckBalance_ErrorCode];


GO
ALTER TABLE [ibc].[CheckBalance] NOCHECK CONSTRAINT [FK_CheckBalance_Member];

