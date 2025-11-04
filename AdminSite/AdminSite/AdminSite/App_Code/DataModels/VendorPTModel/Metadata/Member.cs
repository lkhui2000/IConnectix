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

    [MetadataType(typeof(Metadata.MetaMember))]
    
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Member
    {

    }


    namespace Metadata
    {
        public abstract class MetaMember {

            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "MemberCode")]
            public string Code { get; set; }

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [ScaffoldColumn(false)]
            public string AccountName { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "AccountName")]
            public virtual Account Account { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "MemberID")]
            public Nullable<int> MemberID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "MemberName")]
            public string Name { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "Password")]
            public string Password { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.PTResource), Name = "CurrencyCode")]
            public string CurrencyCode { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.PTResource), Name = "PlayGroup")]
            public int PlayGroup { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.PTResource), Name = "Gender")]
            public int Gender { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.PTResource), Name = "Email")]
            public string Email { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.PTResource), Name = "SubmittedMemberCode")]
            public string SubmittedMemberCode { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.PTResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string CreatedBy { get; set; }

            [ScaffoldColumn(false)]
            public System.DateTime UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string UpdatedBy { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Balance> Balances { get; set; }

            [ScaffoldColumn(false)]
            public virtual PTCurrency Currency { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<LoginHistory> LoginHistories { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }
            

        }
    }

}