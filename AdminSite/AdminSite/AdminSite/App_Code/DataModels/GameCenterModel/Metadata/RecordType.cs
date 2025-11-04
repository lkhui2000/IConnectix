namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.RecordTypeResource), Name = "RecordType")]
    [MetadataType(typeof(MetaRecordType))]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]

    public partial class RecordType : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }


    namespace Metadata
    {

        public abstract class MetaRecordType
        {


            [Display(Order = 1000, ResourceType = typeof(Resources.RecordTypeResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.RecordTypeResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.RecordTypeResource), Name = "Names")]
            public string Names { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistory> BetHistories { get; set; }
        }
    }
}
