using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace DataModels.VendorASGModel
{

    [ExportMetaModel(typeof(DbContext), ModelName = "VendorASG")]
    public partial class VendorASGDataContext
    {
    }
}
