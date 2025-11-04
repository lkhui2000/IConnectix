namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    [MetadataType(typeof(MetaPaymentFundOutAmountChecking))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "PaymentFundOutAmountChecking")]
    [AllowInsert(Authorizations.Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking)]
    [AllowDelete(Authorizations.Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking)]
    [AllowUpdate(Authorizations.Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking)]
    [AllowNavigation(Authorizations.Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking, Authorizations.Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewPaymentFundOutAmountChecking)]
    public partial class PaymentFundOutAmountChecking : IAuditable
    {
        public override string ToString()
        {
            return string.Format("{0}", this.Name);
        }
    }


    namespace Metadata
    {
        
        [DisplayColumn("Name", "Name", false)]
        public abstract class MetaPaymentFundOutAmountChecking
        {

            #region Properties



            [Display(Order = 10000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "ID")]
            public int ID { get; set; }


            [MyRequired]
            [FilterUIHint("Contains")]
            [UIHint("Text", null
                , UIHintParams.TextFull, true)]
            [MaxLength(50)]
            [Display(Order = 11000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "Name")]
            public string Name { get; set; }



            [MyRequiredSelect]
            [Display(Order = 20000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }







            [ObserveColumns("Site")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyEditNotSetMeansAll, true
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaPaymentFundOutAmountChecking)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_Currency"
                )]
            [Display(Order = 40000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }




            [FilterUIHint("ForeignKey", null)]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyEditNotSetMeansAll, true
                //, UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaPaymentFundOutAmountChecking)
                //, UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_Currency"
                )]
            [Display(Order = 45000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            public string BankCode { get; set; }




            [ObserveColumns("Site")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyEditNotSetMeansAll, true
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaPaymentFundOutAmountChecking)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentAccount"
                )]
            [Display(Order = 50000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "PaymentAccount")]
            public virtual PaymentAccount PaymentAccount { get; set; }
            public Nullable<int> PaymentAccountID { get; set; }



            [MyRequired]
            [CurrencyFormat]
            [Display(Order = 60000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "AmountMin")]
            public Nullable<decimal> AmountMin { get; set; }




            [MyRequired]
            [CurrencyFormat]
            [Display(Order = 70000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "AmountMax")]
            public Nullable<decimal> AmountMax { get; set; }






            [Display(Order = 80000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "ExemptedTags")]
            public virtual ICollection<Tag> ExemptedTags { get; set; }




            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 90000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 100000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 110000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 120000000, ResourceType = typeof(Resources.PaymentFundOutAmountCheckingResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }


            #endregion


            #region ForeignKeyPopulation Functions


            //ForeignKeyPopulation_Currency
            public static IQueryable<Currency> ForeignKeyPopulation_Currency(IQueryable<Currency> query, Currency currency, List<IObservable> subjects)
            {
                var filtered = query;

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null) {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }


                return filtered;
            }

            public static IQueryable<PaymentAccount> ForeignKeyPopulation_PaymentAccount(IQueryable<PaymentAccount> query, PaymentAccount account, List<IObservable> subjects)
            {
                var filtered = query;


                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null) {
                    filtered = filtered.Where(x => x.Sites.Any(z => z.Name == site.Name) && x.SupportFundOut == true);
                }

                return filtered;
            }
            

            #endregion

        }
    }
}