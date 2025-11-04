namespace DataModels.GameCenterModel
{
    
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.LanguageResource), Name = "Language")]
    [AllowNavigation(false)]
    [MetadataType(typeof(Metadata.MetaLanguage))]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    public partial class Language : ICultureNamable
    {
        public override string ToString()
        {
            return String.Format("{0}({1})", this.GetCultureName(), this.Code);
        }
    }

    namespace Metadata 
    {

        public partial class MetaLanguage 
        {
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.LanguageResource), Name = "Code")]
            public string Code { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.LanguageResource), Name = "Name")]
            public string Name { get; set; }


            [FilterUIHint("Contains")]
            [UIHint("Names")]
            [Display(Order = 1000, ResourceType = typeof(Resources.LanguageResource), Name = "Names")]
            public string Names { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Message> Messages { get; set; }
        }

    }
}