using DynamicData;
using IConnectix.CommonLibrary.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;

[Export(typeof(IDynamicDataErrorLogger))]
public class NLogDynamicDataErrorLogger : IDynamicDataErrorLogger
{
    [Import(typeof(ILogger), AllowDefault=true)]
    public ILogger Logger { get; set; }
    public void LogError(Exception e, string message = "", string refTableName = null, object refID = null)
    {
        this.Logger.LogError(e, message, null, refTableName, refID, 2);
    }
}