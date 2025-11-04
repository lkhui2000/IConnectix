using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Microsoft.AspNet.Identity;
using System.ComponentModel.Composition;
using IConnectix.CommonLibrary.Logging;
public partial class Global
{

    [Export("Application_Start", typeof(Action))]
    [ExportMetadata("Order", 6)]
    public void Application_Start_SetupLogging()
    {
        LogManager.Instance.Logger = Global.MEFCompositionContainer.GetExportedValueOrDefault<ILogger>();
    }

}