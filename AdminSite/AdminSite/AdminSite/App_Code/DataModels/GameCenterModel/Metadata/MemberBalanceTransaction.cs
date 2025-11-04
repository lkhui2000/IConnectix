namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using Newtonsoft.Json;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;



    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "MemberBalanceTransaction")]
    [MetadataType(typeof(MetaMemberBalanceTransaction))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    [AllowNavigation(Authorizations.Admin_Site_MemberBalanceTransaction_ViewMemberBalanceTransaction)]
    public partial class MemberBalanceTransaction
    {
        public override string ToString()
        {
            return string.Format("{0:00000}", this.ID);
        }

    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaMemberBalanceTransaction
        {
            #region Properties

            [FilterUIHint("Where")]
            [DisplayFormat(DataFormatString="{0:00000}")]
            [ScaffoldColumn(true)]
            [Display(Order = 10000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "ID")]
            public long ID { get; set; }


            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From6MonthAgo
                , FilterHintParams.DateRangeIncludeTime, true
                //, FilterHintParams.DateRangeRequired, true
                //, FilterHintParams.DateRangeMonthRange, 2
                )]
            [UIHint("Datetime", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 20000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }



            [Display(Order = 30000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }



            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 40000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public Nullable<int> MemberID { get; set; }









            [Display(Order = 50000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "VendorAccountDebit")]
            public virtual VendorAccount VendorAccountDebit { get; set; }
            public string VendorAccountNameDebit { get; set; }



            [Display(Order = 60000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "VendorAccountCredit")]
            public virtual VendorAccount VendorAccountCredit { get; set; }
            public string VendorAccountNameCredit { get; set; }




            [Display(Order = 70000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }



            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 80000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }




            [Display(Order = 90000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "RefTable")]
            public virtual RefTable RefTable { get; set; }
            public string RefTableName { get; set; }

            [DisplayFormat(DataFormatString="{0:00000}")]
            [UIHint("ReferRecord", null
                , UIHintParams.ReferRecordModelName, "GameCenter"
                , UIHintParams.ReferRecordGetTableNameType, typeof(MetaMemberBalanceTransaction)
                , UIHintParams.ReferRecordGetTableNameFunctionName, "GetRefTable")]
            [FilterUIHint("Where")]
            [Display(Order = 100000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "RefID")]
            public Nullable<long> RefID { get; set; }






            [ScaffoldColumn(false)]
            [Display(Order = 110000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "CarryForward")]
            public Nullable<bool> CarryForward { get; set; }


            [UIHint("TextJSON", null
                , UIHintParams.TextJSONType, typeof(MetaMemberBalanceTransaction)
                , UIHintParams.TextJSONFunctionName, "ParseJSON"
                )]
            //[HideColumnIn(PageTemplate.List)]
            [Display(Order = 110000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "MemberBalanceTraceDetails")]
            public string MemberBalanceTraceDetails { get; set; }



            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From6MonthAgo
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                , FilterHintParams.DateRangeIncludeTime, true
                //, FilterHintParams.DateRangeRequired, true
                //, FilterHintParams.DateRangeMonthRange, 2
                )]
            [Display(Order = 120000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [Display(Order = 130000000, ResourceType = typeof(Resources.MemberBalanceTransactionResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }



            #endregion

            #region ReferRecordGetTableNameFunctionName

            public static string GetRefTable(MemberBalanceTransaction t)
            {
                return t.RefTable.PluralizeName ?? t.RefTable.SingularName ?? t.RefTable.Name;
            }

            public static string ParseJSON(MemberBalanceTransaction t, string json)
            {
                if(string.IsNullOrEmpty(json))return json;

                var dic = JsonConvert.DeserializeObject<Dictionary<string, decimal>>(json);
                var amount = t.Amount;
                var s = string.Format("Credit Account : {0} <br/>Before : {1:0.00} <br/>After : {2:0.00} <br/><br/> Debit Account : {3} <br/>Before : {4:0.00} <br/>After : {5:0.00}"
                    , t.VendorAccountNameCredit, dic[t.VendorAccountNameCredit] + t.Amount, dic[t.VendorAccountNameCredit]
                    , t.VendorAccountNameDebit, dic[t.VendorAccountNameDebit] - t.Amount, dic[t.VendorAccountNameDebit]);
                return s;
            }

  

            #endregion

            
            
            
            
            
            
        }
 
    }
}