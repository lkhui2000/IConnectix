namespace DataModels.ApplicationIdentityModel
{
    using DataModels.ApplicationIdentityModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.AspNetRoleResource), Name = "AspNetRole")]
    [MetadataType(typeof(MetaAspNetRole))]
    public partial class AspNetRole
    {
        public override string ToString()
        {
            return this.Name;
        }
    }


    namespace Metadata
    {
        [ReadOnly(true)]
        public abstract class MetaAspNetRole
        {
            [ScaffoldColumn(false)]
            [Display(Order=1000, ResourceType=typeof(Resources.AspNetRoleResource), Name="Id")]
            public string Id { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.AspNetRoleResource), Name = "Name")]
            public string Name { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.AspNetRoleResource), Name = "ApplicationName")]
            public string ApplicationName { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.AspNetRoleResource), Name = "Discriminator")]
            public string Discriminator { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.AspNetRoleResource), Name = "Selectable")]
            public Nullable<bool> Selectable { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.AspNetRoleResource), Name = "AspNetUsers")]
            public virtual ICollection<AspNetUser> AspNetUsers { get; set; }
        }
    }
}