CREATE TABLE [ibc].[ErrorLog] (
    [ID]           BIGINT         IDENTITY (1, 1) NOT NULL,
    [Message]      NVARCHAR (500) NULL,
    [Source]       NVARCHAR (500) NULL,
    [Detail]       NVARCHAR (MAX) NULL,
    [RefTableName] NVARCHAR (50)  NULL,
    [RefID]        NVARCHAR (50)  NULL,
    [Application]  NVARCHAR (50)  NULL,
    [LogLevel]     NVARCHAR (20)  NULL,
    [Resolved]     BIT            NULL,
    [Remark]       NVARCHAR (MAX) NULL,
    [CreatedBy]    NVARCHAR (50)  NULL,
    [CreatedDate]  DATETIME       NULL,
    [UpdatedBy]    NVARCHAR (50)  NULL,
    [UpdatedDate]  DATETIME       NULL,
    CONSTRAINT [PK_ErrorLog] PRIMARY KEY CLUSTERED ([ID] ASC)
);

