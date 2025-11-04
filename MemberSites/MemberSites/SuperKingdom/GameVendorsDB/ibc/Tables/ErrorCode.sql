CREATE TABLE [ibc].[ErrorCode] (
    [ErrorCodeID] INT            NOT NULL,
    [Text]        NVARCHAR (10)  NULL,
    [Description] NVARCHAR (100) NULL,
    CONSTRAINT [PK_ErrorCode] PRIMARY KEY CLUSTERED ([ErrorCodeID] ASC)
);

