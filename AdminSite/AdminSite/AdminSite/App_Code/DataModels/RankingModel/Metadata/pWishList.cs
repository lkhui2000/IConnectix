namespace DataModels.RankingModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System.Linq;
    using DynamicData;

    [MetadataType(typeof(Metadata.MetapWishList))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "WishSetting")]
    public partial class pWishList : IAuditable
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.ID);
        }
    }

    namespace Metadata
    {
        public partial class MetapWishList
        {
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:0000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "WishCategory")]
            public virtual WishCategory WishCategory { get; set; }
            public string CategoryCode { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.MemberResource), Name = "Active")]
            public Nullable<bool> ActiveFG { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 8000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            public virtual ICollection<WishListRecord> WishListRecords { get; set; }
        }
    }
}
