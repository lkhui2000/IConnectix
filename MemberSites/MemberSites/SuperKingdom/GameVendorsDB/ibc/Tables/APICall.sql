CREATE TABLE [ibc].[APICall] (
    [CallID]          BIGINT         IDENTITY (1, 1) NOT NULL,
    [MethodCalled]    NVARCHAR (50)  NOT NULL,
    [VendorMemberID]  NVARCHAR (50)  NULL,
    [MessageSent]     NVARCHAR (MAX) NULL,
    [MessageReceived] NVARCHAR (MAX) NULL,
    [ErrorCodeID]     INT            NULL,
    [CreatedDate]     DATETIME       NULL,
    [UpdatedDate]     DATETIME       NULL,
    CONSTRAINT [PK_APICall] PRIMARY KEY CLUSTERED ([CallID] ASC),
    CONSTRAINT [FK_APICall_ErrorCode] FOREIGN KEY ([ErrorCodeID]) REFERENCES [ibc].[ErrorCode] ([ErrorCodeID]),
    CONSTRAINT [FK_APICall_Member] FOREIGN KEY ([VendorMemberID]) REFERENCES [ibc].[Member] ([VendorMemberID])
);


GO
ALTER TABLE [ibc].[APICall] NOCHECK CONSTRAINT [FK_APICall_ErrorCode];


GO
ALTER TABLE [ibc].[APICall] NOCHECK CONSTRAINT [FK_APICall_Member];

