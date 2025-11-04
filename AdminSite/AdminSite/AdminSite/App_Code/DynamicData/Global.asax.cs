using Autofac.Integration.Web;
using DynamicData.RouteHandlers;
using IConnectix.CommonLibrary.Composition;
using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
using NotAClue.Web.DynamicData;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.Optimization;
using System.Web.Routing;
public interface ISSSS
{
    string ModelName { get; }
}
public partial class Global
{
    private static List<MetaModel> defaultModels = new List<MetaModel>();
    //public static List<MetaModel> DefaultModels
    //{
    //    get { return defaultModels; }
    //}


    private static Dictionary<string, MetaModel> _metaModels = new Dictionary<string, MetaModel>();
    public static Dictionary<string, MetaModel> MetaModels
    {
        get
        {
            return _metaModels;
        }
    }

    [Export("Application_Start", typeof(Action))]
    [ExportMetadata("Order", 3)]
    public void ConfigureDynamicData()
    {
        var contexts = MEFCompositionContainer.GetExports<DbContext, IExportMetaModel>();

        if (contexts.Count() == 1)
            RegisterDynamicDataRoutes(RouteTable.Routes, contexts.FirstOrDefault());
        else
            RegisterMultiDataModelDynamicDataRoutes(RouteTable.Routes, contexts);

        DynamicData.BundleConfig.RegisterBundles(BundleTable.Bundles);
    }


    public static void RegisterMultiDataModelDynamicDataRoutes(RouteCollection routes, IEnumerable<Lazy<DbContext, IExportMetaModel>> dbContexts)
    {


        dbContexts.ToList().ForEach(x =>
        {
            var modelName = x.Metadata.ModelName as string;
            var model = new AdvancedMetaModel() {  };

            model.RegisterContext(new Microsoft.AspNet.DynamicData.ModelProviders.EFDataModelProvider(() => x.Value), new ContextConfiguration { ScaffoldAllTables = true });
            routes.Add(new DynamicDataRoute(modelName + "/{table}/{action}.aspx")
            {
                Constraints = new RouteValueDictionary(new { action = "List|Details|Edit|Insert" }),
                Model = model,
                RouteHandler = new DynamicData.CustomDynamicDataRouteHandler() { ModelName = modelName }
            });


            _metaModels.Add(modelName, model);

        });
        routes.Add(new MetaModelsRoute("{model}/Default.aspx") { RouteHandler = new MetaModelsRouteHandler() { MetaModels = _metaModels } });
    }

    public static void RegisterDynamicDataRoutes(RouteCollection routes, Lazy<DbContext, IExportMetaModel> context)
    {

        var model = new AdvancedMetaModel() { };
        defaultModels.Add(model);
        model.RegisterContext(new Microsoft.AspNet.DynamicData.ModelProviders.EFDataModelProvider(() => context.Value), new ContextConfiguration { ScaffoldAllTables = true });


        routes.Add(new DynamicDataRoute("{table}/{action}.aspx")
        {
            Constraints = new RouteValueDictionary(new { action = "List|Details|Edit|Insert" }),
            Model = model
        });

        routes.Add(new DynamicDataRoute("{table}/ListDetails.aspx")
        {
            Action = PageAction.List,
            ViewName = "ListDetails",
            Model = model
        });
    }

    /*
    private static MetaModel s_defaultModel = new AdvancedMetaModel();
    public static MetaModel DefaultModel
    {
        get { return s_defaultModel; }
    }
    */

    /*
    public static void RegisterDynamicDataRoutes(RouteCollection routes)
    {

        DefaultModel.RegisterContext(new Microsoft.AspNet.DynamicData.ModelProviders.EFDataModelProvider(() => new DataModels.GameCenterDataContext()), new ContextConfiguration { ScaffoldAllTables = true });

        
        routes.Add(new DynamicDataRoute("{table}/{action}.aspx")
        {
            Constraints = new RouteValueDictionary(new { action = "List|Details|Edit|Insert" }),
            Model = DefaultModel
        });

        routes.Add(new DynamicDataRoute("{table}/ListDetails.aspx")
        {
            Action = PageAction.List,
            ViewName = "ListDetails",
            Model = DefaultModel
        });
    }
    */
}


