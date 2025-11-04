namespace DataModels.VendorW88Model
{
    using DynamicData.WebControls;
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySportsBook")]
    [MetadataType(typeof(Metadata.Meta88BetHistorySportsBook))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BetHistorySportsBook { }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", false)]
        public abstract class Meta88BetHistorySportsBook
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "RowID")]
            public Nullable<int> RowID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "AgentID")]
            public Nullable<int> AgentID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "CustomerID")]
            public Nullable<int> CustomerID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "MemberID")]
            public string MemberID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "BetID")]
            public Nullable<int> BetID { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "BetTypeID")]
            public Nullable<long> BetTypeID { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "SportTypeID")]
            public Nullable<long> SportTypeID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "LineID")]
            public Nullable<int> LineID { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "LineTypeID")]
            public Nullable<long> LineTypeID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "RowTypeID")]
            public Nullable<int> RowTypeID { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "LeagueID")]
            public Nullable<long> LeagueID { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+03:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "BetDate")]
            public Nullable<System.DateTime> BetDate { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+03:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "SettledTime")]
            public Nullable<System.DateTime> SettledTime { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "HomeTeam")]
            public string HomeTeam { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "AwayTeam")]
            public string AwayTeam { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.W88Resource), Name = "YourBet")]
            public string YourBet { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.W88Resource), Name = "Stake")]
            public Nullable<decimal> Stake { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.W88Resource), Name = "Odds")]
            public Nullable<decimal> Odds { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.W88Resource), Name = "ProfitLoss")]
            public Nullable<decimal> ProfitLoss { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.W88Resource), Name = "Points")]
            public Nullable<decimal> Points { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.W88Resource), Name = "Bonus")]
            public Nullable<decimal> Bonus { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.W88Resource), Name = "Score")]
            public string Score { get; set; }

            [Display(Order = 24000, ResourceType = typeof(Resources.W88Resource), Name = "Status")]
            public string Status { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 25000, ResourceType = typeof(Resources.W88Resource), Name = "IsForEvent")]
            public string IsForEvent { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 26000, ResourceType = typeof(Resources.W88Resource), Name = "EventTypeID")]
            public Nullable<long> EventTypeID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 27000, ResourceType = typeof(Resources.W88Resource), Name = "MasterEventID")]
            public Nullable<int> MasterEventID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 28000, ResourceType = typeof(Resources.W88Resource), Name = "QAEventName")]
            public string QAEventName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+03:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 29000, ResourceType = typeof(Resources.W88Resource), Name = "EventDate")]
            public Nullable<System.DateTime> EventDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 30000, ResourceType = typeof(Resources.W88Resource), Name = "OrderID")]
            public Nullable<int> OrderID { get; set; }

            [Display(Order = 31000, ResourceType = typeof(Resources.W88Resource), Name = "TeamMappingID")]
            public Nullable<long> TeamMappingID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 32000, ResourceType = typeof(Resources.W88Resource), Name = "LiveScore1")]
            public Nullable<int> LiveScore1 { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 33000, ResourceType = typeof(Resources.W88Resource), Name = "LiveScore2")]
            public Nullable<int> LiveScore2 { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 34000, ResourceType = typeof(Resources.W88Resource), Name = "CommonStatusID")]
            public Nullable<int> CommonStatusID { get; set; }
                        
            [Display(Order = 35000, ResourceType = typeof(Resources.W88Resource), Name = "WebProviderID")]
            public Nullable<long> WebProviderID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 36000, ResourceType = typeof(Resources.W88Resource), Name = "DomainID")]
            public string DomainID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 37000, ResourceType = typeof(Resources.W88Resource), Name = "StateID")]
            public Nullable<int> StateID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 38000, ResourceType = typeof(Resources.W88Resource), Name = "BetStateID")]
            public Nullable<int> BetStateID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 39000, ResourceType = typeof(Resources.W88Resource), Name = "RelatedToID")]
            public Nullable<int> RelatedToID { get; set; }

            [Display(Order = 40000, ResourceType = typeof(Resources.W88Resource), Name = "IsChildRecord")]
            public Nullable<bool> IsChildRecord { get; set; }

            [Display(Order = 41000, ResourceType = typeof(Resources.W88Resource), Name = "ParentID")]
            public Nullable<long> ParentID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 42000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 43000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 44000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 45000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 46000, ResourceType = typeof(Resources.W88Resource), Name = "BetType")]
            public virtual BetType BetType { get; set; }

            [Display(Order = 47000, ResourceType = typeof(Resources.W88Resource), Name = "SportType")]
            public virtual SportType SportType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 48000, ResourceType = typeof(Resources.W88Resource), Name = "EventType")]
            public virtual EventType EventType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 49000, ResourceType = typeof(Resources.W88Resource), Name = "League")]
            public virtual League League { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 50000, ResourceType = typeof(Resources.W88Resource), Name = "LineType")]
            public virtual LineType LineType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 51000, ResourceType = typeof(Resources.W88Resource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 52000, ResourceType = typeof(Resources.W88Resource), Name = "Member")]
            public virtual Member Member { get; set; }

            [Display(Order = 53000, ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySportsBook1")]
            public virtual ICollection<BetHistorySportsBook> BetHistorySportsBook1 { get; set; }
            
            [HideColumnIn(PageTemplate.List | PageTemplate.Details)]
            [Display(Order = 54000, ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySportsBook2")]
            public virtual BetHistorySportsBook BetHistorySportsBook2 { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 55000, ResourceType = typeof(Resources.W88Resource), Name = "TeamMapping")]
            public virtual TeamMapping TeamMapping { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 56000, ResourceType = typeof(Resources.W88Resource), Name = "WebProvider")]
            public virtual WebProvider WebProvider { get; set; }
        }
    }
}