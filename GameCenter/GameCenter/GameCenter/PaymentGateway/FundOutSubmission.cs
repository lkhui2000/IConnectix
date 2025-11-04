using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway
{
    public class FundOutSubmission
    {
        public long ID { get; set; }

        public string CustomerID { get; set; }

        public DateTime TransactionTime { get; set; }

        public string BankCode { get; set; }

        public string Currency { get; set; }

        public decimal Amount { get; set; }

        public string Language { get; set; }

        public string ReturnURLFront { get; set; }

        public string ReturnURLBack { get; set; }

        public Guid UID { get; set; }

        public string ClientIP { get; set; }

        public string BankAccountNumber { get; set; }

        public string BankAccountName { get; set; }


        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }

    }

}
