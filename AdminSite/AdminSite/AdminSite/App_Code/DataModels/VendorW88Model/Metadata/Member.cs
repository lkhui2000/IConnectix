namespace DataModels.VendorW88Model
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "Member")]
    [MetadataType(typeof(Metadata.Meta88Member))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class Member { }

    namespace Metadata
    {
        [DisplayColumn("UserName", "UserName", false)]
        public abstract class Meta88Member
        {
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public string ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "UserName")]
            public string UserName { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "RefMemID")]
            public string RefMemID { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "FullName")]
            public string FullName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "Gender")]
            public int Gender { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "Email")]
            public string Email { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "DateOfBirth")]
            public Nullable<System.DateTime> DateOfBirth { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "SiteName")]
            public string SiteName { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "IsTester")]
            public int IsTester { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "IsLocked")]
            public int IsLocked { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "LastLoginIP")]
            public string LastLoginIP { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "AccountID")]
            public long AccountID { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "CountryID")]
            public long CountryID { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "LanguageID")]
            public long LanguageID { get; set; }

            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "ErrorID")]
            public long ErrorID { get; set; }
                        
            [Display(Order = 17000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.W88Resource), Name = "AuthenticationToken")]
            public string AuthenticationToken { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.W88Resource), Name = "AuthenticationDate")]
            public Nullable<System.DateTime> AuthenticationDate { get; set; }

            [Display(Order = 23000, ResourceType = typeof(Resources.W88Resource), Name = "OddsStyleID")]
            public long OddsStyleID { get; set; }

            [Display(Order = 24000, ResourceType = typeof(Resources.W88Resource), Name = "Account")]
            public virtual Account Account { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.W88Resource), Name = "APILogs")]
            public virtual ICollection<APILog> APILogs { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.W88Resource), Name = "Balances")]
            public virtual ICollection<Balance> Balances { get; set; }

            [Display(Order = 27000, ResourceType = typeof(Resources.W88Resource), Name = "Country")]
            public virtual Country Country { get; set; }

            [Display(Order = 28000, ResourceType = typeof(Resources.W88Resource), Name = "Currency")]
            public virtual W88Currency Currency { get; set; }

            [Display(Order = 29000, ResourceType = typeof(Resources.W88Resource), Name = "Error")]
            public virtual Error Error { get; set; }

            [Display(Order = 30000, ResourceType = typeof(Resources.W88Resource), Name = "Language")]
            public virtual Language Language { get; set; }

            [Display(Order = 31000, ResourceType = typeof(Resources.W88Resource), Name = "OddsStyle")]
            public virtual OddsStyle OddsStyle { get; set; }

            [Display(Order = 32000, ResourceType = typeof(Resources.W88Resource), Name = "Transfers")]
            public virtual ICollection<Transfer> Transfers { get; set; }

            [Display(Order = 33000, ResourceType = typeof(Resources.W88Resource), Name = "BetHistoryLiveCasinoes")]
            public virtual ICollection<BetHistoryLiveCasino> BetHistoryLiveCasinoes { get; set; }

            [Display(Order = 34000, ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySlots")]
            public virtual ICollection<BetHistorySlot> BetHistorySlots { get; set; }

            [Display(Order = 35000, ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySportsBooks")]
            public virtual ICollection<BetHistorySportsBook> BetHistorySportsBooks { get; set; }
        }
    }
}