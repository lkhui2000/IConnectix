namespace DataModels.VendorW88KModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88KResource), Name = "W88KMember")]
    [MetadataType(typeof(Metadata.MetaW88KMember))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class W88KMember { }

    namespace Metadata
    {
        [DisplayColumn("UserName", "UserName", false)]
        public abstract class MetaW88KMember
        {
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.W88KResource), Name = "ID")]
            public string ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88KResource), Name = "UserName")]
            public string UserName { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.W88KResource), Name = "MemberUID")]
            public string MemberUID { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88KResource), Name = "RefMemID")]
            public string RefMemID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88KResource), Name = "FullName")]
            public string FullName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88KResource), Name = "Gender")]
            public int Gender { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.W88KResource), Name = "Email")]
            public string Email { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.W88KResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88KResource), Name = "IsTester")]
            public int IsTester { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.W88KResource), Name = "Rate")]
            public Nullable<decimal> Rate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88KResource), Name = "LastLoginIP")]
            public string LastLoginIP { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88KResource), Name = "AuthenticationToken")]
            public string AuthenticationToken { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88KResource), Name = "AuthenticationDate")]
            public Nullable<System.DateTime> AuthenticationDate { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.W88KResource), Name = "AccountID")]
            public long AccountID { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.W88KResource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }

            [Display(Order = 16000, ResourceType = typeof(Resources.W88KResource), Name = "LanguageID")]
            public long LanguageID { get; set; }

            [Display(Order = 17000, ResourceType = typeof(Resources.W88KResource), Name = "ErrorID")]
            public long ErrorID { get; set; }
                       
            [Display(Order = 18000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 22000, ResourceType = typeof(Resources.W88KResource), Name = "Account")]
            public virtual W88KAccount Account { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.W88KResource), Name = "APILogs")]
            public virtual ICollection<W88KAPILog> APILogs { get; set; }

            [Display(Order = 24000, ResourceType = typeof(Resources.W88KResource), Name = "Balances")]
            public virtual ICollection<W88KBalance> Balances { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.W88KResource), Name = "BetHistories")]
            public virtual ICollection<W88KBetHistory> BetHistories { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.W88KResource), Name = "Currency")]
            public virtual W88KCurrency Currency { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 27000, ResourceType = typeof(Resources.W88KResource), Name = "Error")]
            public virtual W88KError Error { get; set; }

            [Display(Order = 28000, ResourceType = typeof(Resources.W88KResource), Name = "Language")]
            public virtual W88KLanguage Language { get; set; }

            [Display(Order = 29000, ResourceType = typeof(Resources.W88KResource), Name = "Transfers")]
            public virtual ICollection<W88KTransfer> Transfers { get; set; }
        }
    }
}