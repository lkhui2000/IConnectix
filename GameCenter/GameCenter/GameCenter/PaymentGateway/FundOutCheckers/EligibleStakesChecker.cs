using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway.FundOutCheckers
{
    public class EligibleStakesChecker : IFundOutChecker
    {

        public IPaymentRepository PaymentRepository { get; set; }

        public IBetHistoryRepository BetHistoryRepository { get; set; }

        public IAdjustmentRepository AdjustmentRepository { get; set; }


        public IPaymentStore PaymentStore { get; set; }

        public string Subject
        {
            get { return "Eligible Stakes Checking."; }
        }

        public CheckedResult CheckValidation(DataModels.Member member, DataModels.PaymentAccount account, FundOutSubmission s)
        {
            var currentDate = s.CreatedDate;
            var currentTransactionDate = s.TransactionTime;

            var lastFundIn = this.PaymentStore.GetLatestPayment(member, true);
            long? lastFundInID = null;
            DateTime? lastFundInDate  = null;
            decimal? lastFundInAmount = null;
            if(lastFundIn != null){
                lastFundInID = lastFundIn.ID;
                lastFundInDate = lastFundIn.TransactionDate;
                lastFundInAmount = lastFundIn.Amount;
            }
            

            var lastFundout = this.PaymentStore.GetLatestPayment(member, false);

            //var fundouts = this.PaymentRepository.GetPayments(member, false, null, DateTime.UtcNow, "Approved,Done,Success");
            //var lastFundout = fundouts.OrderByDescending(x => x.ID).FirstOrDefault();
            long? lastFundOutID = null;
            DateTime? lastFundOutDate = null;
            DateTime? lastFundOutCreatedDate = null;
            if (lastFundout != null) {
                lastFundOutDate = lastFundout.TransactionDate;
                lastFundOutCreatedDate = lastFundout.CreatedDate; // Compare must use UTC 0
                lastFundOutID = lastFundout.ID;
            }

            var deposits = this.PaymentRepository.GetPayments(member, true, lastFundOutDate, currentTransactionDate);
            var depositAmount = deposits.Where(x => x.PaymentStatusCode == PaymentStatus.Enums.Done || x.PaymentStatusCode == PaymentStatus.Enums.Approved).Sum(x => x.Amount) ?? 0;

            decimal pendingAmount = 0;
            decimal betAmount = 0;
            decimal wonloss = 0;
            decimal eligibleStake = 0;
            this.BetHistoryRepository.GetAccumulateAmounts(member.ID, out eligibleStake, out pendingAmount, out betAmount, out wonloss, lastFundOutCreatedDate, currentDate);

            var adjustmentAmount = this.AdjustmentRepository.GetApprovedAdjustmentAmounts(member.ID, lastFundOutCreatedDate, currentDate);
            //var valid = eligibleStake >= depositAmount + adjustmentAmount ; // Commented on 2015-07-27 Stupid Jane Requested
            var valid = eligibleStake >= depositAmount ;
            //var remainingTurnover = eligibleStake - depositAmount - adjustmentAmount; // Commented on 2015-07-30 Stupid Jane Requested
            var remainingTurnover = eligibleStake - depositAmount ;
            remainingTurnover = remainingTurnover > 0 ? 0 : remainingTurnover;

            var message = string.Format("Total Deposit : {0:0.00} "
                 + "\nTotal Eligible Stakes : {1:0.00} "
                 + "\nTotal RO : {1:0.00} "
                 + "\nTotal Wonloss : {11:0.00} "
                 + "\nRemaining Turnover : {7:0.00} "
                 + "\nWithdrawable Credit : {1:0.00} "
                 + "\nBet Amounts : {2:0.00} "
                 + "\nPending Stakes : {3:0.00} "
                 + "\nAdjustment : {4:0.00} "
                 + "\nLast Withdrawal ID : {5:000000} "
                 + "\nLast Withdrawal Date : {6:yyyy-MM-dd HH:mm:ss} "
                 + "\nLast Deposit ID : {8:000000} "
                 + "\nLast Deposit Date : {9:yyyy-MM-dd HH:mm:ss} "
                 + "\nLast Deposit Amount : {10:0.00} "
                , depositAmount, eligibleStake, betAmount, pendingAmount, adjustmentAmount
                , lastFundOutID, lastFundOutDate, remainingTurnover, lastFundInID, lastFundInDate, lastFundInAmount, wonloss);

            return valid ? CheckedResult.CreateValid(message) : new CheckedResult("Failed", message);
        }

        public bool CheckOneTimeOnly
        {
            get { return false; }
        }

    }
}
