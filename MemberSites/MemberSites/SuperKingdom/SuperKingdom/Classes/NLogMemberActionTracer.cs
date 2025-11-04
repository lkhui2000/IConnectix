using IConnectix.GameCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using NLog;
using System.Diagnostics;

namespace SuperKingdom.Classes
{
    public class NLogMemberActionTracer : IMemberActionTracer
    {
        public void Trace(int? memberID, string action, string remarks, string ip, string url, int duration, string createdBy)
        {
            var skipFrames = 3;
            StackFrame frame = new StackFrame(skipFrames, false);
            var method = frame.GetMethod();
            var loggerName = method.DeclaringType.FullName;
            var log = LogManager.GetLogger(loggerName);
            var le = LogEventInfo.Create(LogLevel.Info, loggerName, action);
            this.FillUpEventInfo(le, memberID, action, remarks, ip, url, duration, createdBy);
            log.Log(le);
            
        }

        private void FillUpEventInfo(LogEventInfo info, int? memberID, string action, string remarks, string ip, string url, int duration, string createdBy)
        {


            var dic = info.Properties;
            dic["memberID"] = memberID;
            dic["action"] = action;
            dic["remarks"] = remarks;
            dic["ipAddress"] = ip;
            dic["url"] = url;
            dic["duration"] = duration;
            dic["createdBy"] = createdBy;
            dic["createdDate"] = DateTime.UtcNow;
        }
    }
}