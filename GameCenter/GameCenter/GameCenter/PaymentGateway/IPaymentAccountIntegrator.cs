using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IConnectix.GameCenter.PaymentGateway
{
    public interface IPaymentAccountIntegrator
    {
        IOfflineFundInSubmitter GetOfflineFundInSubmitter();

        IFundInSubmitter GetFundInSubmitter();

        IFundInResponder GetFundInResponder();

        IFundOutSubmitter GetFundOutSubmitter();

        IFundOutResponder GetFundOutResponder();
    }
}
