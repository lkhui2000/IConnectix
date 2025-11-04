namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using DataModels.GameCenterModel.Metadata;

    [LocalizeDisplayName(ResourceType = typeof(Resources.DepositMethodResource), Name = "DepositMethod")]
    [MetadataType(typeof(MetaDepositMethod))]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    [AllowNavigation(false)]
    public partial class DepositMethod : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }


    }

    namespace Metadata
    {
        public abstract class MetaDepositMethod
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.DepositMethodResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.DepositMethodResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.DepositMethodResource), Name = "Names")]
            public string Names { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.DepositMethodResource), Name = "EnableInFrontEnd")]
            public bool EnableInFrontEnd { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }
        }
 
    }
}