namespace DataModels.GameCenterModel
{

    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaPayment))]
    public partial class Payment
    {
        public override string ToString()
        {
            return base.ToString();
        }
    }


    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public partial class MetaPayment
        {
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString="{0:000000}")]
            [Display(Order=1000, ResourceType=typeof(Resources.FundInPaymentResource), Name="ID")]
            public long ID { get; set; }


            [ScaffoldColumn(false)]
            public string SiteName { get; set; }


            [ScaffoldColumn(false)]
            public Nullable<int> PaymentAccountID { get; set; }


            [ScaffoldColumn(false)]
            public Nullable<int> MemberID { get; set; }

            [CurrencyFormat]
            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }


            [ScaffoldColumn(false)]
            public string BankCode { get; set; }


            [ScaffoldColumn(false)]
            public string CurrencyCode { get; set; }


            [ScaffoldColumn(false)]
            public string PaymentStatusCode { get; set; }

            [CurrencyFormat]
            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Fee")]
            public Nullable<decimal> Fee { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UID")]
            public Nullable<System.Guid> UID { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "ReturnURLFront")]
            public string ReturnURLFront { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "ReturnURLBack")]
            public string ReturnURLBack { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "ClientIP")]
            public string ClientIP { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }

            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }

            //[Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "PaymentAccount")]
            //public virtual PaymentAccount PaymentAccount { get; set; }

            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "PaymentStatus")]
            public virtual PaymentStatus PaymentStatus { get; set; }

        }

    }

}
