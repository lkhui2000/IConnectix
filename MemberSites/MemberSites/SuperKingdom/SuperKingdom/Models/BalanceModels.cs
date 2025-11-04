using System.Collections.Generic;

namespace SuperKingdom.Models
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

        //[UIHint("Decimal")]
        public decimal Balance { get; set; }

        public string CurrencyCode { get; set; }
    }

    public class BalanceWall_MemberBonusByVendorModel
    {
        public int MemberID { get; set; }
        public long MemberBonusID { get; set; }
        public string VendorName { get; set; }

        public string Deposit_Bonus { get; set; }

        public string Withdrawal_Bonus { get; set; }

        public string TargetRate_Amount { get; set; }

        public string CurrentRate_Amount { get; set; }

        public double percentage { get; set; }
    }

    public class BalanceWall_MemberMainByVendorModel
    {
        public int MemberID { get; set; }
       
        public string VendorName { get; set; }
        public string VendorCode { get; set; }
        public string WalletAmount { get; set; }

        public string WidthdrawalWalletAmount { get; set; }

        public string TargetRate_Amount { get; set; }

        public string CurrentRate_Amount { get; set; }

        public double percentage { get; set; }
    }
}