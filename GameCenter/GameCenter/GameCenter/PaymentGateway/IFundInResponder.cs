using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace IConnectix.GameCenter.PaymentGateway
{
    public interface IFundInResponder
    {
        ResponseResult HandleFrontResponse(FundInSubmission t, HttpContext context);


        ResponseResult HandleBackResponse(FundInSubmission t, HttpContext context);
    }
}
