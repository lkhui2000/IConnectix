using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;


namespace DataModels.VendorPTModel
{


    [ExportMetaModel(typeof(DbContext), ModelName = "VendorPT")]
    public partial class VendorPTDataContext
    {
    }
}