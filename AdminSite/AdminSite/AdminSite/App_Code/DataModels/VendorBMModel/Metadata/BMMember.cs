namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "Member")]
    [MetadataType(typeof(Metadata.MetadataBMMember))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMMember
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBMMember
        {
            
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1001, ResourceType = typeof(Resources.BMResource), Name = "Member")]
            public string UserName { get; set; }

            [Display(Order = 1002, ResourceType = typeof(Resources.BMResource), Name = "Password")]
            public string Password { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 1003, ResourceType = typeof(Resources.BMResource), Name = "RefMemberID")]
            public int RefMemberID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1004, ResourceType = typeof(Resources.BMResource), Name = "RefMemberCode")]
            public string RefMemberCode { get; set; }

            [Display(Order = 1005, ResourceType = typeof(Resources.BMResource), Name = "Currency")]
            public virtual BMCurrency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [Display(Order = 1006, ResourceType = typeof(Resources.BMResource), Name = "Email")]
            public string Email { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1007, ResourceType = typeof(Resources.BMResource), Name = "FullName")]
            public string FullName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 1008, ResourceType = typeof(Resources.BMResource), Name = "Gender")]
            public Nullable<bool> Gender { get; set; }

            [FilterUIHint("Boolean")]
            [Display(Order = 1009, ResourceType = typeof(Resources.BMResource), Name = "IsTester")]
            public bool IsTester { get; set; }

            [FilterUIHint("Boolean")]
            [Display(Order = 1010, ResourceType = typeof(Resources.BMResource), Name = "Active")]
            public bool Active { get; set; }

            [Display(Order = 1011, ResourceType = typeof(Resources.BMResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [Display(Order = 1012, ResourceType = typeof(Resources.BMResource), Name = "Account")]
            public virtual BMAccount Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 1013, ResourceType = typeof(Resources.BMResource), Name = "IPAddress")]
            public string IpAddress { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1014, ResourceType = typeof(Resources.BMResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1015, ResourceType = typeof(Resources.BMResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1016, ResourceType = typeof(Resources.BMResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1017, ResourceType = typeof(Resources.BMResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 1018, ResourceType = typeof(Resources.BMResource), Name = "Balance")]
            public virtual ICollection<BMBalance> Balances { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 1019, ResourceType = typeof(Resources.BMResource), Name = "BetHistory")]
            public virtual ICollection<BMBetHistory_Lottery> BetHistory_Lottery { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 1020, ResourceType = typeof(Resources.BMResource), Name = "Transfer")]
            public virtual ICollection<BMTransfer> Transfers { get; set; }
        }
    }
}