namespace DataModels.ApplicationIdentityModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaAspNetUserLogin))]
    public partial class AspNetUserLogin
    {
    }

    namespace Metadata
    {

        [ScaffoldTable(false)]
        public abstract class MetaAspNetUserLogin
        {
            public string LoginProvider { get; set; }
            public string ProviderKey { get; set; }
            public string UserId { get; set; }

            public virtual AspNetUser AspNetUser { get; set; }
        }
    }
}
