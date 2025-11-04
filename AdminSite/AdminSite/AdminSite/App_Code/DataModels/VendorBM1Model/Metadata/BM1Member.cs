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

    [MetadataType(typeof(Metadata.MetaBM1Member))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "Member")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1Member
    {
    }

    namespace Metadata
    {
        public abstract class MetaBM1Member
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "ID")]
            public int ID { get; set; }

             [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "Member")]
            public string UserName { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "Password")]
            public string Password { get; set; }

             [FilterUIHint("Where")]
            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "RefMemberID")]
            public int RefMemberID { get; set; }

             [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.BM1Resource), Name = "RefMemberCode")]
            public string RefMemberCode { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BM1Resource), Name = "Currency")]
             public virtual BM1Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

             [FilterUIHint("Contains")]
            [Display(Order = 7000, ResourceType = typeof(Resources.BM1Resource), Name = "Email")]
            public string Email { get; set; }

             [FilterUIHint("Contains")]
            [Display(Order = 8000, ResourceType = typeof(Resources.BM1Resource), Name = "FullName")]
            public string FullName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.BM1Resource), Name = "Gender")]
            public Nullable<bool> Gender { get; set; }

             [FilterUIHint("Boolean")]
            [Display(Order = 10000, ResourceType = typeof(Resources.BM1Resource), Name = "IsTester")]
            public bool IsTester { get; set; }

            [FilterUIHint("Boolean")]
            [Display(Order = 11000, ResourceType = typeof(Resources.BM1Resource), Name = "Active")]
            public bool Active { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.BM1Resource), Name = "SiteName")]
            public string SiteName { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.BM1Resource), Name = "Account")]
            public virtual BM1Account Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.BM1Resource), Name = "IPAddress")]
            public string IpAddress { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
             [Display(Order = 15000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 17000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 18000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.BM1Resource), Name = "Balance")]
            public virtual ICollection<BM1Balance> Balances { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.BM1Resource), Name = "BetHistory")]
            public virtual ICollection<BM1BetHistory_Lottery> BetHistory_Lottery { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.BM1Resource), Name = "Transfer")]
            public virtual ICollection<BM1Transfer> Transfers { get; set; }


            
        }
    }
}