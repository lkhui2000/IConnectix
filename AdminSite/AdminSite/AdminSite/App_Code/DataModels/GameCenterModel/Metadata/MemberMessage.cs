namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberMessageResource), Name = "MemberMessage")]
    [MetadataType(typeof(MetaMemberMessage))]
    public partial class MemberMessage: IEntityInsertable, IEntityUpdatable, IAuditable
    {
        public override string ToString()
        {
            return string.Format("{0:00000} - {1}", this.ID, this.Title);
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            this.FromMember = false;
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaMemberMessage 
        {

            [DisplayFormat( DataFormatString="{0:00000}")]
            [Display(Order = 100000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "ID")]
            public long ID { get; set; }




            [AllowUpdateColumn(false)]
            [Display(Order = 200000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "Site")]
            public virtual Site Site { get; set; }

            [ScaffoldColumn(false)]
            public string SiteName { get; set; }



            [AllowUpdateColumn(false)]
            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]                        
            [UIHint("ForeignKeyText", null
                , UIHintParams.ForeignKeyTextPropertyName, "Code")]
            [Display(Order = 250000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }



            [HideColumnIn(PageTemplate.Insert)]
            [Display(Order = 270000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "FromMember")]
            public bool FromMember { get; set; }




            [FilterUIHint("Contains")]
            [Display(Order = 300000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "Title")]
            public string Title { get; set; }




            [FilterUIHint("Contains")]
            [Display(Order = 400000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "Details")]
            public string Details { get; set; }






            [ScaffoldColumn(false)]
            [Display(Order = 500000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "Language")]
            public virtual Language Language { get; set; }
            public string LanguageCode { get; set; }




            //[UIHint("ForeignKeyText", null
            //    , UIHintParams.ForeignKeyTextPropertyName, "ID")]
            [Display(Order = 530000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "ParentMemberMessage")]
            public virtual MemberMessage ParentMemberMessage { get; set; }
            public Nullable<long> ParentMessageID { get; set; }



            [Display(Order = 560000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "ChildMemberMessages")]
            public virtual ICollection<MemberMessage> ChildMemberMessages { get; set; }




            [FilterUIHint("DateRange", null)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 600000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }





            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 700000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }





            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 800000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }





            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 900000000, ResourceType = typeof(Resources.MemberMessageResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }





            






            
        }
    }
}