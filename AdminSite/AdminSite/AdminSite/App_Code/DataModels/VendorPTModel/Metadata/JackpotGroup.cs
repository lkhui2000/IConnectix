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

    [MetadataType(typeof(Metadata.MetaJackpotGroup))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class JackpotGroup
    {

    }


    namespace Metadata
    {

        public abstract class MetaJackpotGroup {

            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "JackpotGroupCode")]
            public string Code { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "JackpotGameCode")]
            public string JackpotGameCode { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "GameCode")]
            public string GameCode { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "JackpotName")]
            public string JackpotName { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "BetSize")]
            public string BetSize { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string CreatedBy { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string UpdatedBy { get; set; }
        }
        
    }
}