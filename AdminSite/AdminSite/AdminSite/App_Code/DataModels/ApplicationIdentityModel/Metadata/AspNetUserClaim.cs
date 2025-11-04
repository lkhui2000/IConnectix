namespace DataModels.ApplicationIdentityModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    [MetadataType(typeof(Metadata.MetaAspNetUserClaim))]
    public partial class AspNetUserClaim
    {
    }

    namespace Metadata
    {
        [ScaffoldTable(false)]
        public abstract class MetaAspNetUserClaim
        {
            public int Id { get; set; }
            public string UserId { get; set; }
            public string ClaimType { get; set; }
            public string ClaimValue { get; set; }

            public virtual AspNetUser AspNetUser { get; set; }
        }
    }
}