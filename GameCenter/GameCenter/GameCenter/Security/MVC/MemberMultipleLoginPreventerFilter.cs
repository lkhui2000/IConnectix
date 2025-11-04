using System.Diagnostics;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace IConnectix.GameCenter.Security.MVC
{
    public class MemberMultipleLoginPreventerFilter : AuthorizeAttribute
    {
        internal static readonly string MemberSessionKey = "___SessionId";

        public IMemberMultipleLoginPreventerRepository Repository { get; set; }

        public IMemberManager MemberManager { get; set; }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            Debug.WriteLine((filterContext.ActionDescriptor).ControllerDescriptor.ControllerName.ToString());
            Debug.WriteLine((filterContext.ActionDescriptor).ActionName.ToString());
            bool skipAuthorization = filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true)
                                    || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true);

            if (!skipAuthorization)
            {
                if (filterContext.HttpContext.User.Identity.IsAuthenticated)
                {
                    if (this.IsMemberLoginOtherPlace())
                    {
                        if (!filterContext.IsChildAction)
                            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { action = "Logout", controller = "Account" }));
                    }
                }
            }
        }

        private bool IsMemberLoginOtherPlace()
        {
            var httpctx = HttpContext.Current;
            var memberCode = httpctx.User.Identity.Name;
            if (string.IsNullOrEmpty(memberCode)) return false;

            int memberId = this.MemberManager.GetMember(memberCode).ID;

            if (httpctx.Session != null)
            {
                if (httpctx.Session[MemberSessionKey] == null || string.IsNullOrEmpty(httpctx.Session[MemberSessionKey].ToString()))
                {
                    return true; // force logout after SessionId Missing even inside the IsAuthenticated
                }

                var memberSessionObj = this.GetMemberSession(memberId);
                return (memberSessionObj.SessionId != httpctx.Session[MemberSessionKey].ToString()) ? true : false;
            }
            else
            {
                return false;
            }
        }

        private MemberSessionObject GetMemberSession(int memberId)
        {
            return this.Repository.GetMemberSession(memberId);
        }

        public void RegisterLoginSession(MemberSessionObject obj)
        {
            var httpctx = HttpContext.Current;
            this.InsertMemberSession(obj);
            httpctx.Session[MemberSessionKey] = obj.SessionId;
        }

        private void InsertMemberSession(MemberSessionObject obj)
        {
            this.Repository.InsertMemberSession(obj);
            //this.Repository.InsertMemberSession(obj);
        }
    }
}