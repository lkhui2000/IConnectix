using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IConnectix.GameCenter.PaymentGateway
{
    public interface IFundOutResponder
    {
        ResponseResult HandleFrontResponse(FundOutSubmission t, HttpContext context);


        ResponseResult HandleBackResponse(FundOutSubmission t, HttpContext context);
    }
}
