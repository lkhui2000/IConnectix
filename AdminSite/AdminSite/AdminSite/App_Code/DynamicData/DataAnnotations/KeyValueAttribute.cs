using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IConnectix.CommonLibrary.DataAnnotations
{




    [AttributeUsage(AttributeTargets.Property)]
    public class KeyValueAttribute : Attribute
    {
        public KeyValueAttribute(string key, Type target, string functionName)
        {
            this.Key = key;
            this.Target = target;
            this.FunctionName = functionName;
        }

        public string Key { get; set; }

        public Type Target { get; set; }

        public string FunctionName { get; set; }
    }
}
