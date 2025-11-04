namespace DataModels.VendorBM1Model
{
    using DynamicData.WebControls;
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

    [MetadataType(typeof(Metadata.MetadataBM1Error_List))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "Error_List")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1Error_List
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBM1Error_List
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "Code")]
            public int Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "Description")]
            public string Desicription { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "APILog")]
            public virtual ICollection<BM1APILog> APILogs { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "Balance")]
            public virtual ICollection<BM1Balance> Balances { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BM1Resource), Name = "BetHistory")]
            public virtual ICollection<BM1BetHistory_Lottery> BetHistory_Lottery { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BM1Resource), Name = "LogReturnException")]
            public virtual ICollection<BM1LogReturnException> LogReturnExceptions { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BM1Resource), Name = "Transfer")]
            public virtual ICollection<BM1Transfer> Transfers { get; set; }
        }
    }
}