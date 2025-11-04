namespace DataModels.VendorASGModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.ASGResource), Name = "BetHistory")]
    [MetadataType(typeof(Metadata.MetaBetHistory))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BetHistory
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaBetHistory
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public virtual ASGAccount Account { get; set; }
            public string AccountName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 47000, ResourceType = typeof(Resources.IBCResource), Name = "BetDetail")]
            public string JObject { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 48000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [FilterUIHint("DateRange")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt}(-04:00) ")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 14500, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 50000, ResourceType = typeof(Resources.IBCResource), Name = "version_key")]
            public byte[] LocalVersionKey { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public string username { get; set; }

            [FilterUIHint("WhereLong")]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "trans_id")]
            public Nullable<long> number { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 21000, ResourceType = typeof(Resources.IBCResource), Name = "SportType")]
            public string BALL_SORT { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 31000, ResourceType = typeof(Resources.ASGResource), Name = "match_name")]
            public string match_name { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 32000, ResourceType = typeof(Resources.ASGResource), Name = "master_guest")]
            public string master_guest { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 33000, ResourceType = typeof(Resources.ASGResource), Name = "bet_info")]
            public string bet_info { get; set; }

            [Display(Order = 34000, ResourceType = typeof(Resources.ASGResource), Name = "match_nowscore")]
            public string match_nowscore { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "stake")]
            public Nullable<decimal> bet_money { get; set; }

            [Display(Order = 37000, ResourceType = typeof(Resources.IBCResource), Name = "odds")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> bet_point { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 11000, ResourceType = typeof(Resources.ASGResource), Name = "ReceivedAmount")]
            public Nullable<decimal> win { get; set; }

            [FilterUIHint("DateRange")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt}(-04:00) ")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 9000, ResourceType = typeof(Resources.ASGResource), Name = "bet_time")]
            public Nullable<System.DateTime> bet_time { get; set; }

            [FilterUIHint("DateRange")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt}(-04:00) ")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 14000, ResourceType = typeof(Resources.ASGResource), Name = "match_endtime")]
            public Nullable<System.DateTime> match_endtime { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.IBCResource), Name = "ticket_status")]
            public virtual BetStatu BetStatu { get; set; }
            public Nullable<int> status { get; set; }
        }
    }
}