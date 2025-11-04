using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IConnectix.GameCenter.PaymentGateway
{
    public interface IFundOutSubmitter
    {
        //SubmissionResult ProcessSubmit(FundOutSubmission s, HttpContext context);

        SubmissionResult PostSubmit(FundOutSubmission s); 
    }
}
