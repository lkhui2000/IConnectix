namespace DataModels.VendorAGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "Currency")]
    [MetadataType(typeof(Metadata.MetaAGCurrency))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class Currency { }

    namespace Metadata
    {
        public abstract class MetaAGCurrency
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "CurrencyCode")]
            public string CurrencyCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "CurrencyName")]
            public string CurrencyName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "BetRecords")]
            public virtual ICollection<BetRecord> BetRecords { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "Members")]
            public virtual ICollection<Member> Members { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "EGamesBetRecords")]
            public virtual ICollection<EGamesBetRecord> EGamesBetRecords { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "TransferRecords")]
            public virtual ICollection<TransferRecord> TransferRecords { get; set; }
        }
    }
}