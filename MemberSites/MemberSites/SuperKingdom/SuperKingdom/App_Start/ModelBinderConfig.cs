using IConnectix.GameCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SuperKingdom
{
    public class ModelBinderConfig
    {
        public static void RegisterBinders(ModelBinderDictionary binders)
        {
            StartupManager.SetupModelBinders(binders);
        }
    }
}