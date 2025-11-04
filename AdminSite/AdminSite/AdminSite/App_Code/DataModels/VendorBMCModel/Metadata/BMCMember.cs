namespace DataModels.VendorBMCModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "Member")]
    [MetadataType(typeof(Metadata.MetaBMCMember))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCMember
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBMCMember
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "UserName")]
            public string UserName { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "Password")]
            public string Password { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "RefMemberID")]
            public int RefMemberID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "RefMemberCode")]
            public string RefMemberCode { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMCResource), Name = "Currency")]
            public virtual BMCCurrency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.BMCResource), Name = "Email")]
            public string Email { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BMCResource), Name = "FullName")]
            public string FullName { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BMCResource), Name = "Gender")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public Nullable<bool> Gender { get; set; }

            [FilterUIHint("Boolean")]
            [Display(Order = 10000, ResourceType = typeof(Resources.BMCResource), Name = "IsTester")]
            public bool IsTester { get; set; }

            [FilterUIHint("Boolean")]
            [Display(Order = 11000, ResourceType = typeof(Resources.BMCResource), Name = "Active")]
            public bool Active { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.BMCResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.BMCResource), Name = "Chip1")]
            public int Chip1 { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.BMCResource), Name = "Chip2")]
            public Nullable<int> Chip2 { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.BMCResource), Name = "Chip3")]
            public Nullable<int> Chip3 { get; set; }

            [Display(Order = 16000, ResourceType = typeof(Resources.BMCResource), Name = "Account")]
            public virtual BMCAccount Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 17000, ResourceType = typeof(Resources.BMCResource), Name = "ip")]
            public string IpAddress { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string CreatedBy { get; set; }

            [Display(Order = 20000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string UpdatedBy { get; set; }

            [Display(Order = 22000, ResourceType = typeof(Resources.BMCResource), Name = "Balance")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public virtual ICollection<BMCBalance> Balances { get; set; }

            [Display(Order = 23000, ResourceType = typeof(Resources.BMCResource), Name = "BetHistory")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public virtual ICollection<BMCCasino_BetHistory> Casino_BetHistory { get; set; }

            [Display(Order = 24000, ResourceType = typeof(Resources.BMCResource), Name = "Transfer")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public virtual ICollection<BMCTransfer> Transfers { get; set; }
        }
    }
}