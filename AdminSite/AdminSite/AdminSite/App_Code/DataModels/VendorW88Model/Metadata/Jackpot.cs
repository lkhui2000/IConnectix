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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "Jackpot")]
    [MetadataType(typeof(Metadata.Meta88Jackpot))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class Jackpot { }

    namespace Metadata
    {
        public abstract class Meta88Jackpot
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "Contribution")]
            public Nullable<decimal> Contribution { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "TimeStamp")]
            public string TimeStamp { get; set; }
            
            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "Amount")]
            public decimal Amount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "RMBAmount")]
            public decimal RMBAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "MYRAmount")]
            public decimal MYRAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "THBAmount")]
            public decimal THBAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "USDAmount")]
            public decimal USDAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "INRAmount")]
            public decimal INRAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "JPYAmount")]
            public decimal JPYAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "IDRAmount")]
            public decimal IDRAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "VNDAmount")]
            public decimal VNDAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "KRWAmount")]
            public decimal KRWAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "UUSAmount")]
            public decimal UUSAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.W88Resource), Name = "AUDAmount")]
            public decimal AUDAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.W88Resource), Name = "GPIAmount")]
            public decimal GPIAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.W88Resource), Name = "HKDAmount")]
            public decimal HKDAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.W88Resource), Name = "EURAmount")]
            public decimal EURAmount { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.W88Resource), Name = "JackpotGroupID")]
            public long JackpotGroupID { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 22000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 24000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 25000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.W88Resource), Name = "JackpotGroup")]
            public virtual JackpotGroup JackpotGroup { get; set; }
        }
    }
}