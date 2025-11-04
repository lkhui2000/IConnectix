namespace DataModels.VendorIMSPORTModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IMSPORTResource), Name = "IMSPORTBetHistory")]
    [MetadataType(typeof(Metadata.MetaBetHistory))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class IMSPORTBetHistory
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
            public virtual IMSPORTAccount Account { get; set; }
            public string AccountName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 47000, ResourceType = typeof(Resources.IBCResource), Name = "BetDetail")]
            public string RecordXml { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 48000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 49000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 50000, ResourceType = typeof(Resources.IBCResource), Name = "version_key")]
            public byte[] LocalVersionKey { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.IBCResource), Name = "SportType")]
            public string sportsName { get; set; }

            [Display(Order = 22000, ResourceType = typeof(Resources.IBCResource), Name = "LeagueName")]
            public string leagueName { get; set; }

            [Display(Order = 23000, ResourceType = typeof(Resources.IBCResource), Name = "HomeTeam")]
            public string homeTeam { get; set; }

            [Display(Order = 24000, ResourceType = typeof(Resources.IBCResource), Name = "AwayTeam")]
            public string awayTeam { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 29000, ResourceType = typeof(Resources.IBCResource), Name = "match_id")]
            public Nullable<long> matchID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 30000, ResourceType = typeof(Resources.IBCResource), Name = "match_datetime")]
            public Nullable<System.DateTime> matchDateTime { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual IMSPORTMember Member { get; set; }
            public string memberCode { get; set; }

            [FilterUIHint("WhereLong")]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "trans_id")]
            public long betId { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 9000, ResourceType = typeof(Resources.ASGResource), Name = "bet_time")]
            public Nullable<System.DateTime> betTime { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.IMSPORTResource), Name = "favouriteTeamFlag")]
            public string favouriteTeamFlag { get; set; }

            [Display(Order = 25500, ResourceType = typeof(Resources.IBCResource), Name = "BetType")]
            public virtual IMSPORTBetType BetType1 { get; set; }
            public string betType { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.IMSPORTResource), Name = "selection")]
            public string selection { get; set; }

            [Display(Order = 26500, ResourceType = typeof(Resources.IMSPORTResource), Name = "handicap")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> handicap { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "stake")]
            public Nullable<decimal> betAmt { get; set; }

            [Display(Order = 36000, ResourceType = typeof(Resources.IBCResource), Name = "OddsType")]
            [HideColumnIn(PageTemplate.List)]
            public string oddsType { get; set; }

            [Display(Order = 37000, ResourceType = typeof(Resources.IBCResource), Name = "odds")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> odds { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual IMSPORTCurrency Currency1 { get; set; }
            public string currency { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 11000, ResourceType = typeof(Resources.IBCResource), Name = "winlost_amount")]
            public Nullable<decimal> result { get; set; }

            [Display(Order = 27000, ResourceType = typeof(Resources.IMSPORTResource), Name = "settled")]
            public Nullable<bool> settled { get; set; }

            [Display(Order = 28000, ResourceType = typeof(Resources.IMKENOResource), Name = "Cancelled")]
            public Nullable<bool> betCancelled { get; set; }

            [Display(Order = 39000, ResourceType = typeof(Resources.IMSPORTResource), Name = "bettingMethod")]
            [HideColumnIn(PageTemplate.List)]
            public string bettingMethod { get; set; }

            [ScaffoldColumn(false)]
            public string BTStatus { get; set; }
        }
    }
}