namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Web.UI.WebControls;
    using System.Linq;


    [LocalizeDisplayName(ResourceType = typeof(Resources.TagResource), Name = "Tag")]
    [MetadataType(typeof(MetaTag))]
    [AllowInsert(Authorizations.Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag)]
    [AllowUpdate(Authorizations.Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag)]
    [AllowDelete(Authorizations.Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag)]
    [AllowNavigation(Authorizations.Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag, Authorizations.Admin_Site_SiteProperties_Tag_ViewTag)]

    public partial class Tag : IAuditable, ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {

        //[EntityUIHint("Tabs")]
        [DisplayColumn("Name", "Name", false)]
        [CustomValidation(typeof(MetaTag), "Validation_CheckName")]
        public abstract class MetaTag
        {
            #region Properties

            [AllowUpdateColumn(false)]
            [MyRequiredSelect]
            [Display(Order = 9000, ResourceType = typeof(Resources.TagResource), Name = "Site")]
            public virtual Site Site { get; set; }



            [FilterUIHint("Contains")]
            [UIHint("Text", null, UIHintParams.TextFull, true)]
            [MyRequired]
            [AllowUpdateColumn(false)]
            [MaxLength(50, ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "MaxLength")]
            [Display(Order = 10000, ResourceType = typeof(Resources.TagResource), Name = "Name")]
            public string Name { get; set; }




            [FilterUIHint("Contains")]
            [UIHint("Names")]
            [Display(Order = 14000, ResourceType = typeof(Resources.TagResource), Name = "Names")]
            public string Names { get; set; }




            [FilterUIHint("Contains")]
            [UIHint("Text", null
                , UIHintParams.TextFull, true
                , UIHintParams.TextRows, 4
                , UIHintParams.TextMode, TextBoxMode.MultiLine)]
            [Display(Order = 15000, ResourceType = typeof(Resources.TagResource), Name = "Description")]
            public string Description { get; set; }


            
            
            //[ScaffoldColumn(false)]
            [Display(Order = 16000, ResourceType = typeof(Resources.TagResource), Name = "ExemptedPaymentFundOutAmountCheckings")]
            public virtual ICollection<PaymentFundOutAmountChecking> ExemptedPaymentFundOutAmountCheckings { get; set; }




            [Display(Order = 16500, ResourceType = typeof(Resources.TagResource), Name = "SitePaymentAccountOptions")]
            public virtual ICollection<SitePaymentAccountOption> SitePaymentAccountOptions { get; set; }


            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16700, ResourceType = typeof(Resources.TagResource), Name = "Members")]
            public virtual ICollection<Member> Members { get; set; }


            //[EntityTemplate("List")]
            //[UIHint("GridView", null
                //, UIHintParams.GridViewDisplayColumns, "Title, Details"
                //, UIHintParams.GridViewShowActionColumns, true
                //, UIHintParams.GridViewPageSizes, "10, 20, 50"
                //, UIHintParams.GridViewFilters, "Title, Details, Language"
                //, UIHintParams.GridViewShowInsert, true
                //)]
            [ScaffoldColumn(false)]
            [Display(Order = 16800, ResourceType = typeof(Resources.TagResource), Name = "SiteMessages")]
            public virtual ICollection<SiteMessage> SiteMessages { get; set; }



            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 17000, ResourceType = typeof(Resources.TagResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }






            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 18000, ResourceType = typeof(Resources.TagResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }





            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 19000, ResourceType = typeof(Resources.TagResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }





            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 20000, ResourceType = typeof(Resources.TagResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }



            





            #endregion


            #region Validation Functions


            public static ValidationResult Validation_CheckName(Tag tag, ValidationContext context)
            {
                using (var c = new DataModels.GameCenterModel.BackOfficeGameCenterDataContext())
                {
                    var count = c.Tags.Where(x => x.Name == tag.Name && x.SiteName == tag.SiteName && x.ID != tag.ID).Count();
                    if (count > 0)
                        return new ValidationResult(Resources.TagResource.Validation_NameRepeat, new List<string>() { "Name" });
                }


                return ValidationResult.Success;
            }

            #endregion
        }
    }
}