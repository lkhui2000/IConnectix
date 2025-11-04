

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


    [LocalizeDisplayName(ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "VendorAccountTransfer")]
    [MetadataType(typeof(MetaVendorAccountTransfer))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class VendorAccountTransfer
    {
    }

    namespace Metadata
    {


        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaVendorAccountTransfer
        {

            [ScaffoldColumn(true)]
            [FilterUIHint("MultipleWhere")]
            [DisplayFormat(DataFormatString = "{0:0000000}")]
            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "ID")]
            public long ID { get; set; }



            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public Nullable<int> MemberID { get; set; }





            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "VendorAccount")]
            public virtual VendorAccount VendorAccount { get; set; }
            public string VendorAccountName { get; set; }



            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "TransferDirection")]
            public virtual TransferDirection TransferDirection { get; set; }
            public string TransferDirectionCode { get; set; }





            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }


            
                
            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "MemberTransfer")]
            public virtual MemberTransfer MemberTransfer { get; set; }
            public Nullable<long> MemberTransferID { get; set; }





            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }




            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "VendorActionStatus")]
            public virtual VendorActionStatus VendorActionStatus { get; set; }
            public string VendorActionStatusCode { get; set; }



            
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 3
                )]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 17000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 18000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 19000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 20000, ResourceType = typeof(Resources.VendorAccountTransferResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
            
            
            
            

            
        }
    }
}