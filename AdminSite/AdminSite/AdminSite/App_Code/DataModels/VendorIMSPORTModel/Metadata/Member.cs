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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "Member")]
    [MetadataType(typeof(Metadata.MetaMember))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class IMSPORTMember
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
            public virtual IMSPORTSite Site { get; set; }
            public string SiteName { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "UserName")]
            public string Username { get; set; }

            [FilterUIHint("Where")]
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int MemberID { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public virtual IMSPORTAccount Account { get; set; }
            public string AccountName { get; set; }
            
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual IMSPORTCurrency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 8000, ResourceType = typeof(Resources.IMKENOResource), Name = "AuthenticateToken")]
            public string AuthenticateToken { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 8500, ResourceType = typeof(Resources.IMSPORTResource), Name = "AuthenticateIP")]
            public string AuthenticateIP { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "AuthenticateDate")]
            public Nullable<System.DateTime> AuthenticateDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.IBCResource), Name = "APICall")]
            public virtual ICollection<IMSPORTAPICall> APICalls { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.IMKENOResource), Name = "APIResponse")]
            public virtual ICollection<IMSPORTAPIResponse> APIResponses { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.IMKENOResource), Name = "BetHistory")]
            public virtual ICollection<IMSPORTBetHistory> BetHistories { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.IBCResource), Name = "CheckBalance")]
            public virtual ICollection<IMSPORTCheckBalance> CheckBalances { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.IBCResource), Name = "Transfer")]
            public virtual ICollection<IMSPORTTransfer> Transfers { get; set; }
        }
    }
}