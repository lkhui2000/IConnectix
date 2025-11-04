namespace DataModels.VendorBMCModel
{
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;


    [ExportMetaModel(typeof(DbContext), ModelName = "VendorBMC")]
    public partial class VendorBMCDataContext 
    { 
    }
}
