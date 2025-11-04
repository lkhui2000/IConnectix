namespace DataModels.VendorIBCModel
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
            public virtual Account Account { get; set; }
            public string AccountName { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "FirstName")]
            public string FirstName { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "LastName")]
            public string LastName { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "UserName")]
            public string UserName { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "OddsType")]
            public virtual OddsType OddsType { get; set; }
            public int OddsTypeID { get; set; }
            
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public int CurrencyID { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.IBCResource), Name = "Locked")]
            public bool IsLocked { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 11000, ResourceType = typeof(Resources.IBCResource), Name = "MaxTransfer")]
            public decimal MaxTransfer { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 12000, ResourceType = typeof(Resources.IBCResource), Name = "MinTransfer")]
            public decimal MinTransfer { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 13000, ResourceType = typeof(Resources.IBCResource), Name = "Balance")]
            public Nullable<decimal> Balance { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 14000, ResourceType = typeof(Resources.IBCResource), Name = "CustomInfo")]
            public string CustomInfo1 { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 15000, ResourceType = typeof(Resources.IBCResource), Name = "CustomInfo")]
            public string CustomInfo2 { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 16000, ResourceType = typeof(Resources.IBCResource), Name = "CustomInfo")]
            public string CustomInfo3 { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 17000, ResourceType = typeof(Resources.IBCResource), Name = "CustomInfo")]
            public string CustomInfo4 { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 18000, ResourceType = typeof(Resources.IBCResource), Name = "CustomInfo")]
            public string CustomInfo5 { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 19000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 20000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 21000, ResourceType = typeof(Resources.IBCResource), Name = "AuthenticateToken")]
            public string AuthenticateToken { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 22000, ResourceType = typeof(Resources.IBCResource), Name = "AuthenticateDate")]
            public Nullable<System.DateTime> AuthenticateDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.IBCResource), Name = "APICall")]
            public virtual ICollection<APICall> APICalls { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.IBCResource), Name = "CheckBalance")]
            public virtual ICollection<CheckBalance> CheckBalances { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 25000, ResourceType = typeof(Resources.IBCResource), Name = "Transfer")]
            public virtual ICollection<Transfer> Transfers { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 26000, ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryBetCasinoDetail")]
            public virtual ICollection<BetHistoryBetCasinoDetail> BetHistoryBetCasinoDetails { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 27000, ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryBetDetail")]
            public virtual ICollection<BetHistoryBetDetail> BetHistoryBetDetails { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 28000, ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryBetHorseDetail")]
            public virtual ICollection<BetHistoryBetHorseDetail> BetHistoryBetHorseDetails { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 29000, ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryBetLiveCasinoDetail")]
            public virtual ICollection<BetHistoryBetLiveCasinoDetail> BetHistoryBetLiveCasinoDetails { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 30000, ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryBetNumberDetail")]
            public virtual ICollection<BetHistoryBetNumberDetail> BetHistoryBetNumberDetails { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 31000, ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryBetVirtualSportDetail")]
            public virtual ICollection<BetHistoryBetVirtualSportDetail> BetHistoryBetVirtualSportDetails { get; set; }
        }
    }
}