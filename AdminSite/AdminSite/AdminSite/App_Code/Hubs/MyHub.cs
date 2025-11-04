using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Hubs
{

    public class DynamicDataHub : Hub
    {

        public static void Notify(string modelName, string tableName, string action)
        {
            IHubContext c = GlobalHost.ConnectionManager.GetHubContext<DynamicDataHub>();
            c.Clients.All.Notify(modelName, tableName, action);
        }
 
    }
}