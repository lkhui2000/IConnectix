using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using NLog;

public static class LogExtensions
{
    public static bool TryCatchLog(this Action act, string message = "", string source = null, string refTableName = null, object refID = null)
    {
        try
        {
            act();
            return true;
        }
        catch (Exception e)
        {
            // DO log here 
            e.LogIt(message, source, refTableName, refID, 2);
            return false;
        }
    }

    public static void LogIt(this Exception e, string message = "", string source = null, string refTableName = null, object refID = null, int skipFrames = 1)
    {
        StackFrame frame = new StackFrame(skipFrames, false);
        var method = frame.GetMethod();
        var loggerName = method.DeclaringType.FullName;
        var log = NLog.LogManager.GetLogger(loggerName);

        var le = LogEventInfo.Create(LogLevel.Error, loggerName, message, e);
        le.Properties["RefID"] = refID;
        le.Properties["RefTableName"] = refTableName;
        le.Properties["Source"] = source ?? loggerName;
        le.Properties["CreatedBy"] = null;
        le.Properties["CreatedDate"] = DateTime.UtcNow;
        log.Log(le);
    }


}
