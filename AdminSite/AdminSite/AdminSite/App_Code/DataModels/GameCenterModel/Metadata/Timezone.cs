namespace DataModels.GameCenterModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    

    [LocalizeDisplayName(ResourceType=typeof(Resources.TimezoneResource), Name="Timezone")]
    [MetadataType(typeof(Metadata.MetaTimezone))]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    public partial class Timezone : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        //[ScaffoldTable(false)]
        public partial class MetaTimezone 
        {
            [FilterUIHint("Contains")]
            [UIHint("Text", null,
                UIHintParams.TextFull, true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.TimezoneResource), Name = "Name")]
            public string Name { get; set; }



            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.TimezoneResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }


            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.TimezoneResource), Name = "Offset")]
            public int Offset { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccount> PaymentAccounts { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Site> Sites { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccount> VendorAccounts { get; set; }
        }
    }
}