using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IConnectix.CommonLibrary.Extensions
{
    public static class ObjectExtensions
    {
        public static T GetPropertyAttribute<T>(this object o, string propertyName, bool icludeInherited = true) where T : Attribute
        {
            var t = o.GetType();
            return t.GetProperty(propertyName).GetCustomAttributes(typeof(T), icludeInherited).FirstOrDefault() as T;
        }

        public static bool In<T>(this T t, params T[] set)
        {
            return set.Contains(t);
        }

        public static bool NotIn<T>(this T t, params T[] set)
        {
            return !t.In(set);
        }

    }
}
