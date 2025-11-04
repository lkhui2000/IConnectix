namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Threading;


    [MetadataType(typeof(MetaDate))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    public partial class Date
    {
        public override string ToString()
        {
            return string.Format("{0:(ddd) yyyy-MM-dd}", this.Date1);
        }
    }


    namespace Metadata
    {
        [ReadOnly(true)]
        [DisplayColumn("Date1", "ID", false)]
        public abstract class MetaDate
        {
            //[ScaffoldColumn(false)]
            public int ID { get; set; }

            //[ScaffoldColumn(false)]
            public System.DateTime Date1 { get; set; }

            [ScaffoldColumn(false)]
            public string Day { get; set; }

            [ScaffoldColumn(false)]
            public string DaySuffix { get; set; }

            [ScaffoldColumn(false)]
            public string DayOfWeek { get; set; }

            [ScaffoldColumn(false)]
            public byte DOWInMonth { get; set; }

            [ScaffoldColumn(false)]
            public int DayOfYear { get; set; }

            [ScaffoldColumn(false)]
            public byte WeekOfYear { get; set; }

            [ScaffoldColumn(false)]
            public byte WeekOfMonth { get; set; }

            [ScaffoldColumn(false)]
            public string Month { get; set; }

            [ScaffoldColumn(false)]
            public string MonthName { get; set; }

            [ScaffoldColumn(false)]
            public byte Quarter { get; set; }

            [ScaffoldColumn(false)]
            public string QuarterName { get; set; }

            [ScaffoldColumn(false)]
            public string Year { get; set; }

            [ScaffoldColumn(false)]
            public string StandardDate { get; set; }

            [ScaffoldColumn(false)]
            public string HolidayText { get; set; }


            //[ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountFundInDailySummary> PaymentAccountFundInDailySummaries { get; set; }


            //[ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountFundOutDailySummary> PaymentAccountFundOutDailySummaries { get; set; }


            public virtual ICollection<BetHistorySiteDailySummary> BetHistorySiteDailySummaries { get; set; }
        }
    }
}