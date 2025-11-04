namespace IConnectix.GameCenter.DataModels
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class MemberBankAccount
    {
        public override string ToString()
        {
            return String.Format("[{3}]{1}~{0}", this.AccountName, this.AccountNumber, this.Currency, this.Bank);
        } 
    }
}