using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TestMVC.Models
{
    public class BalanceListResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<BalanceViewModel> Balances { get; set; }
    }

    public class BalanceViewModel
    {
        public string VendorAccountName { get; set; }
        public string VendorAccountSiteMappingName { get; set; }
        public decimal Balance { get; set; }
        public string CurrencyCode { get; set; }
    }

}