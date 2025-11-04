using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IConnectix.GameCenter
{

    public interface IVendorAccountRepository
    {
        VendorAccount GetVendorAccount(string siteName, string accountName, bool? isMemberTransferable = null, bool? isMemberViewable = null, bool? isGameAccount = null);

        ICollection<VendorAccount> GetVendorAccounts(string siteName, bool? isMemberTransferable = null, bool? isMemberViewable = null, bool? isGameAccount = null);

        bool IsAssocitedMemberOfVendorAccount(string siteName, int memberID, string accountName);

        Result AssociateMemberWithVendorAccount(Member member, VendorAccount vendorAccount);

        ICollection<VendorAccount> GetMemberAssociatedVendorAccounts(Member member);
    }
}
