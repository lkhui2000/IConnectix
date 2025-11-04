using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IConnectix.GameCenter
{
    public interface ITransferRepository
    {
        Result CreateMemberTransfer(MemberTransfer memberTransfer);

        Result UpdateMemberTransfer(MemberTransfer memberTransfer);

        Result CreateVendorTransfer(VendorAccountTransfer vendorTransfer);

        Result UpdateVendorTransfer(VendorAccountTransfer vendorTransfer);

        Result CreateVendorAccountCurrent(VendorAccountCurrent current);

        Result UpdateVendorAccountCurrent(VendorAccountCurrent current);

        
    }
}
