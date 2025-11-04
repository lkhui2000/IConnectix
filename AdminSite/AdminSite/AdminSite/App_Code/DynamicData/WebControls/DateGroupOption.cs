using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IConnectix.CommonLibrary.Extensions;
using System.Globalization;



namespace DynamicData.WebControls
{
    public enum DateRangeOption
    {
        NotSet = 0,
        Today = 1,
        Yesterday = 2,
        DayBeforeYesterday = 3,
        Last3ContinuousDays = 4,
        Last7ContinuousDays = 5,
        ThisWeek = 6,
        LastWeek = 7,
        ThisMonth = 8,
        LastMonth=9,

		FromFirstDayOfWeek = 2000,
        From1WeekAgo = 2100,
        From2WeekAgo = 2200,
        From3WeekAgo = 2300,
        From4WeekAgo = 2400,
        From5WeekAgo = 2500,
        From6WeekAgo = 2600,
        From7WeekAgo = 2700,
        From8WeekAgo = 2800,

        FromFirstDayOfMonth = 3000,
        From1MonthAgo = 3010,
        From2MonthAgo = 3020,
        From3MonthAgo = 3030,
        From4MonthAgo = 3040,
        From5MonthAgo = 3050,
        From6MonthAgo = 3060,
        From7MonthAgo = 3070,
        From8MonthAgo = 3080,
        From9MonthAgo = 3090,
        From10MonthAgo = 3100,
        From11MonthAgo = 3110,
        //From12MonthAgo = 3120,
    }

    public static class DatetimeExtension
    {
        public static DateTime GetFirstDayOfWeek(this DateTime date)
        {
            return date.GetFirstDayOfWeek(null);
        }
        public static DateTime GetFirstDayOfWeek(this DateTime date, CultureInfo cultureInfo)
        {
            cultureInfo = cultureInfo ?? CultureInfo.CurrentCulture;
            DayOfWeek firstDayOfWeek = cultureInfo.DateTimeFormat.FirstDayOfWeek;
            while (date.DayOfWeek != firstDayOfWeek)
            {
                date = date.AddDays(-1.0);
            }
            return date;
        }


        public static DateTime GetFirstDayOfMonth(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }


        public static DateTime GetFirstDayOfMonth(this DateTime date, DayOfWeek dayOfWeek)
        {
            DateTime firstDayOfMonth = date.GetFirstDayOfMonth();
            while (firstDayOfMonth.DayOfWeek != dayOfWeek)
            {
                firstDayOfMonth = firstDayOfMonth.AddDays(1.0);
            }
            return firstDayOfMonth;
        }

        public static int GetCountDaysOfMonth(this DateTime date)
        {
            DateTime time = date.AddMonths(1);
            DateTime time2 = new DateTime(time.Year, time.Month, 1);
            return time2.AddDays(-1.0).Day;
        }


        public static DateTime GetLastDayOfMonth(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.GetCountDaysOfMonth());
        }


        public static DateTime GetLastDayOfMonth(this DateTime date, DayOfWeek dayOfWeek)
        {
            DateTime lastDayOfMonth = date.GetLastDayOfMonth();
            while (lastDayOfMonth.DayOfWeek != dayOfWeek)
            {
                lastDayOfMonth = lastDayOfMonth.AddDays(-1.0);
            }
            return lastDayOfMonth;
        }

