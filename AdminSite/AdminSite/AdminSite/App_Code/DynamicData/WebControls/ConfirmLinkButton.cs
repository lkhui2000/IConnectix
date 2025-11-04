using IConnectix.CommonLibrary.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
//using IConnectix.SportsBookAgent.Helpers;

namespace DynamicData.WebControls
{



    public class ConfirmLinkButton : System.Web.UI.WebControls.LinkButton
    {
        public static string TemplateFilePath = "~/Scripts/DynamicData/WebControls/ConfirmButton.js";
        public static string TemplateScript = "";

        static ConfirmLinkButton()
        {
            TemplateScript = TemplateTransformer.ReadContentFromVirtualFilePath(TemplateFilePath);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            //if (this.Waiting.Disable ?? false) return;
            //var s = "$(document.body).ready(function(){document.iconnectix.Progress.Hide();});";
            //ScriptManager.RegisterClientScriptBlock(this.Page, typeof(MyButton), this.ClientID, s, true);
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            this.GetPostBackOptions();

            if (this.Waiting.Disable ?? false) return;
            var m = HttpUtility.HtmlEncode(this.Waiting.Message);
            var postBackOptions = this.GetPostBackOptions();
            var t = Resources.CommonMessageResource.Info;

            var s = TemplateTransformer.TransformTemplate(TemplateScript, new
            {
                ConfirmMessage = this.ConfirmMessage ?? "",
                WaitingMessage = m,
                WaitingDisabled = this.Waiting.Disable.ToString().ToLower(),
                WaitingTimeout = this.Waiting.Timeout,
                Title = t,
                this.ClientID,
                PostBackScript = this.GetPostBackScript(),
                WaitingCallBackFunction = String.IsNullOrEmpty(this.Waiting.CallBackFunction) ? "null" : this.Waiting.CallBackFunction
            });
            ScriptManager.RegisterStartupScript(this, typeof(ConfirmButton), this.ClientID, s, true);
        }

        private string GetPostBackScript()
        {
            var o = this.GetPostBackOptions();
            o.RequiresJavaScriptProtocol = false;
            o.ClientSubmit = true;
            var ps = this.Page.ClientScript.GetPostBackEventReference(o, false);
            return ps;
        }



        public string ConfirmMessage
        {
            get
            {
                return this.ViewState["ConfirmMessage"] as string;
            }
            set
            {
                this.ViewState["ConfirmMessage"] = value;
            }

        }

        public WaitingMessage Waiting
        {
            get
            {
                var r = this.ViewState["Waiting"] as WaitingMessage;
                if (r == null)
                {
                    r = new WaitingMessage() { CallBackFunction = null, Disable = false, Message = Resources.CommonControlKeywordResource.ProgressWaitingMessage, Timeout = 1000 };
                    this.ViewState["Waiting"] = r;
                }
                return r;
            }
            set
            {
                this.ViewState["Waiting"] = value;
            }
        }
    }



}


