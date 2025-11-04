CREATE TABLE [ibc].[Transfer] (
    [TransferID]     BIGINT          IDENTITY (1, 1) NOT NULL,
    [RefID]          BIGINT          NOT NULL,
    [VendorMemberID] NVARCHAR (50)   NOT NULL,
    [Amount]         DECIMAL (12, 2) NOT NULL,
    [DirectionID]    INT             NOT NULL,
    [StatusID]       INT             NULL,
    [ErrorCodeID]    INT             NULL,
    [CreatedDate]    DATETIME        NULL,
    [UpdatedDate]    DATETIME        NULL,
    CONSTRAINT [PK_Transfer] PRIMARY KEY CLUSTERED ([TransferID] ASC),
    CONSTRAINT [FK_Transfer_ErrorCode] FOREIGN KEY ([ErrorCodeID]) REFERENCES [ibc].[ErrorCode] ([ErrorCodeID]),
    CONSTRAINT [FK_Transfer_Member] FOREIGN KEY ([VendorMemberID]) REFERENCES [ibc].[Member] ([VendorMemberID]),
    CONSTRAINT [FK_Transfer_TransferDirection] FOREIGN KEY ([DirectionID]) REFERENCES [ibc].[TransferDirection] ([DirectionID]),
    CONSTRAINT [FK_Transfer_TransferStatus] FOREIGN KEY ([StatusID]) REFERENCES [ibc].[TransferStatus] ([StatusID])
);


GO
ALTER TABLE [ibc].[Transfer] NOCHECK CONSTRAINT [FK_Transfer_ErrorCode];

