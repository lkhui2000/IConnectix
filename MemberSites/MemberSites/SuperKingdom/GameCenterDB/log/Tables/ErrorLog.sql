CREATE TABLE [log].[ErrorLog] (
    [ID]           BIGINT         IDENTITY (1, 1) NOT NULL,
    [Message]      NVARCHAR (500) NULL,
    [Detail]       NVARCHAR (MAX) NULL,
    [Source]       NVARCHAR (500) NULL,
    [RefTableName] NVARCHAR (50)  NULL,
    [RefID]        NVARCHAR (50)  NULL,
    [Application]  NVARCHAR (50)  NULL,
    [CreatedDate]  DATETIME       NULL,
    [Resolved]     BIT            NULL,
    [Remark]       NVARCHAR (MAX) NULL,
    [UpdatedDate]  DATETIME       NULL,
    [UpdatedBy]    NVARCHAR (50)  NULL,
    CONSTRAINT [PK_ErrorLog] PRIMARY KEY CLUSTERED ([ID] ASC)
);

