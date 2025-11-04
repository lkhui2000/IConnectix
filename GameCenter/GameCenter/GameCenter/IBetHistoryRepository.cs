using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface IBetHistoryRepository
    {
        decimal GetAccumulateEligibleAmount(int memberID, DateTime? fromDate = null, DateTime? toDate = null);

        void GetAccumulateAmounts(int memberID, out decimal eligibleStake, out decimal pendingAmount, out decimal betAmount, out decimal wonloss, DateTime? fromDate = null, DateTime? toDate = null);


        List<VendorAccountBetSummary> GetVendorAccountBetSummary(int memberID, DateTime? fromDate = null, DateTime? toDate = null);
    }

    public class VendorAccountBetSummary
    {
        public string VendorAccountName { get; set; }

        public decimal? WonLoss { get; set; }

        public decimal? EligibleStakes { get; set;}

        public decimal? BetAmount { get; set; }

        public decimal? PendingStakes { get; set; }

        public override string ToString()
        {
            return String.Format("VendorAccountName: {0}; BetAmount: {1:0.00}; WonLoss: {2:0.00}; EligibleStakes: {3:0.00}; PendingStakes: {4:0.00}",
                this.VendorAccountName, this.BetAmount, this.WonLoss, this.EligibleStakes, this.PendingStakes
                );
            //return base.ToString();
        }
    }
}
