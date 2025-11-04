namespace IConnectix.GameCenter.DataModels
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public partial class MemberBalanceTransaction
    {

        public decimal GetAccountCreditBalanceBefore()
        {
            ParseMemberBalanceTraceDetails();
            return balanceDictionary == null ? 0 : balanceDictionary[this.VendorAccountNameCredit] + (this.Amount ?? 0);
        }

        public decimal GetAccountCreditBalanceAfter()
        {
            ParseMemberBalanceTraceDetails();
            return balanceDictionary == null ? 0 : balanceDictionary[this.VendorAccountNameCredit];
        }


        public decimal GetAccountDebitBalanceBefore()
        {
            ParseMemberBalanceTraceDetails();
            return balanceDictionary == null ? 0 : balanceDictionary[this.VendorAccountNameDebit] - (this.Amount ?? 0);
        }

        public decimal GetAccountDebitBalanceAfter()
        {
            ParseMemberBalanceTraceDetails();
            return balanceDictionary==null? 0 :balanceDictionary[this.VendorAccountNameDebit];
        }

        private bool isParsed = false;
        private Dictionary<string, decimal> balanceDictionary;
        private void ParseMemberBalanceTraceDetails()
        {
            if (isParsed) return;
            balanceDictionary = JsonConvert.DeserializeObject<Dictionary<string, decimal>>(this.MemberBalanceTraceDetails);
            isParsed = true;
        }

    }
}
