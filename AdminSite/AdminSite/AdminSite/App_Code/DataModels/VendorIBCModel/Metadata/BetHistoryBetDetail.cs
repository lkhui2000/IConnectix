namespace DataModels.VendorIBCModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryBetDetail")]
    [MetadataType(typeof(Metadata.MetaBetHistoryBetDetail))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BetHistoryBetDetail
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaBetHistoryBetDetail
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public virtual Account Account { get; set; }
            public string AccountName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 47000, ResourceType = typeof(Resources.IBCResource), Name = "BetDetail")]
            public string JObject { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 48000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 49000, ResourceType = typeof(Resources.IBCResource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }

            [FilterUIHint("WhereLong")]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "trans_id")]
            public long trans_id { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public string vendor_member_id { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "stake")]
            public Nullable<decimal> stake { get; set; }

            [FilterUIHint("DateRange")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt}(-04:00) ")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "transaction_time")]
            public Nullable<System.DateTime> transaction_time { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 10000, ResourceType = typeof(Resources.IBCResource), Name = "ticket_status")]
            public string ticket_status { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 11000, ResourceType = typeof(Resources.IBCResource), Name = "winlost_amount")]
            public Nullable<decimal> winlost_amount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.IBCResource), Name = "after_amount")]
            public Nullable<decimal> after_amount { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual Currency Currency1 { get; set; }
            public Nullable<int> currency { get; set; }

            [FilterUIHint("DateRange")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 14000, ResourceType = typeof(Resources.IBCResource), Name = "winlost_datetime")]
            public Nullable<System.DateTime> winlost_datetime { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 50000, ResourceType = typeof(Resources.IBCResource), Name = "version_key")]
            public Nullable<long> version_key { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.IBCResource), Name = "SportType")]
            public virtual SportType SportType { get; set; }
            public Nullable<int> sport_type { get; set; }

            [Display(Order = 22000, ResourceType = typeof(Resources.IBCResource), Name = "LeagueName")]
            public virtual LeagueName LeagueName { get; set; }
            public Nullable<int> league_id { get; set; }

            [Display(Order = 23000, ResourceType = typeof(Resources.IBCResource), Name = "HomeTeam", AutoGenerateFilter = false)]
            public virtual TeamName TeamName { get; set; }
            public Nullable<int> home_id { get; set; }

            [Display(Order = 24000, ResourceType = typeof(Resources.IBCResource), Name = "AwayTeam", AutoGenerateFilter = false)]
            public virtual TeamName TeamName1 { get; set; }
            public Nullable<int> away_id { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.IBCResource), Name = "BetType")]
            public virtual BetType BetType { get; set; }
            public Nullable<int> bet_type { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.IBCResource), Name = "bet_team")]
            [HideColumnIn(PageTemplate.List)]
            public string bet_team { get; set; }

            [Display(Order = 27000, ResourceType = typeof(Resources.IBCResource), Name = "betfrom")]
            [HideColumnIn(PageTemplate.List)]
            public string betfrom { get; set; }

            [Display(Order = 28000, ResourceType = typeof(Resources.IBCResource), Name = "islive")]
            [HideColumnIn(PageTemplate.List)]
            public string islive { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 29000, ResourceType = typeof(Resources.IBCResource), Name = "match_id")]
            public Nullable<long> match_id { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt}(-04:00) ")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 30000, ResourceType = typeof(Resources.IBCResource), Name = "match_datetime")]
            public Nullable<System.DateTime> match_datetime { get; set; }

            [Display(Order = 31000, ResourceType = typeof(Resources.IBCResource), Name = "home_score")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<int> home_score { get; set; }

            [Display(Order = 32000, ResourceType = typeof(Resources.IBCResource), Name = "away_score")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<int> away_score { get; set; }

            [Display(Order = 33000, ResourceType = typeof(Resources.IBCResource), Name = "home_hdp")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> home_hdp { get; set; }

            [Display(Order = 34000, ResourceType = typeof(Resources.IBCResource), Name = "away_hdp")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> away_hdp { get; set; }

            [Display(Order = 35000, ResourceType = typeof(Resources.IBCResource), Name = "hdp")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> hdp { get; set; }

            [Display(Order = 36000, ResourceType = typeof(Resources.IBCResource), Name = "OddsType", AutoGenerateFilter = false)]
            [HideColumnIn(PageTemplate.List)]
            public virtual OddsType OddsType { get; set; }
            public Nullable<int> odds_type { get; set; }

            [Display(Order = 37000, ResourceType = typeof(Resources.IBCResource), Name = "odds")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> odds { get; set; }
        }
    }
}