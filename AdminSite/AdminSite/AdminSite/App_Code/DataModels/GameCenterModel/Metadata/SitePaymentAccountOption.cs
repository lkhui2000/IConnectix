namespace DataModels.GameCenterModel
{
    using DynamicData;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Data.Entity;
    using System.Linq;


    [MetadataType(typeof(Metadata.MetaSitePaymentAccountOption))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "SitePaymentAccountOption")]
    [AllowInsert(Authorizations.Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption)]
    [AllowUpdate(Authorizations.Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption)]
    [AllowDelete(Authorizations.Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption)]
    [AllowNavigation(Authorizations.Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption, Authorizations.Admin_Site_SiteProperties_SitePaymentAccountOption_ViewSitePaymentAccountOption)]
    public partial class SitePaymentAccountOption : IAuditable
    {
        public override string ToString()
        {
            return this.Name;
        }


        //public static IQueryable<Member> FilterMembers(IQueryable<Member> query, Member member, List<IObservable> subjects)
        //{
        //    return query;
        //}
    }

    namespace Metadata
    {



        [DisplayColumn("Name", "Name", false)]
        [CustomValidation(typeof(MetaSitePaymentAccountOption), "ValidateSitePaymentAccountOption")]
        public abstract class MetaSitePaymentAccountOption
        {
            
            public int ID { get; set; }


            [FilterUIHint("Contains")]
            [MyRequired]
            [UIHint("Text", null, UIHintParams.TextFull, true)]
            [Display(Order = 10000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "Name")]
            public string Name { get; set; }




            [MyRequired]
            [Display(Order = 20000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }




            [Display(Order = 23000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "Active")]
            public bool Active { get; set; }




            [Display(Order = 27000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "IsDefault")]
            public bool IsDefault { get; set; }



            [MyRequired]
            [ObserveColumns("Site")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaSitePaymentAccountOption)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentAccount"
                )]
            
            [Display(Order = 30000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "PaymentAccount")]
            public virtual PaymentAccount PaymentAccount { get; set; }
            public int PaymentAccountID { get; set; }



            [ObserveColumns("Site")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyEditNotSetMeansAll, true
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaSitePaymentAccountOption)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_Currency"
                )]
            [Display(Order = 35000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }




            [MyRequired]
            [ObserveColumns("PaymentAccount")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaSitePaymentAccountOption)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentType"
                )]
            [Display(Order = 40000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "PaymentType")]
            public virtual PaymentType PaymentType { get; set; }
            public string PaymentTypeCode { get; set; }




            [MyRequired]
            [CurrencyFormat]
            [Display(Order = 50000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "AmountMin")]
            public Nullable<decimal> AmountMin { get; set; }




            [MyRequired]
            [CurrencyFormat]
            [Display(Order = 60000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "AmountMax")]
            public Nullable<decimal> AmountMax { get; set; }








            [Display(Order = 85000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "Tags")]
            public virtual ICollection<Tag> Tags { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 90000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "Remark")]
            public string Remark { get; set; }

            


            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 100000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 110000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 120000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 130000, ResourceType = typeof(Resources.SitePaymentAccountOptionResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }


            
            
            //[ScaffoldColumn(false)]
            //public virtual ICollection<Member> Members { get; set; }




            #region Customs Validations
            public static ValidationResult ValidateSitePaymentAccountOption(SitePaymentAccountOption option, ValidationContext context)
            {
                using (var c = new DataModels.GameCenterModel.BackOfficeGameCenterDataContext())
                {
                    var count = c.SitePaymentAccountOptions.Where(x => x.Name == option.Name && x.SiteName == option.SiteName && x.ID != option.ID).Count();
                    if (count > 0)
                        return new ValidationResult(Resources.SitePaymentAccountOptionResource.Validation_NameRepeated, new List<string>() { "Name" });
                }

                if (option.AmountMin >= option.AmountMax)
                    return new ValidationResult(Resources.SitePaymentAccountOptionResource.Validation_AmountMaxLessThanAmountMin, new List<string>() { "AmountMin", "AmountMax" });

                return ValidationResult.Success;
            }

            #endregion


            #region ForeignKeyPopulation functions
            public static IQueryable<PaymentAccount> ForeignKeyPopulation_PaymentAccount(IQueryable<PaymentAccount> query, PaymentAccount paymentAccount, List<IObservable> subjects)
            {
                var filter = query;

                var site = subjects.GetObservableValue<Site>("Site");

                if (site != null)
                    filter = filter.Where(x => x.Sites.Any(y => y.Name == site.Name));


                return filter;
            }


            public static IQueryable<Currency> ForeignKeyPopulation_Currency(IQueryable<Currency> query, Currency paymentAccount, List<IObservable> subjects)
            {
                var filtered = query;

                var site = subjects.GetObservableValue<Site>("Site");

                if (site != null)
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));

                return filtered;

            }


            public static IQueryable<PaymentType> ForeignKeyPopulation_PaymentType(IQueryable<PaymentType> query, PaymentType paymentType, List<IObservable> subjects)
            {
                var filtered = query;

                var paymentAccount = subjects.GetObservableValue<PaymentAccount>("PaymentAccount");

                if (paymentAccount != null)
                    filtered = filtered.Where(x => (x.Code == "FundIn" && (paymentAccount.SupportFundIn ?? false)) || (x.Code == "FundOut" && (paymentAccount.SupportFundOut ?? false)));

                return filtered;
            }

            #endregion


            #region Observer Notification Functions

            //public static void SiteChanged_NotifyPaymentAccount(ObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
            //{
                
            //}

            #endregion

        }
    }



}