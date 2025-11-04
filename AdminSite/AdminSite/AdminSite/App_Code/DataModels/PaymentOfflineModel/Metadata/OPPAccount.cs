
namespace DataModels.PaymentOfflineModel
{
    using DataModels.PaymentOfflineModel.Metadata;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [MetadataType(typeof(MetaOPPAccount))]
    public partial class OPPAccount : IAuditable
    {

    }

    namespace Metadata
    {

        public abstract class MetaOPPAccount
        {
            public string Name { get; set; }

            public string MerchantCode { get; set; }

            public string SecurityCode { get; set; }

            public string SubmitURL { get; set; }

            public string CreatedBy { get; set; }

            public Nullable<System.DateTime> CreatedDate { get; set; }

            public string UpdatedBy { get; set; }

            public Nullable<System.DateTime> UpdatedDate { get; set; }

            public string Remark { get; set; }

            public bool Active { get; set; }

            public virtual ICollection<OPPTransfer> Transfers { get; set; }
        }
    }
}
