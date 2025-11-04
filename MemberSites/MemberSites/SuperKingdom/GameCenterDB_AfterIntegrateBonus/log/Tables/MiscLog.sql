CREATE TABLE [log].[MiscLog] (
    [ID]           BIGINT         IDENTITY (1, 1) NOT NULL,
    [Message]      NVARCHAR (500) NULL,
    [Detail]       NVARCHAR (MAX) NULL,
    [Source]       NVARCHAR (500) NULL,
    [RefTableName] NVARCHAR (50)  NULL,
    [RefID]        NVARCHAR (50)  NULL,
    [LogLevel]     NVARCHAR (20)  NULL,
    [Application]  NVARCHAR (50)  NULL,
    [Resolved]     BIT            NULL,
    [Remark]       NVARCHAR (MAX) NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_MiscLog_CreatedDate] DEFAULT (getutcdate()) NULL,
    [CreatedBy]    NVARCHAR (50)  NULL,
    [UpdatedDate]  DATETIME       CONSTRAINT [DF_MiscLog_UpdatedDate] DEFAULT (getutcdate()) NULL,
    [UpdatedBy]    NVARCHAR (50)  NULL,
    CONSTRAINT [PK_MiscLog] PRIMARY KEY CLUSTERED ([ID] ASC)
);

