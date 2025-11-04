using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.Extensions
{
    public static class ObjectExtensions 
    {
        public static string ToJson(this object o) 
        {
            return JsonConvert.SerializeObject(o, Formatting.None);
        }
    }
}
