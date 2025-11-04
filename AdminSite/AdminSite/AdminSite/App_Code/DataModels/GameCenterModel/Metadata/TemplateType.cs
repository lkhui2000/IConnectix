namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
using IConnectix.CommonLibrary.DataAnnotations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.TemplateTypeResource), Name = "TemplateType")]
    [MetadataType(typeof(MetaTemplateType))]
    [AllowNavigation(false)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    public partial class TemplateType
    {
        public override string ToString()
        {
            return this.Code;
        }
    }

    namespace Metadata
    {


        public abstract class MetaTemplateType
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.TemplateTypeResource), Name = "Code")]
            public string Code { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.TemplateTypeResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Template> Templates { get; set; }
        }
    }
}