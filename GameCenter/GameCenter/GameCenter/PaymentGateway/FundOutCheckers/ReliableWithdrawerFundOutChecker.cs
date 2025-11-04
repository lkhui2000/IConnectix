using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway.FundOutCheckers
{
    public class SubmitHolderFundOutChecker : IFundOutChecker
    {
        public string Subject { 
            get
            {
                return "Submission Holder";
            }
        }

        public CheckedResult CheckValidation(Member member, PaymentAccount account, FundOutSubmission s)
        {
            return new CheckedResult("Hold", "Hold the subimmison direct submit to Gateway.");
        }

        public bool CheckOneTimeOnly
        {
            get { return true; }
        }

    }
}
