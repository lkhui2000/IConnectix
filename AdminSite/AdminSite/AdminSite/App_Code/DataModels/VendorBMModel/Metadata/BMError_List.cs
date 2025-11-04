namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "Error_List")]
    [MetadataType(typeof(Metadata.MetadataBMError_List))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMError_List
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBMError_List
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "Code")]
            public int Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "APILog")]
            public virtual ICollection<BMAPILog> APILogs { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMResource), Name = "Balance")]
            public virtual ICollection<BMBalance> Balances { get; set; }

             [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.BMResource), Name = "BetHistory")]
            public virtual ICollection<BMBetHistory_Lottery> BetHistory_Lottery { get; set; }

             [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.BMResource), Name = "LogReturnExceptions")]
            public virtual ICollection<BMLogReturnException> LogReturnExceptions { get; set; }

             [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BMResource), Name = "Transfer")]
            public virtual ICollection<BMTransfer> Transfers { get; set; }
        }
    }
}