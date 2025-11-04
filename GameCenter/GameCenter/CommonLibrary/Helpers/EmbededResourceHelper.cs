using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace IConnectix.CommonLibrary.Helpers
{
    public class EmbededResourceHelper
    {
        public static string GetEmbededResource(string filePath)
        {
            
            var asm = System.Reflection.Assembly.GetCallingAssembly();
            //var s = asm.GetManifestResourceStream("IConnectix.IntegratedPaymentGateway.PaymentGateway.Dummy.Template.ForwardSubmission.htm");
            var s = asm.GetManifestResourceStream(filePath);
            var sr = new StreamReader(s);
            var content = sr.ReadToEnd();
            sr.Close();
            return content;
        }
    }
}