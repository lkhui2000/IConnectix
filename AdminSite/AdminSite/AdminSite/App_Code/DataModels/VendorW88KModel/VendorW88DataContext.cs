namespace DataModels.VendorW88KModel
{
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;


    [ExportMetaModel(typeof(DbContext), ModelName = "VendorW88K")]
    public partial class VendorW88KDataContext 
    {
    }
}
