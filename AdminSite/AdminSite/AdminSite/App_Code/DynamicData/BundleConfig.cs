using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;


namespace DynamicData
{
    public static class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new StyleBundle("~/bundles/dynamicdata/styles").Include(
                //"~/Styles/DynamicData/DD.css",
                "~/Styles/DynamicData/filters.css",
                "~/Styles/DynamicData/controls.css",
                "~/Styles/DynamicData/gridview.css",
                "~/Styles/DynamicData/page.css",
                "~/Styles/DynamicData/form.css",
                "~/Styles/DynamicData/tabs.css",
                "~/Styles/DynamicData/validators.css"
                ));

            bundles.Add(new ScriptBundle("~/bundles/dynamicdata/scripts").Include(
                "~/Scripts/DynamicData/Environment.js",
                "~/Scripts/DynamicData/Overlay.js",
                "~/Scripts/DynamicData/BlockQ.js",
                "~/Scripts/DynamicData/Framing.js",
                "~/Scripts/DynamicData/DynamicHeader.js",
                "~/Scripts/DynamicData/DDFilters.js",
                "~/Scripts/DynamicData/DDTabs.js",
                "~/Scripts/DynamicData/DDViewDropdowns.js"
                ));

            bundles.Add(new StyleBundle("~/bundles/dynamicdata/scripts/styles").Include(
                "~/Scripts/DynamicData/styles/BlockQ.css",
                "~/Scripts/DynamicData/styles/Overlay.css"
                ));


            bundles.Add(new ScriptBundle("~/bundles/jquery.blockui").Include(
                "~/Scripts/jquery.blockUI*"
                ));

            bundles.Add(new ScriptBundle("~/bundles/jquery.colorbox").Include(
                "~/Scripts/colorbox/jquery.colorbox-min.js"
                ));
        }
    }
}
