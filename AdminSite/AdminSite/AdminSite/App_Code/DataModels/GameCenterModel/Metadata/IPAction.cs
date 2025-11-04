namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IPActionResource), Name = "IPAction")]
    [MetadataType(typeof(MetaIPAction))]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    [AllowInsert(false)]
    [AllowNavigation(false)]

    public partial class IPAction : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        } 
    }

    namespace Metadata
    {

        public abstract class MetaIPAction
        {


            [Display(Order = 1000, ResourceType = typeof(Resources.IPActionResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.IPActionResource), Name = "Name")]
            public string Name { get; set; }



            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.IPActionResource), Name = "Names")]
            public string Names { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<IPRecord> IPRecords { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IPRecordSummary> IPRecordSummaries { get; set; }
        }
    }
}