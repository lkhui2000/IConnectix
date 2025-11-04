using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.CommonLibrary.Helpers
{
    public static class AssemblyScanner
    {
        public static void ScanAndAction<TargetInterface>(Assembly assembly, Action<Type> action)
        {
            var type = typeof(TargetInterface);
            assembly.GetTypes()
                .Where(t => type.IsAssignableFrom(t) && !t.IsInterface)
                .ToList().ForEach(x =>
                {
                    action(x);
                });
        }
    }

}
