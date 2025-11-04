namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaPaymentAccountBankCurrency))]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    [AllowDelete(false)]
    public partial class PaymentAccountBankCurrency
    {
        public override string ToString()
        {
            return string.Format("{0} - {1}", this.Currency.Code, this.Bank);
        }
    }

    namespace Metadata
    {

        public partial class MetaPaymentAccountBankCurrency
        {
            public int PaymentAccountID { get; set; }
            public string BankCode { get; set; }
            public string CurrencyCode { get; set; }

            public virtual Bank Bank { get; set; }
            public virtual Currency Currency { get; set; }

            [ScaffoldColumn(false)]
            public virtual PaymentAccount PaymentAccount { get; set; }
        }


    }
}