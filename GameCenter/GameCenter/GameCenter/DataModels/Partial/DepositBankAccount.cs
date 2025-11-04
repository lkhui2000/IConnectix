using System.Runtime.CompilerServices;
using IConnectix.CommonLibrary.Helpers;
using IConnectix.CommonLibrary.Extensions;
using NLog;

namespace IConnectix.GameCenter.DataModels
{
    public partial class DepositBankAccount
    {
        public string BankNameNumber { get; set; }
        //get { return Bank.GetCultureName() + "|" + AccountName + "|" + AccountNumber.Substring(AccountNumber.Length - 4); }
    }
}
