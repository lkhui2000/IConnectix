using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using IConnectix.CommonLibrary.Extensions;

namespace DataModels.OfflinePaymentGatewayModel.Helper
{
    public static class APITransferCallBackCaller
    {
        public static bool Call(string url, long transferID, int trialTimes = 3)
        {
            Action act = () =>
            {
                string format = @"transferID={0}";
                
                var content = string.Format(format, transferID);
                byte[] data = Encoding.UTF8.GetBytes(content);

                var uri = new Uri(url);
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(uri);
                req.Method = "POST";
                req.ContentType = "application/x-www-form-urlencoded";
                req.ContentLength = data.Length;
                var stream = req.GetRequestStream();
                stream.Write(data, 0, data.Length);
                stream.Close();
                var rep = req.GetResponse();
            };
            var result = act.CallWithTryCatchEnvelope(trialTimes, 3000);
            if (!result.Success && result.Exception != null) {
                result.Exception.LogIt("Offline PaymentGateway APITransferCallBackCaller failed to called back");
            }
            return result.Success;
        }
    }
}
