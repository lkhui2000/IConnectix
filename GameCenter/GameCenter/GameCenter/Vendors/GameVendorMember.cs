using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.GameVendors
{
    public class GameVendorAccountMember
    {
        public int ID { get; set; }

        public string SiteName { get; set; }

        public string Code { get; set; }

        public string FullName { get; set; }

        public string CurrencyCode { get; set; }

        public bool Gender { get; set; }

        public string Email { get; set; }

        public bool IsTester { get; set; }

        public string Password { get; set; }
    }
}
