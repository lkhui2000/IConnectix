using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using IConnectix.CommonLibrary.Extensions;

namespace DataModels.GameCenterModel.Helper
{
    public static class FundOutPaymentPoster
    {
        public static bool Post(string url, int trialTimes = 3)
        {
            Action act = () =>
            {
                var content = "";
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
                result.Exception.LogIt("FundOut Payment failed to post");
            }
            return result.Success;
        }
    }
}
