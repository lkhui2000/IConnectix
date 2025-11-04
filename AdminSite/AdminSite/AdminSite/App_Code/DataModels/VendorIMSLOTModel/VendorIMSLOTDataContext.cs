namespace DataModels.VendorIMSLOTModel
{
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;


    [ExportMetaModel(typeof(DbContext), ModelName = "VendorIMSLOT")]
    public partial class VendorIMSLOTDataContext 
    { 
    }
}
