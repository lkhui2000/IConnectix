using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;

namespace IConnectix.CommonLibrary.Extensions
{
    public static class DictionaryExtensions
    {

        public static M GetOrDefault<K, M>(this Dictionary<K, M> dic, K key, M d)
        {
            if (dic.ContainsKey(key)) return dic[key];
            return d;
        }

        public static string AllToString(this NameValueCollection col, string equal = "=", string separator = "&")
        {
            var keys = col.AllKeys.ToList();
            var result = String.Join(separator, keys.Select(m => String.Format("{0}{1}{2}", m, equal, col[m])).ToArray());
            return result;
        }
    }
}
