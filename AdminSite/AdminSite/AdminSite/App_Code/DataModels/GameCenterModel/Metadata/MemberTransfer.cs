namespace DataModels.GameCenterModel
{
    using DynamicData;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;


    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberTransferResource), Name = "MemberTransfer")]
    [MetadataType(typeof(Metadata.MetaMemberTransfer))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowNavigation(Authorizations.Admin_Site_MemberTransfer_ViewMemberTransfer)]
    public partial class MemberTransfer : IAuditable
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.ID);
        }
    }


    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaMemberTransfer
        {


            [FilterUIHint("MultipleWhere")]
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:0000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.MemberTransferResource), Name = "ID")]
            public long ID { get; set; }




            [Display(Order = 2000, ResourceType = typeof(Resources.MemberTransferResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }



            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 3000, ResourceType = typeof(Resources.MemberTransferResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public Nullable<int> MemberID { get; set; }





            [Display(Order = 4000, ResourceType = typeof(Resources.MemberTransferResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }


            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.MemberTransferResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }




            [ObserveFilters("Site")]
            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaMemberTransfer)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterForeignKeyPopulation_VendorAccounts"
                )]
            [Display(Order = 6000, ResourceType = typeof(Resources.MemberTransferResource), Name = "VendorAccountFrom")]
            public virtual VendorAccount VendorAccountFrom { get; set; }
            public string VendorAccountNameFrom { get; set; }






            [ObserveFilters("Site")]      
            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaMemberTransfer)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterForeignKeyPopulation_VendorAccounts"
                )]
            [Display(Order = 7000, ResourceType = typeof(Resources.MemberTransferResource), Name = "VendorAccountTo")]
            public virtual VendorAccount VendorAccountTo { get; set; }
            public string VendorAccountNameTo { get; set; }





            [Display(Order = 8000, ResourceType = typeof(Resources.MemberTransferResource), Name = "MemberTransferStatus")]
            public virtual MemberTransferStatus MemberTransferStatus { get; set; }
            public string MemberTransferStatusCode { get; set; }





            [Display(Order = 10000, ResourceType = typeof(Resources.MemberTransferResource), Name = "VendorAccountTransfers")]

            public virtual ICollection<VendorAccountTransfer> VendorAccountTransfers { get; set; }




            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From6MonthAgo
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                , FilterHintParams.DateRangeIncludeTime, true
                //, FilterHintParams.DateRangeRequired, true
                //, FilterHintParams.DateRangeMonthRange, 6
                )]
            [Editable(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 15000, ResourceType = typeof(Resources.MemberTransferResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16000, ResourceType = typeof(Resources.MemberTransferResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 17000, ResourceType = typeof(Resources.MemberTransferResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 18000, ResourceType = typeof(Resources.MemberTransferResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }






            #region FilterForeignKeyPopulation functions
            

            public static IQueryable<VendorAccount> FilterForeignKeyPopulation_VendorAccounts(IQueryable<VendorAccount> query, VendorAccount account, List<IObservable> subjects)
            {
                var filtered = query;

                filtered = filtered.Where(x => x.VendorCode != "HOST" || x.IsMemberTransferable == true);

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }

                return filtered;
            }


            #endregion

        }
    }
    
}