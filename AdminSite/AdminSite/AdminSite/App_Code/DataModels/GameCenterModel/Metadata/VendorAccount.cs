namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    [MetadataType(typeof(Metadata.MetaVendorAccount))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.VendorAccountResource), Name = "VendorAccount")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class VendorAccount
    {
        public override string ToString()
        {
            return string.Format("{0} - {1}{2}", this.Vendor, this.Name, (this.Active ?? false) ? "" : " (Disabled)");
        }
    }

    namespace Metadata
    {
        [EntityUIHint("Tabs")]
        public partial class MetaVendorAccount
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.VendorAccountResource), Name = "Name")]
            public string Name { get; set; }



            [Display(Order = 2000, ResourceType = typeof(Resources.VendorAccountResource), Name = "Vendor")]
            public virtual Vendor Vendor { get; set; }
            public string VendorCode { get; set; }




            [Display(Order = 3000, ResourceType = typeof(Resources.VendorAccountResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            [Display(Order = 4000, ResourceType = typeof(Resources.VendorAccountResource), Name = "Remarks")]
            public string Remarks { get; set; }


            [Display(Order = 5000, ResourceType = typeof(Resources.VendorAccountResource), Name = "SupportWebSite")]
            public Nullable<bool> SupportWebSite { get; set; }


            [Display(Order = 6000, ResourceType = typeof(Resources.VendorAccountResource), Name = "SupportMobile")]
            public Nullable<bool> SupportMobile { get; set; }


            [Display(Order = 7000, ResourceType = typeof(Resources.VendorAccountResource), Name = "IsGameAccount")]
            public Nullable<bool> IsGameAccount { get; set; }



            [Display(Order = 8000, ResourceType = typeof(Resources.VendorAccountResource), Name = "IsMemberTransferable")]
            public Nullable<bool> IsMemberTransferable { get; set; }



            [Display(Order = 9000, ResourceType = typeof(Resources.VendorAccountResource), Name = "IsMemberViewable")]
            public Nullable<bool> IsMemberViewable { get; set; }




            [Display(Order = 10000, ResourceType = typeof(Resources.VendorAccountResource), Name = "Sites")]
            public virtual ICollection<Site> Sites { get; set; }




            [Display(Order = 11000, ResourceType = typeof(Resources.VendorAccountResource), Name = "Timezone")]
            public virtual Timezone Timezone { get; set; }
            public Nullable<int> TimezoneOffset { get; set; }



            [Display(Order = 11000, ResourceType = typeof(Resources.VendorAccountResource), Name = "FiscalTimeOffset")]
            public Nullable<int> FiscalTimeOffset { get; set; }


            [Display(Order = 11500, ResourceType = typeof(Resources.VendorAccountResource), Name = "AllowDecimal")]
            public Nullable<bool> AllowDecimal { get; set; }


            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, BetHistoryStatus, RefID, Site, Member, Currency, BetAmount, WonLoss, TransactionDate"
                , UIHintParams.GridViewFilters, "ID, BetHistoryStatus, RefID, Site, Member, Currency, BetAmount, WonLoss, TransactionDate"
                )]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 11000, ResourceType = typeof(Resources.VendorAccountResource), Name = "BetHistories")]
            public virtual ICollection<BetHistory> BetHistories { get; set; }


            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "TransactionDate, Currency, BetAmount, WonLoss, TotalRecord"
                , UIHintParams.GridViewFilters, "TransactionDate, Currency, BetAmount, WonLoss"
                , UIHintParams.GridViewShowActionColumns, false
                )]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 12000, ResourceType = typeof(Resources.VendorAccountResource), Name = "BetHistoryVendorAccountDailySummaries")]
            public virtual ICollection<BetHistoryVendorAccountDailySummary> BetHistoryVendorAccountDailySummaries { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalanceTransaction> MemberBalanceTransactionDebits { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalanceTransaction> MemberBalanceTransactionCredits { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<MemberTransfer> MemberTransfers { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberTransfer> MemberTransfers1 { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccountCurrent> VendorAccountCurrents { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccountTransfer> VendorAccountTransfers { get; set; }



            

            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Rebate> Rebates { get; set; }



            
            

            
            


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalance> MemberBalances { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryMemberDailySummary> BetHistoryMemberDailySummaries { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistorySiteDailySummary> BetHistorySiteDailySummaries { get; set; }

            

        }

    }
}