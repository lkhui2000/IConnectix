CREATE TABLE [dbo].[SiteDomain] (
    [SiteName]   NVARCHAR (50)         NOT NULL,
    [Domain]     NVARCHAR (50)         NOT NULL,
    [Remarks]    NVARCHAR (MAX) SPARSE NULL,
    [ExpiryDate] DATETIME              NULL,
    CONSTRAINT [PK_SiteDomain] PRIMARY KEY CLUSTERED ([SiteName] ASC, [Domain] ASC),
    CONSTRAINT [FK_SiteDomain_Site] FOREIGN KEY ([SiteName]) REFERENCES [dbo].[Site] ([Name])
);



