CREATE TABLE [dbo].[Timezone] (
    [Offset] INT            NOT NULL,
    [Name]   NVARCHAR (200) NULL,
    [Names]  NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Timezone] PRIMARY KEY CLUSTERED ([Offset] ASC)
);

