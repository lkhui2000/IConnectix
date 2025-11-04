CREATE TABLE [dim].[Time] (
    [ID]           INT       IDENTITY (1, 1) NOT NULL,
    [Time]         CHAR (8)  NOT NULL,
    [Hour]         CHAR (2)  NOT NULL,
    [MilitaryHour] CHAR (2)  NOT NULL,
    [Minute]       CHAR (2)  NOT NULL,
    [Second]       CHAR (2)  NOT NULL,
    [AmPm]         CHAR (2)  NOT NULL,
    [StandardTime] CHAR (11) NULL,
    CONSTRAINT [PK_dim_Time] PRIMARY KEY CLUSTERED ([ID] ASC)
);




GO
CREATE UNIQUE NONCLUSTERED INDEX [IDX_dim_Time_Time]
    ON [dim].[Time]([Time] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Time_StandardTime]
    ON [dim].[Time]([StandardTime] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Time_Second]
    ON [dim].[Time]([Second] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Time_Minute]
    ON [dim].[Time]([Minute] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Time_MilitaryHour]
    ON [dim].[Time]([MilitaryHour] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Time_Hour]
    ON [dim].[Time]([Hour] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Time_AmPm]
    ON [dim].[Time]([AmPm] ASC) WITH (FILLFACTOR = 90);

