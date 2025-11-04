using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface IVendorAccountCurrentRepository
    {
        Result CreateVendorAccountCurrent(VendorAccountCurrent current);

        Result UpdateVendorAccountCurrent(VendorAccountCurrent current);
    }
}
