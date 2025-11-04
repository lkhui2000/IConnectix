CREATE TABLE [ibc].[Currency] (
    [CurrencyID]   INT           NOT NULL,
    [CurrencyCode] NCHAR (3)     NOT NULL,
    [Name]         NVARCHAR (50) NULL,
    CONSTRAINT [PK_Currency] PRIMARY KEY CLUSTERED ([CurrencyID] ASC)
);

