CREATE TABLE [ibc].[TransferDirection] (
    [DirectionID] INT           NOT NULL,
    [Description] NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_TransferDirection] PRIMARY KEY CLUSTERED ([DirectionID] ASC)
);

