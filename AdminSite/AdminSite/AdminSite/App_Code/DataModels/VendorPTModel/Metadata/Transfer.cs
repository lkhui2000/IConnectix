namespace DataModels.VendorPTModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaTransfer))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Transfer
    {

    }


    namespace Metadata
    {

        public abstract class MetaTransfer {

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "MemberCode")]
            public string MemberCode { get; set; }

            [FilterUIHint("NumberRange")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "TransactionStatus")]
            public int TransactionStatus { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "RefID")]
            public string ReferenceID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "PTRefID")]
            public string PTReferenceID { get; set; }

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string CreatedBy { get; set; }

            [ScaffoldColumn(false)]
            public System.DateTime UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string UpdatedBy { get; set; }

            [ScaffoldColumn(false)]
            public virtual Member Member { get; set; }

        }
        
    }
}