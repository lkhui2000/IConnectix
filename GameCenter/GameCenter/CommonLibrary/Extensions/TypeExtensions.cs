using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.CommonLibrary.Extensions
{
    public static class TypeExtensions
    {
        public static bool ImplementedAny(this Type t, params Type[] interfaces)
        {
            var implementeds = t.GetInterfaces();
            return interfaces.Any(x => implementeds.Any(y => x == y));
        }
        public static bool ImplementedExact(this Type t, params Type[] interfaces)
        {
            var implementeds = t.GetInterfaces();
            return interfaces.All(x => implementeds.Any(y => y == x));
        }

        public static bool Implemented(this Type t, Type @interface)
        {
            var implementeds = t.GetInterfaces();
            return implementeds.Any(y => @interface == y);
        }

    }
}
