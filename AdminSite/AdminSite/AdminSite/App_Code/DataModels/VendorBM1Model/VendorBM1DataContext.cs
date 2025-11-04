namespace DataModels.VendorBM1Model
{
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;


    [ExportMetaModel(typeof(DbContext), ModelName = "VendorBM1")]
    public partial class VendorBM1DataContext 
    { 
    }
}
