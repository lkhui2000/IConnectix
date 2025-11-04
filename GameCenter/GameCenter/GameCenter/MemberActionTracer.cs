using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using IConnectix.GameCenter.Extensions;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.GameCenter.Traces.MVC;

namespace IConnectix.GameCenter
{

    public interface IMemberActionTracer
    {
        void Trace(int? memberID, string action, string remarks, string ip, string url, int duration, string createdBy);
    }

    namespace Extensions
    {
        public static class MemberActionTraceFilterAttributeExtension
        {
            //public static void TraceMemberAction(this Controller controller, string remarks)
            //{
            //    var key = MemberActionTraceAttribute.MemberActionTraceViewDataKey;
            //    controller.ViewData[key] = ((controller.ViewData[key] as string) ?? "") + string.Format("[{0:yyyy-MM-dd hh:mm:sstt (+00:00)}] {1}", DateTime.UtcNow, remarks) + "\n";
            //}

            public static void TraceMemberAction(this Controller controller, string remarks, int? memberID = null)
            {
                var remarkKey = MemberActionTraceAttribute.MemberActionTraceViewDataKey;
                controller.ViewData[remarkKey] = ((controller.ViewData[remarkKey] as string) ?? "") + string.Format("[{0:yyyy-MM-dd hh:mm:sstt (+00:00)}] {1}", DateTime.UtcNow, remarks) + "\n";

                if (memberID == null) return;

                var memberIDKey = MemberActionTraceAttribute.MemberActionTraceMemberIDViewDataKey;
                controller.ViewData[memberIDKey] = memberID;
            }

        }
    }

    namespace Traces.MVC
    {
        public class MemberActionTraceAttribute : ActionFilterAttribute, IActionFilter
        {
            public IMemberActionTracer Tracer { get; set; }

            private DateTime startTime;

            private DateTime completeTime;

            private string action;


            public MemberActionTraceAttribute(string action)
            {
                this.action = action;
            }

            public override void OnActionExecuted(ActionExecutedContext filterContext)
            {
                base.OnActionExecuted(filterContext);
            }

            public override void OnActionExecuting(ActionExecutingContext filterContext)
            {
                startTime = DateTime.UtcNow;
                base.OnActionExecuting(filterContext);
            }

            public override void OnResultExecuted(ResultExecutedContext filterContext)
            {
                base.OnResultExecuted(filterContext);

                completeTime = DateTime.UtcNow;
                var viewData = filterContext.Controller.ViewData;
                var memberID = GetTraceMemberID(viewData) ?? filterContext.Controller.GetCurrentMemberID();
                var createdBy = filterContext.Controller.GetCurrentMemberCode();
                var url = filterContext.HttpContext.Request.Url.AbsoluteUri;
                var ip = filterContext.HttpContext.ApplicationInstance.Context.GetRequesterIP();
                var remark = GetActionTraceDetails(viewData);

                var sss = completeTime - startTime;

                if (this.Tracer != null)
                    this.Tracer.Trace(memberID, this.action, remark, ip, url, (completeTime - startTime).Milliseconds, createdBy);

            }


            public override void OnResultExecuting(ResultExecutingContext filterContext)
            {
                base.OnResultExecuting(filterContext);
            }


            internal static readonly string MemberActionTraceViewDataKey = "________MemberActionTraceFilterKey";
            private static string GetActionTraceDetails(ViewDataDictionary dic)
            {
                return dic[MemberActionTraceViewDataKey] as string;
            }


            internal static readonly string MemberActionTraceMemberIDViewDataKey = "________MemberActionTraceMemberIDViewDataKey";
            private static int? GetTraceMemberID(ViewDataDictionary dic)
            {
                return dic[MemberActionTraceMemberIDViewDataKey] as int?;
            }


        }
    }





}
