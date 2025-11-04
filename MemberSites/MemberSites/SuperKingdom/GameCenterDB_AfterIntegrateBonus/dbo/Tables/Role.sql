CREATE TABLE [dbo].[Role] (
    [Name]        NVARCHAR (50)  NOT NULL,
    [Description] NVARCHAR (MAX) NOT NULL,
    [Names]       NVARCHAR (MAX) NOT NULL,
    [Type]        NVARCHAR (50)  NULL,
    [Selectable]  BIT            NULL,
    CONSTRAINT [PK_Role] PRIMARY KEY CLUSTERED ([Name] ASC)
);

