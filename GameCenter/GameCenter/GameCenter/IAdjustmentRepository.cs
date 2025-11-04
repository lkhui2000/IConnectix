using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface IAdjustmentRepository
    {
        decimal GetApprovedAdjustmentAmounts(int memberID, DateTime? fromDate = null, DateTime? toDate = null);

        ICollection<Adjustment> GetAdjustments(int memberID, DateTime? fromDate = null, DateTime? toDate = null, params string[] statuses);
    }
}
