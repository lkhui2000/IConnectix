using DynamicData;
using IConnectix.CommonLibrary.Reporting;
using IConnectix.CommonLibrary.Reporting.Configuration;
using IConnectix.CommonLibrary.Extensions;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DynamicData_Default : PageBase
{

    [Import(typeof(IDynamicDataTimezoneOffsetProvider), AllowDefault = true)]
    public IDynamicDataTimezoneOffsetProvider TimezoneOffsetProvider { get; set; }


    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }



    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.Page.IsPostBack) return;

        this.SetupTitle();


        

        this.ConfigureReportViewer(this.ReportViewer);
        //this.ReportViewer.ServerReport.ReportPath = "/GameCenter/MemberWonlossReport";
        //this.ReportViewer.ServerReport.ReportServerUrl = new Uri("http://10.101.6.191:80/Reportserver/");
        //this.ReportViewer.ServerReport.ReportServerCredentials = new CustomReportCredentials("kh.lim", "Password123", "10.101.6.191");

        this.SetupTimezoneOffsetParam();

        this.SetupServerURLParam();

        this.SetupReportViewer();

        this.UserActionTracer.Trace(string.Format("Accessing Report Page - {0}", this.ReportViewer.ServerReport.DisplayName));
    }

    protected string ReportName
    {
        get
        {
            return this.RouteData.Values["Report"] as string;
        }
    }

    protected void SetupTitle()
    {
        var r = ReportSection.Instance.Reports.GetReport(this.ReportName);
        this.Page.Title = r.Title;
        this.litTitle.Text = r.Title;
        this.ReportViewer.ServerReport.DisplayName = r.Title;
    }

    private void SetupTimezoneOffsetParam()
    {
        
        var a = new Action(() =>
        {
            var envtimeZone = this.TimezoneOffsetProvider.GetEnvironmentTimezoneOffset();

            var rv = this.ReportViewer;
            var k = "timezoneOffset";
            var p = new ReportParameter() { Name = k, Visible = true };
            var v = this.Request.QueryString[k];
            p.Values.Add(string.IsNullOrEmpty(v) ? envtimeZone.ToString() : v);
            rv.ServerReport.SetParameters(p);
        });
        a.CallWithTryCatchEnvelope();
    }

    private void SetupServerURLParam()
    {

        var a = new Action(() =>
        {
            var url = this.Request.Url;
            var serverURL = string.Format("{0}://{1}{2}", url.Scheme, url.Host, url.IsDefaultPort ? "" : ":" + url.Port);
           
            var rv = this.ReportViewer;
            var k = "serverURL";
            var p = new ReportParameter() { Name = k, Visible = true };
            p.Values.Add(serverURL);
            rv.ServerReport.SetParameters(p);
        });
        a.CallWithTryCatchEnvelope();

    }

    private void SetupReportViewer()
    {
        this.ReportViewer.ProcessingMode = ProcessingMode.Remote;
        this.ReportViewer.KeepSessionAlive = true;
        this.ReportViewer.AsyncRendering = true ;
         
        //this.ReportViewer.ShowToolBar = false;
        //this.ReportViewer.ShowPageNavigationControls = false;
        //this.ReportViewer.ShowRefreshButton = false;
    }

}



