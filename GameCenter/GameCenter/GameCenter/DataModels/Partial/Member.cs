using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IConnectix.GameCenter.Resources;

namespace IConnectix.GameCenter.DataModels
{
    [MetadataType(typeof(MetadataTypeMember))]
    public partial class Member : IAuditable
    { 
         
    }
    
    internal class MetadataTypeMember
    {
        public int ID { get; set; }


        [Required(ErrorMessageResourceType = typeof(CommonErrorMessageResource), ErrorMessageResourceName = "Required")]
        public string Code { get; set; }

        //[Required(ErrorMessageResourceType = typeof(CommonErrorMessageResource), ErrorMessageResourceName = "Required")]
        public string FullName { get; set; }
        public string SiteName { get; set; }
        public Nullable<bool> Active { get; set; }
        public Nullable<bool> Locked { get; set; }


        [Required(ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "RequiredSelect")]
        public string CurrencyCode { get; set; }


        [Required(ErrorMessageResourceType = typeof(CommonErrorMessageResource), ErrorMessageResourceName = "Required")]
        public string Email { get; set; }

        //[Required(ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "RequiredSelect")]
        public string LanguageCode { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string NationCode { get; set; }


        //[Required(ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "RequiredSelect")]
        public Nullable<bool> Gender { get; set; }


        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }

        public virtual Currency Currency { get; set; }
        public virtual Language Language { get; set; }
        public virtual Site Site { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
        public virtual ICollection<PaymentAccount> PaymentAccounts { get; set; }
        public virtual ICollection<VendorAccountCurrent> VendorAccountCurrents { get; set; }
        public virtual ICollection<VendorAccountTransfer> VendorAccountTransfers { get; set; }
        public virtual ICollection<MemberTransfer> MemberTransfers { get; set; }
        public virtual ICollection<MemberBalance> MemberBalances { get; set; }
        public virtual ICollection<VendorAccount> VendorAccounts { get; set; }
    }


    public static class ICollection_MemberBalance
    {
        public static ICollection<MemberBalance> GetViewableAccountMemberBalances(this ICollection<MemberBalance> balances)
        {
            return balances.Where(x => x.VendorAccount.IsMemberViewable ?? false).ToList();
        }

        public static ICollection<MemberBalance> GetTransferableAccountMemberBalances(this ICollection<MemberBalance> balances)
        {
            return balances.Where(x => x.VendorAccount.IsMemberTransferable ?? false).ToList();
        }
    }
}
