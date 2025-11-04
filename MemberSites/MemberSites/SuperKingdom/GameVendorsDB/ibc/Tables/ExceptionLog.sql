CREATE TABLE [ibc].[ExceptionLog] (
    [ExceptionID]     INT            IDENTITY (1, 1) NOT NULL,
    [Message]         NVARCHAR (MAX) NULL,
    [CatchedLocation] NVARCHAR (50)  NULL,
    [CreatedDate]     DATETIME       NULL,
    CONSTRAINT [PK_ExceptionLog] PRIMARY KEY CLUSTERED ([ExceptionID] ASC)
);

