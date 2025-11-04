CREATE TABLE [ibc].[TransferStatus] (
    [StatusID]    INT            NOT NULL,
    [Status]      NVARCHAR (10)  NOT NULL,
    [Description] NVARCHAR (100) NULL,
    CONSTRAINT [PK_TransferStatus] PRIMARY KEY CLUSTERED ([StatusID] ASC)
);

