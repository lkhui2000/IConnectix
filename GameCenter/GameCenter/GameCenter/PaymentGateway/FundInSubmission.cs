using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway
{



    public class OfflineFundInSubmission
    {
        public long ID { get; set; }

        public string CustomerID { get; set; }

        public DateTime TransactionTime { get; set; }

        public string BankCode { get; set; }

        public string Currency { get; set; }

        public decimal Amount { get; set; }

        public string Language { get; set; }

        public string BankAccountName { get; set; }

        public string BankAccountNumber { get; set; }

        public string RefID { get; set; }

        public string TransferMethod { get; set; }

        public string Remarks { get; set; }

    }


    
    public class FundInSubmission
    {
        public long ID { get; set; }

        public string CustomerID { get; set; }

        public DateTime TransactionTime { get; set; }

        public string BankCode { get; set; }

        public string Currency { get; set; }

        public decimal Amount { get; set; }

        public string Language { get; set; }

        //public string PaymentGatewayAccountName { get; set; }

        public string ReturnURLFront { get; set; }

        public string ReturnURLBack { get; set; }

        public Guid UID { get; set; }

        public string ClientIP { get; set; }

        //public SubmissionBankAccount BankAccount { get; set; }

    }
}
