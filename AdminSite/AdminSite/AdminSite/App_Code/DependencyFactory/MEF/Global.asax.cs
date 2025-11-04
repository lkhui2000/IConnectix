using Autofac;
using Autofac.Integration.Web;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;


using IConnectix.CommonLibrary.Composition;
using System.ComponentModel.Composition.Hosting;
using DynamicData;
using System.Reflection;
using System.ComponentModel.Composition.Primitives;



public partial class Global : ICompositionContainerAccessProvider
{

    private static CompositionContainer _mefcontainer;


    private static int totalContainer = 10;
    private static long containerTakeCount = 0;
    private static CompositionContainer[] _mefcontainers;

    public CompositionContainer MEFContainer
    {
        get { return _mefcontainer; }
    }

    [Export("Application_Start", typeof(Action))]
    [ExportMetadata("Order", 1)]
    public void ConfigureMEFContainer()
    {
        //_commonCatalog = CatalogComposer.ComposeAllCurrentDomainAssembliesCatalog(new List<string> { "System", "Microsoft", "NLog", "Newtonsoft", "Autofac", "Castle", "NotAClue", "dotless", "AjaxControlToolkit", "AspNet", "HtmlAgilityPack", "JetBrains", "MS", "Resources", "SqlServerTypes", "WebGrease" });

        var aggCatalog = CatalogComposer.ComposeAllCurrentDomainAssembliesCatalog(new List<string> { "System", "Microsoft", "NLog", "Newtonsoft", "Autofac", "Castle", "NotAClue", "dotless", "AjaxControlToolkit", "AspNet", "HtmlAgilityPack", "JetBrains", "MS", "Resources", "SqlServerTypes", "WebGrease"});
        _mefcontainer = new CompositionContainer(aggCatalog, CompositionOptions.IsThreadSafe);

        _mefcontainers = new CompositionContainer[totalContainer];
        Enumerable.Range(0, totalContainer).ToList().ForEach(x => _mefcontainers[x] = new CompositionContainer(aggCatalog, CompositionOptions.IsThreadSafe));
    }

    private static ComposablePartCatalog _commonCatalog = null;

    public static CompositionContainer MEFCompositionContainer
    {
        get {
            lock (_mefcontainers)
            {
                containerTakeCount = containerTakeCount == Int64.MaxValue ? 0 : containerTakeCount;
                return _mefcontainers[containerTakeCount++ % totalContainer];
            }

            //return new CompositionContainer(_commonCatalog, CompositionOptions.IsThreadSafe | CompositionOptions.ExportCompositionService);
                
            //return _mefcontainer;
        }
    }

    
}


