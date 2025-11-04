namespace DataModels.VendorBMCModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "ErrorList")]
    [MetadataType(typeof(Metadata.MetaBMCError_List))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCError_List
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCError_List
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "Code")]
            public int Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "APILog")]
            public virtual ICollection<BMCAPILog> APILogs { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "LogReturnException")]
            public virtual ICollection<BMCLogReturnException> LogReturnExceptions { get; set; }
        }
    }
}