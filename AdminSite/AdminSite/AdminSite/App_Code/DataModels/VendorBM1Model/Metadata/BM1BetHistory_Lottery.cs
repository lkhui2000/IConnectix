namespace DataModels.VendorBM1Model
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

    [MetadataType(typeof(Metadata.MetaBM1BetHistory_Lottery))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1BetHistory_LotteryResource), Name = "BM1BetHistory_Lottery")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1BetHistory_Lottery
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }



    namespace Metadata
    {
        public abstract class MetaBM1BetHistory_Lottery
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2001, ResourceType = typeof(Resources.BM1Resource), Name = "OpenCode")]
            public string OpenCode { get; set; }

            [Display(Order = 2002, ResourceType = typeof(Resources.BM1Resource), Name = "Bet_ID")]
            public string Bet_ID { get; set; }

            //[FilterUIHint("Contains")]
            [Display(Order = 2003, ResourceType = typeof(Resources.BM1Resource), Name = "Member")]
            public string UserName { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2004, ResourceType = typeof(Resources.BM1Resource), Name = "Sys_Name")]
            public string Sys_Name { get; set; }

            [Display(Order = 2005, ResourceType = typeof(Resources.BM1Resource), Name = "Ball_Name")]
            public string Ball_Name { get; set; }

            [Display(Order = 2006, ResourceType = typeof(Resources.BM1Resource), Name = "Down_Amount")]
            public decimal Down_Amount { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 2007, ResourceType = typeof(Resources.BM1Resource), Name = "Down_Date")]
            public System.DateTime Down_Date { get; set; }

            [Display(Order = 2008, ResourceType = typeof(Resources.BM1Resource), Name = "Context")]
            public string Context { get; set; }

            [Display(Order = 2009, ResourceType = typeof(Resources.BM1Resource), Name = "Ball_Rate")]
            public decimal Ball_Rate { get; set; }

            [Display(Order = 2010, ResourceType = typeof(Resources.BM1Resource), Name = "CanWInMoney")]
            public decimal CanWInMoney { get; set; }

            [Display(Order = 2011, ResourceType = typeof(Resources.BM1Resource), Name = "Result")]
            public virtual BM1BetResult BetResult { get; set; }
            public Nullable<int> Result { get; set; }

            [Display(Order = 2012, ResourceType = typeof(Resources.BM1Resource), Name = "IPAddress")]
            public string IPAddress { get; set; }

            [Display(Order = 2013, ResourceType = typeof(Resources.BM1Resource), Name = "XMoney")]
            public Nullable<decimal> XMoney { get; set; }

            [Display(Order = 2014, ResourceType = typeof(Resources.BM1Resource), Name = "OpenResult")]
            public string OpenResult { get; set; }

            [Display(Order = 2015, ResourceType = typeof(Resources.BM1Resource), Name = "tid")]
            public string tid { get; set; }

            [Display(Order = 2016, ResourceType = typeof(Resources.BM1Resource), Name = "newcontext")]
            public string newcontext { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 2017, ResourceType = typeof(Resources.BM1Resource), Name = "Member")]
            public virtual BM1Member Member { get; set; }
            public int MemberID { get; set; }

            [Display(Order = 2018, ResourceType = typeof(Resources.BM1Resource), Name = "GameProvider")]
            public virtual BM1GameProvider GameProvider { get; set; }
            public int GameProviderID { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 2019, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 2020, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 2021, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 2022, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 2023, ResourceType = typeof(Resources.BM1Resource), Name = "ErrorCode")]
            public virtual BM1Error_List Error_List { get; set; }
            public Nullable<int> ErrorCode { get; set; }

            [Display(Order = 2024, ResourceType = typeof(Resources.BM1Resource), Name = "ErrorText")]
            public string ErrorText { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public byte[] VersionKey { get; set; }

            
            
            
            
        }
    }
}