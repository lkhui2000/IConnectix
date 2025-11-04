namespace DataModels.VendorW88Model
{
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;


    [ExportMetaModel(typeof(DbContext), ModelName = "VendorW88")]
    public partial class VendorW88DataContext 
    {
    }
}
