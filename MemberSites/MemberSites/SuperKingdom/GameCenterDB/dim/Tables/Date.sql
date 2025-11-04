CREATE TABLE [dim].[Date] (
    [ID]           INT          NOT NULL,
    [Date]         DATETIME     NOT NULL,
    [Day]          CHAR (2)     NOT NULL,
    [DaySuffix]    VARCHAR (4)  NOT NULL,
    [DayOfWeek]    VARCHAR (9)  NOT NULL,
    [DOWInMonth]   TINYINT      NOT NULL,
    [DayOfYear]    INT          NOT NULL,
    [WeekOfYear]   TINYINT      NOT NULL,
    [WeekOfMonth]  TINYINT      NOT NULL,
    [Month]        CHAR (2)     NOT NULL,
    [MonthName]    VARCHAR (9)  NOT NULL,
    [Quarter]      TINYINT      NOT NULL,
    [QuarterName]  VARCHAR (6)  NOT NULL,
    [Year]         CHAR (4)     NOT NULL,
    [StandardDate] VARCHAR (10) NULL,
    [HolidayText]  VARCHAR (50) NULL,
    CONSTRAINT [PK_dim_Date] PRIMARY KEY CLUSTERED ([ID] ASC) WITH (FILLFACTOR = 90)
);




GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_Year]
    ON [dim].[Date]([Year] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_WeekOfYear]
    ON [dim].[Date]([WeekOfYear] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_WeekOfMonth]
    ON [dim].[Date]([WeekOfMonth] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_QuarterName]
    ON [dim].[Date]([QuarterName] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_Quarter]
    ON [dim].[Date]([Quarter] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_MonthName]
    ON [dim].[Date]([MonthName] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_Month]
    ON [dim].[Date]([Month] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_DOWInMonth]
    ON [dim].[Date]([DOWInMonth] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_DayOfYear]
    ON [dim].[Date]([DayOfYear] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_DayOfWeek]
    ON [dim].[Date]([DayOfWeek] ASC) WITH (FILLFACTOR = 90);


GO
CREATE NONCLUSTERED INDEX [IDX_dim_Date_Day]
    ON [dim].[Date]([Day] ASC) WITH (FILLFACTOR = 90);

