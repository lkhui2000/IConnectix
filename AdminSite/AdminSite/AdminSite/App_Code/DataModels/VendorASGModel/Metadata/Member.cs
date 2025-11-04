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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "Member")]
    [MetadataType(typeof(Metadata.MetaMember))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Member
    {
        public override string ToString()
        {
            return String.Format("{0}", this.VendorMemberID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaMember
        {
            [FilterUIHint("Contains")]
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "VendorMemberID")]
            public string VendorMemberID { get; set; }

            [FilterUIHint("Contains")]
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [FilterUIHint("Where")]
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int MemberID { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public virtual ASGAccount Account { get; set; }
            public string AccountName { get; set; }
            
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 19000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 22000, ResourceType = typeof(Resources.ASGResource), Name = "LastLoginDate")]
            public Nullable<System.DateTime> LastLoginDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.IBCResource), Name = "APICall")]
            public virtual ICollection<APICall> APICalls { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.IBCResource), Name = "CheckBalance")]
            public virtual ICollection<CheckBalance> CheckBalances { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 25000, ResourceType = typeof(Resources.IBCResource), Name = "Transfer")]
            public virtual ICollection<Transfer> Transfers { get; set; }
        }
    }
}