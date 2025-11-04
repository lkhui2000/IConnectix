using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using IConnectix.CommonLibrary.DynamicData;
using System.Web.Routing;
using DynamicData.RouteHandlers;
using System.Data.Entity;
using IConnectix.CommonLibrary.DynamicData.DataAnnotations;

namespace DynamicData
{

    public static class MetaModelExtension
    {
        //private static Dictionary<MetaModel, Lazy<DbContext, IExportMetaModel>> dic = new Dictionary<MetaModel,Lazy<DbContext,IExportMetaModel>>();
        private static Dictionary<MetaModel, IExportMetaModel> dic = new Dictionary<MetaModel, IExportMetaModel>();

        
        
        public static string GetTablesListPath(this MetaModel model)
        {
            var name = model.GetModelName();
            if (!string.IsNullOrEmpty(name)) {
                var d = RouteTable.Routes.GetVirtualPath(HttpContext.Current.Request.RequestContext, new RouteValueDictionary() { { "model", name } });
                if (d != null)
                    return d.VirtualPath;
            }
            return string.Empty;
        }

        public static string GetModelName(this MetaModel model)
        {
            return Global.MetaModels.Where(x => x.Value == model).FirstOrDefault().Key;
        }

        public static string GetDisplayName(this MetaModel model)
        {
            InitializeDic();

            var meta = dic[model];
            return (meta.ResourceType == null || string.IsNullOrEmpty(meta.ResourceName)) ? meta.ModelName : GetResourceProperty(meta.ResourceType, meta.ResourceName);
        }

        private static string GetResourceProperty(Type type, string name)
        {
            return type.GetProperty(name).GetValue(null) as string;
        }

        private static bool _initialized = false;
        private static void InitializeDic()
        {
            if (_initialized) return;

            IEnumerable<Lazy<DbContext, IExportMetaModel>> exports = null;

            //var exports = Global.MEFCompositionContainer.GetExports<DbContext, IExportMetaModel>();

            var container = Global.MEFCompositionContainer;
            lock (container) {
                exports = container.GetExports<DbContext, IExportMetaModel>();
            }
            
            Global.MetaModels.ToList().ForEach(x =>
            {
                dic[x.Value] = exports.Where(y => y.Metadata.ModelName == x.Key).FirstOrDefault().Metadata;
            });

            _initialized = true;
            
        }



    }
}