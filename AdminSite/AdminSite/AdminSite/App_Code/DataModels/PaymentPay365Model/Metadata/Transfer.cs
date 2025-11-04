namespace DataModels.PaymentPay365Model
{
    using DataModels.PaymentPay365Model.Metadata;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(MetaTransfer))]
    public partial class Transfer
    {
        public override string ToString()
        {
            return base.ToString();
        }
    }

    namespace Metadata
    {
        public abstract class MetaTransfer
        {
            public int ID { get; set; }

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

            public string ResponseParam { get; set; }

            public string StatusCode { get; set; }

            public string StatusDesc { get; set; }

            public string ClientIP { get; set; }

            public Nullable<System.DateTime> CreatedDate { get; set; }

            public string CreatedBy { get; set; }

            public Nullable<System.DateTime> UpdatedDate { get; set; }

            public string UpdatedBy { get; set; }

            public virtual Account Account { get; set; }
            public virtual Bank Bank { get; set; }
            public virtual Currency Currency { get; set; }
            public virtual Status Status { get; set; }
            public virtual ICollection<TransferLog> TransferLogs { get; set; }
        }
    }
}