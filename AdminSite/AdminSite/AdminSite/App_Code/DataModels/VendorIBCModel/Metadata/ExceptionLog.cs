namespace DataModels.VendorIBCModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "ExceptionLog")]
    [MetadataType(typeof(Metadata.MetaExceptionLog))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class ExceptionLog
    {
    }

    namespace Metadata
    {
        public partial class MetaExceptionLog
        {
            public int ExceptionID { get; set; }

            public string Message { get; set; }

            public string CatchedLocation { get; set; }

            public Nullable<System.DateTime> CreatedDate { get; set; }
        }
    }
}