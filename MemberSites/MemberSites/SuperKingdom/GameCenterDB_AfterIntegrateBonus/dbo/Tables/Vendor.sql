CREATE TABLE [dbo].[Vendor] (
    [Code]    NVARCHAR (50) NOT NULL,
    [Remarks] NVARCHAR (50) NULL,
    [Active]  BIT           NULL,
    CONSTRAINT [PK_Vendor] PRIMARY KEY CLUSTERED ([Code] ASC)
);

