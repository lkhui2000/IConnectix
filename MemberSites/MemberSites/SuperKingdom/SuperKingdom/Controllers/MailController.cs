using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class MailController : Controller
    {
        [Authorize]
        [HttpGet]
        public JsonResult MailDetail(Member member)
        {
            int MailID = 123;
            string MailSubject = "Hc88欢迎您的加入！";
            string MailContent = "Hi，欢迎加入Avaqa。目前我们已经提供了苹果、安卓全站客户端，全面支持手机存提款+任何BC游戏，是亚洲手机BC的领航者。支付宝存款请在充值选项中选择“极速转账”，再选择支付宝即可。转账时千万别忘记填写附言才能自动到账。";

            //if (member.PhoneNumber == null)
            //{
            //    IsVerify = false;
            //}
            //if (member.AccountNumber == null)
            //{
            //    IsVerify = false;
            //}
            return Json(new { MailSubject = MailSubject, MailContent = MailContent }, JsonRequestBehavior.AllowGet);
        }
    }
}