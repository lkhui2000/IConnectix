namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.NationResource), Name = "Nation")]
    [MetadataType(typeof(Metadata.MetaNation))]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    public partial class Nation : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {


        public abstract partial class MetaNation
        {
            
            [Display(Order = 1000, ResourceType = typeof(Resources.NationResource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.NationResource), Name = "Name")]
            public string Name { get; set; }

            [FilterUIHint("Contains")]
            [UIHint("Names")]
            [Display(Order = 1000, ResourceType = typeof(Resources.NationResource), Name = "Names")]
            public string Names { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBankAccount> MemberBankAccounts { get; set; }
        }
    }
}