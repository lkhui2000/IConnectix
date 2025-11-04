namespace DataModels.VendorPTModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaBettingDataFile))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BettingDataFile
    {

    }


    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaBettingDataFile {

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "Name")]
            public string Name { get; set; }

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string CreatedBy { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string UpdatedBy { get; set; }

            [ScaffoldColumn(false)]
            public virtual Account Account { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "BettingRecord")]
            public virtual ICollection<BettingFileRecord> BettingFileRecords { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<BettingRecord> BettingRecords { get; set; }


        }
        
    }
}