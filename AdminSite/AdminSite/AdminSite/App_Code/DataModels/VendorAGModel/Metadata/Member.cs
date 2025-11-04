namespace DataModels.VendorAGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "Member")]
    [MetadataType(typeof(Metadata.MetaAGMember))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class Member { }

    namespace Metadata
    {
        [DisplayColumn("VendorMemberID", "VendorMemberID", false)]
        public abstract class MetaAGMember
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "ID")]
            public long ID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "VendorMemberID")]
            public string VendorMemberID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "RefMemID")]
            public string RefMemID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "UserName")]
            public string UserName { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "FullName")]
            public string FullName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "Gender")]
            public int Gender { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "Email")]
            public string Email { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "AccountType")]
            public int AccountType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "SiteName")]
            public string SiteName { get; set; }
                       
            [Display(Order = 10000, ResourceType = typeof(Resources.AGResource), Name = "Password")]
            public string Password { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
                        
            [Display(Order = 15000, ResourceType = typeof(Resources.AGResource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }
                        
            [Display(Order = 16000, ResourceType = typeof(Resources.AGResource), Name = "OddsTypeID")]
            public long OddsTypeID { get; set; }
                        
            [Display(Order = 17000, ResourceType = typeof(Resources.AGResource), Name = "AccountID")]
            public long AccountID { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.AGResource), Name = "Account")]
            public virtual Account Account { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.AGResource), Name = "BetRecords")]
            public virtual ICollection<BetRecord> BetRecords { get; set; }

            [Display(Order = 20000, ResourceType = typeof(Resources.AGResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.AGResource), Name = "EGamesBetRecords")]
            public virtual ICollection<EGamesBetRecord> EGamesBetRecords { get; set; }

            [Display(Order = 22000, ResourceType = typeof(Resources.AGResource), Name = "MemberBalances")]
            public virtual ICollection<MemberBalance> MemberBalances { get; set; }

            [Display(Order = 23000, ResourceType = typeof(Resources.AGResource), Name = "OddsType")]
            public virtual AGOddsType OddsType { get; set; }

            [Display(Order = 24000, ResourceType = typeof(Resources.AGResource), Name = "Transfers")]
            public virtual ICollection<Transfer> Transfers { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.AGResource), Name = "TransferRecords")]
            public virtual ICollection<TransferRecord> TransferRecords { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.AGResource), Name = "APILogs")]
            public virtual ICollection<AGAPILog> APILogs { get; set; }
        }
    }
}