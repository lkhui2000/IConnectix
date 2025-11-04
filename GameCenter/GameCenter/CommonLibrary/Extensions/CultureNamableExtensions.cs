using IConnectix.CommonLibrary.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IConnectix.CommonLibrary.Extensions
{
    public static class CultureNamableExtensions
    {
        private static string GetCultureValue(string values, string defaultValue)
        {
            var culture = GetContextCulture();
            return GetCultureValue(values, defaultValue, culture);
        }

        private static string GetCultureValue(string values, string defaultValue, string culture)
        {
            if (values == null) return defaultValue;

            Regex re = new Regex(@"\s*;\s*");
            Regex re2 = new Regex(@"\s*" + culture + @"\s*=\s*", RegexOptions.IgnoreCase);

            Dictionary<string, string> dic = new Dictionary<string, string>();
            var found = Array.Find(re.Split(values), (x) =>
            {
                return (!string.IsNullOrEmpty(x) && re2.IsMatch(x));
            });
            return (found != null) ? re2.Replace(found, "") : defaultValue;
        }

        private const string defaultCulture = "en-us";

        public static string GetContextCulture()
        {
            var culture = System.Threading.Thread.CurrentThread.CurrentUICulture;
            if (culture != null) return culture.Name.ToLower();
            return defaultCulture;
        }

        public static string GetCultureName(this ICultureNamable cn)
        {
            var culture = GetContextCulture();
            return GetCultureName(cn, culture);
        }
        public static string GetCultureName(this ICultureNamable cn, string culture)
        {
            return GetCultureValue(cn.Names, cn.Name, culture);
        }
    }

}
