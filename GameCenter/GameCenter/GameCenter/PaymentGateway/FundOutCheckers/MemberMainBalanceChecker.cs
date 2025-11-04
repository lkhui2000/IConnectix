using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway.FundOutCheckers
{
    public class MemberMainBalanceChecker : IFundOutChecker
    {
        public TransferManager TransferManager { get; set; }

        public IMemberGameVendorAccountSearcher MemberGameVendorAccountSearcher { get; set; }

        public string Subject
        {
            get { return "MAIN Balance Check"; }
        }

        public CheckedResult CheckValidation(DataModels.Member member, PaymentAccount account, FundOutSubmission s)
        {
            var main = this.MemberGameVendorAccountSearcher.GetMemberTransferableVendorAccount("MAIN");
            var result = this.TransferManager.GetMemberAccountBalance(member, main, true);
            if (result.Success)
            {
                return (result.Return.Amount >= 0) ? CheckedResult.Valid : new CheckedResult("Failed", "Exceed Main Account balance");
            }

            return new CheckedResult("Failed", "Failed to get Main Account Balance for verification.");
        }

        public bool CheckOneTimeOnly
        {
            get { return false; }
        }

    }
}
