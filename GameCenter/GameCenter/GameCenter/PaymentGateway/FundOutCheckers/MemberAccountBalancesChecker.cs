using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway.FundOutCheckers
{
    public class MemberAccountBalancesChecker : IFundOutChecker
    {

        public IBalanceUpdateExecutor BalanceUpdateExecutor { get; set; }

        public string Subject
        {
            get { return "Account Balances Summary."; }
        }

        public CheckedResult CheckValidation(DataModels.Member member, DataModels.PaymentAccount account, FundOutSubmission s)
        {

            //var balances = member.MemberBalances.GetViewableAccountMemberBalances();
            //var OrderVendorWalletCode = new string[] { "HOST", "IBC", "AG", "AGS", "PT", "W88" };

            //var u = OrderVendorWalletCode.Union(balances.Select(item => item.VendorAccount.VendorCode));
            //var OrderBalances = u.Join(balances, o => o, item => item.VendorAccount.VendorCode, (o, item) => item);

            var balances = this.BalanceUpdateExecutor.GetTransferableAccountMemberBalances(member, true).Return;
            var order = new string[] { "MAIN" };

            var union = order.Union(balances.Select(x => x.VendorAccountName));
            var orderedBalances = union.Join(balances, x => x, y => y.VendorAccountName, (a, b) => b);

            var message = string.Join("\n", orderedBalances.ToList().ConvertAll(x => string.Format("{0} : {1:0.00}", x.VendorAccountName, x.Amount)));
            var main = balances.Where(x => x.VendorAccountName == "MAIN").FirstOrDefault();
            if (main != null && main.Amount >= 0) {
                return CheckedResult.CreateValid(message);
            }
            return new CheckedResult("Failed", message);
        }

        public bool CheckOneTimeOnly
        {
            get { return true; }
        }

    }
}