        public static DateTime AddWeeks(this DateTime date, int value)
        {
            return date.AddDays((double)(value * 7));
        }



    }


    public static class DateGroupOptionExtension
    {
        public static Dictionary<DateRangeOption, Tuple<DateTime, DateTime>> GetMappedDateGroup(DateTime day)
        {
            var today = day.Date;
            Func<Dictionary<DateRangeOption, Tuple<DateTime, DateTime>>> f = () =>
            {
                return new Dictionary<DateRangeOption, Tuple<DateTime, DateTime>>()
                {
                    {DateRangeOption.NotSet, Tuple.Create<DateTime,DateTime>(DateTime.MinValue, DateTime.MaxValue)}, 
                    {DateRangeOption.Today, Tuple.Create<DateTime,DateTime>(today, today)}, 
                    {DateRangeOption.Yesterday, Tuple.Create<DateTime,DateTime>(today.AddDays(-1), today.AddDays(-1))}, 
                    {DateRangeOption.DayBeforeYesterday, Tuple.Create<DateTime,DateTime>(today.AddDays(-2), today.AddDays(-2))}, 
                    {DateRangeOption.Last3ContinuousDays, Tuple.Create<DateTime,DateTime>(today.AddDays(-2), today)}, 
                    {DateRangeOption.Last7ContinuousDays, Tuple.Create<DateTime,DateTime>(today.AddDays(-6), today)}, 
                    {DateRangeOption.ThisWeek, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek(), today)},
                    {DateRangeOption.LastWeek, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddDays(-7), today.GetFirstDayOfWeek().AddDays(-1))},
                    {DateRangeOption.ThisMonth, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfMonth(), today)},
                    {DateRangeOption.LastMonth, Tuple.Create<DateTime,DateTime>(today.AddMonths(-1).GetFirstDayOfMonth(), today.AddMonths(-1).GetLastDayOfMonth())},

					{DateRangeOption.FromFirstDayOfWeek, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek(), today)},
                    {DateRangeOption.From1WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-1), today)},
                    {DateRangeOption.From2WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-2), today)},
                    {DateRangeOption.From3WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-3), today)},
					{DateRangeOption.From4WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-4), today)},
					{DateRangeOption.From5WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-5), today)},
                    {DateRangeOption.From6WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-6), today)},
                    {DateRangeOption.From7WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-7), today)},
                    {DateRangeOption.From8WeekAgo, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfWeek().AddWeeks(-8), today)},
                    

					{DateRangeOption.FromFirstDayOfMonth, Tuple.Create<DateTime,DateTime>(today.GetFirstDayOfMonth(), today)},
                    {DateRangeOption.From1MonthAgo, Tuple.Create<DateTime,DateTime>(today.AddMonths(-1).GetFirstDayOfMonth(), today)},
                    {DateRangeOption.From2MonthAgo, Tuple.Create<DateTime,DateTime>(today.AddMonths(-2).GetFirstDayOfMonth(), today)},
					{DateRangeOption.From3MonthAgo, Tuple.Create<DateTime,DateTime>(today.AddMonths(-3).GetFirstDayOfMonth(), today)},
					{DateRangeOption.From4MonthAgo, Tuple.Create<DateTime,DateTime>(today.AddMonths(-4).GetFirstDayOfMonth(), today)},
					{DateRangeOption.From5MonthAgo, Tuple.Create<DateTime,DateTime>(today.AddMonths(-5).GetFirstDayOfMonth(), today)},
					{DateRangeOption.From6MonthAgo, Tuple.Create<DateTime,DateTime>(today.AddMonths(-6).GetFirstDayOfMonth(), today)},

                };
            };

			
            var dic = f.GetCache(today.ToString("yyyy-MM-dd"), slidingExpiration: TimeSpan.FromHours(6) );
            return dic;
        }

        public static Tuple<DateTime, DateTime> GetDateRange(this DateRangeOption o, DateTime day)
        {
            return GetMappedDateGroup(day)[o];
        }

        //public static Tuple<DateTime, DateTime> GetDateRange(this DateRangeOption o)
        //{
        //    return GetMappedDateGroup(DateTime.Now)[o];
        //}

        //public static Tuple<DateTime, DateTime> GetDateRange(this DateRangeOption o, bool includeTime = false, int timezoneOffset = 0 )
        //{
        //    return GetMappedDateGroup(DateTime.UtcNow.AddMinutes(timezoneOffset))[o];
        //}

    }
}