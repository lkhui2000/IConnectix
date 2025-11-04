using DynamicData.RouteHandlers;
using IConnectix.Application.Identity;
using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using IConnectix.CommonLibrary.Extensions;

public interface IUserActionTracer
{
    void Trace(string remarks);
}

public interface IDynamicDataUserActionTracer
{
    void Trace(string remarks, string keys, string model, string table, string action);
    void Trace(string remarks, string keys = null);

}

public interface IApplicationUserIdentity
{
    ApplicationUser GetCurrentUser();
}


[Export(typeof(IApplicationUserIdentity))]
public class ApplicationUserIdentity : IApplicationUserIdentity
{
    public ApplicationUser GetCurrentUser()
    {
        var user = HttpContext.Current.GetCurrentUser();
        return user;
    }

}


[Export(typeof(IDynamicDataUserActionTracer))]
[Export(typeof(IUserActionTracer))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class NLogDynamicDataUserActionTracer : IDynamicDataUserActionTracer, IUserActionTracer
{
    [Import(typeof(IApplicationUserIdentity), AllowDefault=true)]
    public IApplicationUserIdentity ApplicationUserIdentity { get; set; }
    public void Trace(string remarks, string keys, string model, string table, string action)
    {
        this.SaveTrace(remarks, keys, model, table, action);
    }

    public void Trace(string remarks, string keys = null)
    {
        var context = HttpContext.Current;
        
        var routeDic = context.Request.RequestContext.RouteData.Values;
        var model = MetaModelsRouteHandler.GetModelName(context);
        var table = routeDic["table"] as string;
        var action = routeDic["action"] as string;
        this.Trace(remarks, keys, model, table, action);
    }



    void IUserActionTracer.Trace(string remarks)
    {
        this.SaveTrace(remarks);
    }

    private void SaveTrace(string remarks, string keys = null, string model = null, string table = null, string action = null)
    {
        var skipFrames = 3;
        StackFrame frame = new StackFrame(skipFrames, false);
        var method = frame.GetMethod();
        var loggerName = method.DeclaringType.FullName;
        var log = NLog.LogManager.GetLogger(loggerName);
        var le = LogEventInfo.Create(LogLevel.Trace, loggerName, remarks);
        this.FillUpEventInfo(le, keys, model, table, action);
        log.Log(le);
    }

    private void FillUpEventInfo(LogEventInfo info, string keys = null, string model = null, string table = null, string action = null)
    {

        var user = this.ApplicationUserIdentity.GetCurrentUser();
        if (user == null) return;

        var context = HttpContext.Current;
        var url = context.Request.Url.AbsoluteUri;
        var ip = context.GetRequesterIP();

        var dic = info.Properties;
        dic["model"] = model;
        dic["table"] = table;
        dic["action"] = action;
        dic["keys"] = keys;
        dic["userID"] = user.Id;
        dic["url"] = url;
        dic["ip"] = ip;
        dic["createdBy"] = user.UserName;
        dic["createdDate"] = DateTime.UtcNow;
    }






}