namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using Resources;
    using System.Data.Entity;
    using IConnectix.CommonLibrary.DynamicData;




    [LocalizeDisplayName(ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "PaymentAccountFee")]
    [MetadataType(typeof(Metadata.MetaPaymentAccountFee))]
    [ShowListPage(false)]
    public partial class PaymentAccountFee : IAuditable, IObjectSavingChangeObserver 
    {
        public override string ToString()
        {
            string format = "{0} {1}:{2}, {3}:{4}, {5}:{6} ";
            return string.Format(format,
                this.RangeFormat(),
                (this.FeeType == "Rate" ? PaymentAccountFeeResource.FeeRate : PaymentAccountFeeResource.FeeAmount),
                (this.FeeType == "Rate" ? this.FeeRate ?? 0 : this.FeeAmount ?? 0),
                PaymentAccountFeeResource.Currency,
                (this.Currency != null ? this.Currency.ToString() : Resources.CommonControlKeywordResource.DropdownAll),
                PaymentAccountFeeResource.Bank,
                (this.Bank != null ? this.Bank.ToString() : Resources.CommonControlKeywordResource.DropdownAll)
                );
        }

        protected string RangeFormat()
        {
            return string.Format("( {0}, {1} ]", this.AmountMin ?? 0, this.AmountMax ?? 1000000);
        }

        public static ValidationResult CheckFeeTypeFillUp(PaymentAccountFee fee, ValidationContext context)
        {
            if (fee.FeeType.ToLower() == "rate" && fee.FeeRate == null) return new ValidationResult(PaymentAccountFeeResource.Validation_FeeRateNotFillUp, new List<string>() { "FeeRate" });

            if (fee.FeeType.ToLower() == "fixed" && fee.FeeAmount == null) return new ValidationResult(PaymentAccountFeeResource.Validation_FeeAmountNotFillUp, new List<string>() { "FeeAmount" });

            return ValidationResult.Success;
        }


        public void InformSavingChange(EntityState state)
        {
            if (state == EntityState.Added)
                this.Active = true;
        }
    }


    namespace Metadata
    {
        [CustomValidation(typeof(PaymentAccountFee), "CheckFeeTypeFillUp")]
        public abstract class MetaPaymentAccountFee
        {
            public int ID { get; set; }


            
            [Editable(false, AllowInitialValue=true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "PaymentAccount")]
            public virtual PaymentAccount PaymentAccount { get; set; }



            [MyRequired]
            [Display(Order = 2000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "Fee")]
            public virtual Fee Fee { get; set; }
            public string FeeType { get; set; }





            [UIHint("ForeignKey", null,
                UIHintParams.ForeignKeyEditNotSetMeansAll, true)]
            [Display(Order = 3000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }




            [UIHint("ForeignKey", null,
                UIHintParams.ForeignKeyEditNotSetMeansAll, true)]
            [Display(Order = 4000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }




            [DisplayFormat(DataFormatString = "{0:N2}")]
            [Display(Order = 5000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "AmountMin")]
            public Nullable<decimal> AmountMin { get; set; }




            [DisplayFormat(DataFormatString="{0:N2}")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "AmountMax")]
            public Nullable<decimal> AmountMax { get; set; }



            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 7000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "FeeRate")]
            public Nullable<decimal> FeeRate { get; set; }




            [DisplayFormat(DataFormatString = "{0:N2}")]
            [Display(Order = 8000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "FeeAmount")]
            public Nullable<decimal> FeeAmount { get; set; }




            [HideColumnIn(PageTemplate.Insert)]
            [DefaultValue(true)]
            [Display(Order = 9000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "Active")]
            public bool Active { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Editable(false, AllowInitialValue = false)]
            [Display(Order = 10000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Editable(false, AllowInitialValue = false)]
            [Display(Order = 11000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Editable(false, AllowInitialValue = false)]
            [Display(Order = 12000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Editable(false, AllowInitialValue = false)]
            [Display(Order = 13000, ResourceType = typeof(Resources.PaymentAccountFeeResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }







            [MyRequired]
            public int PaymentAccountID { get; set; }


            [ScaffoldColumn(false)]
            public string CurrencyCode { get; set; }


            [ScaffoldColumn(false)]
            public string BankCode { get; set; }




        }
    }
}