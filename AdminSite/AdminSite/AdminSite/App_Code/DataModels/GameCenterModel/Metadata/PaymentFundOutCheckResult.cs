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



    [LocalizeDisplayName(ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "PaymentFundOutCheckResult")]
    [MetadataType(typeof(MetaPaymentFundOutCheckResult))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    public partial class PaymentFundOutCheckResult
    {
    }


    namespace Metadata
    {
        [Highligh(typeof(MetaPaymentFundOutCheckResult), "GetHighligh")]
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaPaymentFundOutCheckResult
        {

            [Display(Order = 10000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "ID")]
            public long ID { get; set; }


            [Display(Order = 15000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "FundOutPayment")]
            public virtual FundOutPayment FundOutPayment { get; set; }
            public Nullable<long> PaymentID { get; set; }



            [Display(Order = 20000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "ResultCode")]
            public string ResultCode { get; set; }



            [UIHint("TextFull", null
                , UIHintParams.TextFull, true
                , UIHintParams.TextNewLineBreak, true)]
            [Display(Order = 20000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "Subject")]
            public string Subject { get; set; }







            [UIHint("TextFull", null
                , UIHintParams.TextFull, true
                , UIHintParams.TextNewLineBreak, true)]
            [Display(Order = 40000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "Details")]
            public string Details { get; set; }






            [ScaffoldColumn(false)]
            [Display(Order = 50000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "CheckOneTimeOnly")]
            public Nullable<bool> CheckOneTimeOnly { get; set; }




            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 60000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 70000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 80000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 90000000, ResourceType = typeof(Resources.PaymentFundOutCheckResultResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }




            #region Highlight functions

            public static Highligh GetHighligh(PaymentFundOutCheckResult f)
            {
                if (f.ResultCode == "Failed")
                    return Highligh.Danger;
                return Highligh.None;
            }


            #endregion



            
        }
    }
}