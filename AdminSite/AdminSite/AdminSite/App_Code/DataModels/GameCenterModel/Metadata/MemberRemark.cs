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
    using System.Web.UI.WebControls;


    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberRemarkResource), Name = "MemberRemark")]
    [MetadataType(typeof(MetaMemberRemark))]
    public partial class MemberRemark : IAuditable
    {
        public override string ToString()
        {
            return this.ID.ToString("00000");
        }
    }

    namespace Metadata
    {

        [DisplayColumn("UpdatedDate", "UpdatedDate", true)]
        public abstract class MetaMemberRemark
        {
            [ScaffoldColumn(true)]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [DisplayFormat(DataFormatString="{0:00000}")]
            [Display(Order = 100000, ResourceType = typeof(Resources.MemberRemarkResource), Name = "ID")]
            public long ID { get; set; }


            
            [MyRequired]
            [UIHint("ForeignKeyText", null
                , UIHintParams.ForeignKeyTextPropertyName, "Code")]
            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 120000, ResourceType = typeof(Resources.MemberRemarkResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public Nullable<int> MemberID { get; set; }



            [MyRequired]
            [UIHint("Text", null
                , UIHintParams.TextFull, true
                , UIHintParams.TextRows, 4
                , UIHintParams.TextMode, TextBoxMode.MultiLine
                , UIHintParams.TextNewLineBreak, true)]
            [FilterUIHint("Contains")]
            [Display(Order = 130000, ResourceType = typeof(Resources.MemberRemarkResource), Name = "Remark")]
            public string Remark { get; set; }


            [FilterUIHint("DateRange", null)]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 100000, ResourceType = typeof(Resources.AdjustmentResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 140000, ResourceType = typeof(Resources.AdjustmentResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }


            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 150000, ResourceType = typeof(Resources.AdjustmentResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }


            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 160000, ResourceType = typeof(Resources.AdjustmentResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            
        }
    }
}