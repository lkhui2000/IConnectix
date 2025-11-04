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

    [MetadataType(typeof(Metadata.MetaError))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Error
    {

    }


    namespace Metadata
    {

        public abstract class MetaError {

            [ScaffoldColumn(false)]
            public int ID { get; set; }

            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "ErrorCode")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "ErrorMessage")]
            public string Message { get; set; }
        }
        
    }
}