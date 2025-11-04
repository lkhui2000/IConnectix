using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;

namespace AdminSite
{

    public class BundleConfig
    {
        // For more information on Bundling, visit http://go.microsoft.com/fwlink/?LinkID=303951
        public static void RegisterBundles(BundleCollection bundles)
        {

            bundles.Add(new ScriptBundle("~/bundles/WebFormsJs").Include(
                            "~/Scripts/WebForms/WebForms.js",
                            "~/Scripts/WebForms/WebUIValidation.js",
                            "~/Scripts/WebForms/MenuStandards.js",
                            "~/Scripts/WebForms/Focus.js",
                            "~/Scripts/WebForms/GridView.js",
                            "~/Scripts/WebForms/DetailsView.js",
                            "~/Scripts/WebForms/TreeView.js",
                            "~/Scripts/WebForms/WebParts.js"));

            // Order is very important for these files to work, they have explicit dependencies
            bundles.Add(new ScriptBundle("~/bundles/MsAjaxJs").Include(
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjax.js",
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjaxApplicationServices.js",
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjaxTimer.js",
                    "~/Scripts/WebForms/MsAjax/MicrosoftAjaxWebForms.js"));

            // Use the Development version of Modernizr to develop with and learn from. Then, when you’re
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                            "~/Scripts/modernizr-*"));


            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                "~/Styles/Bootstrap/js/bootstrap.js"
                //, "~/Content/Bootstrap/js/dropdowns-enhancement.js"
                ));
            bundles.Add(new ScriptBundle("~/bundles/bootstrapcontrols").Include(
                "~/Scripts/BootstrapControls/bootstrap-multiselect/bootstrap-multiselect.js"
                , "~/Scripts/BootstrapControls/bootstrap-datetimepicker/bootstrap-datetimepicker.min.js"
                //, "~/Content/Bootstrap/js/dropdowns-enhancement.js"
                ));
            
            bundles.Add(new StyleBundle("~/bundles/bootstrap/styles").Include(
                "~/Styles/Bootstrap/css/bootstrap.css",
                "~/Styles/Bootstrap/customs/custom-theme.less"
                //"~/Content/Bootstrap/css/font-awesome.css", 
                //"~/Content/Bootstrap/css/dropdowns-enhancement.css",
                //"~/Content/Bootstrap/css/style.css"
                ));

            bundles.Add(new StyleBundle("~/bundles/fontawesome/styles").Include(
                "~/Styles/FontAwesome/css/font-awesome.css"
                ));

            bundles.Add(new StyleBundle("~/bundles/site/styles").Include(
                "~/Styles/Site/Site.less"
                ));

            bundles.Add(new ScriptBundle("~/bundles/jquery.blockui").Include(
                "~/Scripts/jquery.blockUI*"
                ));

            bundles.Add(new ScriptBundle("~/bundles/jquery.colorbox").Include(
                "~/Scripts/colorbox/jquery.colorbox-min.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/jquery.cookie").Include(
                "~/Scripts/jquery.cookie.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/require").Include(
                "~/Scripts/require.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/moment").Include(
                "~/Scripts/moment.js",
                "~/Scripts/moment-with-locales.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/signalr").Include(
                "~/Scripts/jquery.signalR-2.2.0.min.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/jquery.freetile").Include(
                "~/Scripts/jquery.freetile.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/jquery.purl").Include(
                "~/Scripts/purl.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/site").Include(
                "~/Scripts/site/clock.js",
                "~/Scripts/site/MultiselectDropdown.js",
                "~/Scripts/site/FreeTileContent.js",
                "~/Scripts/site/DatetimePicker.js"
                ));

            ScriptManager.ScriptResourceMapping.AddDefinition(
                "respond",
                new ScriptResourceDefinition
                {
                    Path = "~/Scripts/respond.min.js",
                    DebugPath = "~/Scripts/respond.js",
                });
        }
    }
}