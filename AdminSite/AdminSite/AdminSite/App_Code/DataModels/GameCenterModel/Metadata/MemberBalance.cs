namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberBalanceResource), Name = "MemberBalance")]
    [MetadataType(typeof(MetaMemberBalance))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    public partial class MemberBalance
    {
    }

    namespace Metadata
    {
        [ReadOnly(true)]
        public abstract class MetaMemberBalance
        {


            [Display(Order = 1000, ResourceType = typeof(Resources.MemberBalanceResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }




            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 2000, ResourceType = typeof(Resources.MemberBalanceResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }





            [Display(Order = 3000, ResourceType = typeof(Resources.MemberBalanceResource), Name = "VendorAccount")]
            public virtual VendorAccount VendorAccount { get; set; }
            public string VendorAccountName { get; set; }




            [Display(Order = 4000, ResourceType = typeof(Resources.MemberBalanceResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }







            [CurrencyFormat]
            [FilterUIHint("NumberRange")]
            [Display(Order = 5000, ResourceType = typeof(Resources.MemberBalanceResource), Name = "Amount")]
            public decimal Amount { get; set; }


            
            
            [Display(Order = 6000, ResourceType = typeof(Resources.MemberBalanceResource), Name = "RecordCount")]
            public long RecordCount { get; set; }







        }
    }
}
