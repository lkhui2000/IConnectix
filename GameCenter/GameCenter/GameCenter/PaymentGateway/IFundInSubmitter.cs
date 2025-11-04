using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace IConnectix.GameCenter.PaymentGateway
{
    public interface IFundInSubmitter
    {
        SubmissionResult ProcessSubmit(FundInSubmission s, HttpContext context); 
    }

    public interface IOfflineFundInSubmitter
    {
        SubmissionResult SaveSubmit(OfflineFundInSubmission s, HttpContext context);
    }
}
