namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    [MetadataType(typeof(Metadata.MetaSiteDomain))]
    [AllowInsert(Authorizations.Admin_Support_Site_SiteDomain_ViewCreateEditDeleteSiteDomain)]
    [AllowUpdate(Authorizations.Admin_Support_Site_SiteDomain_ViewCreateEditDeleteSiteDomain)]
    [AllowDelete(Authorizations.Admin_Support_Site_SiteDomain_ViewCreateEditDeleteSiteDomain)]
    public partial class SiteDomain
    {
        public override string ToString()
        {
            return Domain;
        }
    }

    namespace Metadata
    {
        public partial class MetaSiteDomain
        {
            

            [MyRequiredSelect]
            [Display(Order = 100, ResourceType = typeof(Resources.SiteDomainResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }



            [MyRequired]
            [FilterUIHint("Contains")]
            [RegularExpression(@"^[\S]*$", ErrorMessageResourceType = typeof(Resources.SiteDomainResource), ErrorMessageResourceName = "Validation_Domain")]
            [Display(Order = 200, ResourceType = typeof(Resources.SiteDomainResource), Name = "Domain")]
            public string Domain { get; set; }


            [FilterUIHint("DateRange")]
            [UIHint("Date")]
            [DisplayFormat( DataFormatString="{0:yyyy-MM-dd}")]
            [Display(Order = 300, ResourceType = typeof(Resources.SiteDomainResource), Name = "ExpiryDate")]
            public Nullable<System.DateTime> ExpiryDate { get; set; }



            [FilterUIHint("Contains")]
            [UIHint("Text", null
                , UIHintParams.TextFull, true
                , UIHintParams.TextRows, 5
                )]
            [Display(Order = 400, ResourceType = typeof(Resources.SiteDomainResource), Name = "Remarks")]
            public string Remarks { get; set; }



        }

    }
}