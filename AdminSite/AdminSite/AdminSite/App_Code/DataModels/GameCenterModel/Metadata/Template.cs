namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.TemplateResource), Name = "Template")]
    [MetadataType(typeof(MetaTemplate))]
    [AllowDelete(Authorizations.Admin_Support_Site_Template_ViewCreateEditDeleteTemplate)]
    [AllowInsert(Authorizations.Admin_Support_Site_Template_ViewCreateEditDeleteTemplate)]
    [AllowUpdate(Authorizations.Admin_Support_Site_Template_ViewCreateEditDeleteTemplate, Authorizations.Admin_Site_SiteProperties_Template_ViewEditTemplate)]

    public partial class Template : IAuditable
    {
        public override string ToString()
        {
            return this.Name;
        }
    }

    namespace Metadata
    {

        
        
        public abstract class MetaTemplate
        {


            
            public int ID { get; set; }


            [AllowUpdateColumn(false)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.TemplateResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }


            [AllowUpdateColumn(Authorizations.Admin_Support_EditSpecialColumn)]
            [MaxLength(50, ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "MaxLength")]
            [MyRequired]
            [FilterUIHint("Contains")]
            [Display(Order = 1100000, ResourceType = typeof(Resources.TemplateResource), Name = "Name")]
            public string Name { get; set; }



            [AllowUpdateColumn(Authorizations.Admin_Support_EditSpecialColumn)]
            [MyRequiredSelect]
            [Display(Order = 1100000, ResourceType = typeof(Resources.TemplateResource), Name = "TemplateType")]
            public virtual TemplateType TemplateType { get; set; }
            public string TemplateTypeCode { get; set; }




            
            [UIHint("Names")]
            [FilterUIHint("Contains")]
            [Display(Order = 3000000, ResourceType = typeof(Resources.TemplateResource), Name = "Subjects")]
            public string Subjects { get; set; }





            [UIHint("NamesEditor")]
            [FilterUIHint("Contains")]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 4000000, ResourceType = typeof(Resources.TemplateResource), Name = "Contents")]
            public string Contents { get; set; }





            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 5000000, ResourceType = typeof(Resources.TemplateResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 6000000, ResourceType = typeof(Resources.TemplateResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 7000000, ResourceType = typeof(Resources.TemplateResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }





            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 8000000, ResourceType = typeof(Resources.TemplateResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }






            
        }
    }
}