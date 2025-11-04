namespace DataModels.VendorIMSLOTModel
{
    using DataModels.VendorIMSLOTModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.IMSLOTBettingRecordResource), Name = "IMSLOTBettingRecord")]
    [MetadataType(typeof(MetaIMSLOTBettingRecord))]
    public partial class IMSLOTBettingRecord
    {
    }

    namespace Metadata
    {
        public abstract class MetaIMSLOTBettingRecord
        {

            public int BettingDataFileID { get; set; }

            public string BettingDataFileName { get; set; }

            public string MerchantCode { get; set; }

            public string MerchantUID { get; set; }

            public string CurrencyCode { get; set; }

            public string GameCode { get; set; }

            public string GameName { get; set; }

            public string Application { get; set; }

            public string Category { get; set; }

            public string GameID { get; set; }

            public string StartDate { get; set; }

            public string EndDate { get; set; }

            public Nullable<decimal> Staked { get; set; }

            public Nullable<decimal> Returned { get; set; }

            public Nullable<decimal> Profit { get; set; }

            public Nullable<decimal> ProfitPRC { get; set; }

            public string Outcome { get; set; }

            public Nullable<int> Bets { get; set; }

            public Nullable<System.DateTime> CreatedDate { get; set; }

            public string CreatedBy { get; set; }

            public Nullable<System.DateTime> UpdatedDate { get; set; }

            public string UpdatedBy { get; set; }

            public byte[] Version { get; set; }

            public virtual IMSLOTBettingDataFile BettingDataFile { get; set; }
        }
    }
}