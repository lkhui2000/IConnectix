using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway.FundOutCheckers
{
    public class MemberBetHistorySummaryChecker : IFundOutChecker
    {
        public IPaymentStore PaymentStore { get; set; }

        public IBetHistoryRepository BetHistoryRepository { get; set; }
        public string Subject
        {
            get { return "Vendor BetHistory Summary"; }
        }

        public CheckedResult CheckValidation(DataModels.Member member, DataModels.PaymentAccount account, FundOutSubmission s)
        {
            var withdrawal = this.PaymentStore.GetLatestPayment(member, false);
            DateTime? lastWithdrawalDate = null;
            if (withdrawal != null)
            {
                lastWithdrawalDate = withdrawal.CreatedDate;
            }
            var timezoneOffset = 480;
            var summaries = this.BetHistoryRepository.GetVendorAccountBetSummary(member.ID, lastWithdrawalDate);
            var message = string.Join("\n", summaries);
            message += "\n" + "<a href='" + string.Format("/Reporting/MemberWonlossReport.aspx?siteName={0}&memberCodes={1}&dateFrom={2:yyyy-MM-dd HH:mm:ss}&dateTo={3:yyyy-MM-dd HH:mm:ss}&timezoneOffset={4}", member.SiteName, member.Code, (lastWithdrawalDate != null ? lastWithdrawalDate.Value.AddMinutes(timezoneOffset) : (DateTime?)null), DateTime.UtcNow.AddMinutes(timezoneOffset), timezoneOffset) + "' target='_blank'>View Latest</a>";

            return CheckedResult.CreateValid(message);
            //summaries.Join()

        }

        public bool CheckOneTimeOnly
        {
            get { return false; }
        }

    }
}
