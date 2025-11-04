namespace DataModels.PaymentOfflineModel
{
    using DataModels.PaymentOfflineModel.Metadata;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(MetaOPPTransfer))]
    public partial class OPPTransfer
    {

    }

    namespace Metadata
    {

        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaOPPTransfer
        {
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString="{0:00000}")]
            public long ID { get; set; }

            public string AccountName { get; set; }

            public Nullable<decimal> Amount { get; set; }

            public string CurrencyCode { get; set; }

            public string CustomerID { get; set; }

            public string RefID { get; set; }

            public string EncryptedSign { get; set; }

            public Nullable<System.DateTime> TransactionDate { get; set; }

            public string BackReturnURL { get; set; }

            public string FrontReturnURL { get; set; }

            public Nullable<System.Guid> UID { get; set; }

            public string Languague { get; set; }

            public string BankCode { get; set; }

            public string Remark { get; set; }

            public string DetailSubmit { get; set; }

            public string ResponseParams { get; set; }

            public string StatusCode { get; set; }

            public string ClientIP { get; set; }

            public Nullable<System.DateTime> CreatedDate { get; set; }

            public string CreatedBy { get; set; }

            public Nullable<System.DateTime> UpdatedDate { get; set; }

            public string UpdatedBy { get; set; }

            public virtual OPPCurrency Currency { get; set; }
            public virtual OPPStatus Status { get; set; }
            public virtual ICollection<OTransferLog> TransferLogs { get; set; }
            public virtual OPPAccount Account { get; set; }
            public virtual OPPBank Bank { get; set; }
        }
    }
}