namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.SiteMessageResource), Name = "SiteMessage")]
    [MetadataType(typeof(MetaSiteMessage))]
    [AllowInsert(Authorizations.Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage)]
    [AllowUpdate(Authorizations.Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage)]
    [AllowDelete(Authorizations.Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage)]
    [AllowNavigation(Authorizations.Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage, Authorizations.Admin_Site_SiteProperties_SiteMessage_ViewSiteMessage)]
    public partial class SiteMessage : IAuditable
    {
        public override string ToString()
        {
            return this.Title;
        }
    }



    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaSiteMessage
        {

            
            [Display(Order = 100000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "ID")]
            public long ID { get; set; }




            [AllowUpdateColumn(false)]
            [Display(Order = 200000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "Site")]
            public virtual Site Site { get; set; }

            [ScaffoldColumn(false)]
            public string SiteName { get; set; }



            [Display(Order = 250000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "IsDraft")]
            public bool IsDraft { get; set; }



            [Display(Order = 250000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "IsPublic")]
            public Nullable<bool> IsPublic { get; set; }



            [FilterUIHint("Contains")]
            [Display(Order = 300000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "Title")]
            public string Title { get; set; }



            [UIHint("HtmlEditor")]
            [FilterUIHint("Contains")]
            [Display(Order = 400000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "Details")]
            public string Details { get; set; }












            [Display(Order = 530000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "Tags")]
            public virtual ICollection<Tag> Tags { get; set; }



            [UIHint("ForeignKey", null, UIHintParams.ForeignKeyEditNotSetMeansAll, true)]
            [Display(Order = 540000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "Language")]
            public virtual Language Language { get; set; }
            public string LanguageCode { get; set; }





            [DisplayFormat(DataFormatString="{0:yyyy-MM-dd}")]
            [UIHint("Date", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 550000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "PublishDate")]
            public Nullable<System.DateTime> PublishDate { get; set; }



            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
            [UIHint("Date", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 575000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "ExpiryDate")]
            public Nullable<System.DateTime> ExpiryDate { get; set; }




            [FilterUIHint("DateRange", null)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 600000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 700000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 800000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 900000000, ResourceType = typeof(Resources.SiteMessageResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }



            

            
        }
    }
}