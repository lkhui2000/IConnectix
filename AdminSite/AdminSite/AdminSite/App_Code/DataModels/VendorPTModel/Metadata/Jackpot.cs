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

    [MetadataType(typeof(Metadata.MetaJackpot))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Jackpot
    {

    }


    namespace Metadata
    {

        public abstract class MetaJackpot {

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "JackpotCode")]
            public string Code { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "JackpotGroupCode")]
            public string JackpotGroupCode { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "CurrencyCode")]
            public string Currency { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "TimeStamp")]
            public string TimeStamp { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.PTResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string CreatedBy { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string UpdatedBy { get; set; }

            public byte[] Version { get; set; }
        }
        
    }
}