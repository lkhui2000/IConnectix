CREATE TABLE [dbo].[SiteCurrency] (
    [SiteName]     NVARCHAR (50) NOT NULL,
    [CurrencyCode] NVARCHAR (3)  NOT NULL,
    CONSTRAINT [PK_SiteCurrency] PRIMARY KEY CLUSTERED ([SiteName] ASC, [CurrencyCode] ASC),
    CONSTRAINT [FK_SiteCurrency_Currency] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currency] ([Code]),
    CONSTRAINT [FK_SiteCurrency_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name])
);

