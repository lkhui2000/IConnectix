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

    [MetadataType(typeof(Metadata.MetaBalance))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Balance
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata 
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaBalance 
        {
            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "ID")]
            public int ID { get; set; }

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "MemberCode")]
            //public virtual Member Member { get; set; }
            public string MemberCode { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "CurrencyCode")]
            public string CurrencyCode { get; set; }

            [FilterUIHint("NumberRange")]
            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "Balance")]
            public decimal Balance1 { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "RefID")]
            public string ReferenceID { get; set; }

            [ScaffoldColumn(true)]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [ScaffoldColumn(true)]
            [Display(Order = 7000, ResourceType = typeof(Resources.PTResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 8000, ResourceType = typeof(Resources.PTResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string CreatedBy { get; set; }

            [ScaffoldColumn(false)]
            public System.DateTime UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string UpdatedBy { get; set; }

            [ScaffoldColumn(false)]
            public virtual Member Member { get; set; }
        }    
    }
}