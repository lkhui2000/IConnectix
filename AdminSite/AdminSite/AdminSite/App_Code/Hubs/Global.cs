using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Microsoft.AspNet.Identity;
using System.ComponentModel.Composition;
using IConnectix.Application.Identity.Migrations;
using System.Data.Entity.Migrations;
using System.Web.Routing;
using System.Data.SqlClient;
using System.Web.Configuration;
public partial class Global
{

    /*
CREATE QUEUE ChangedNotificationQueue;
CREATE SERVICE ChangedNotificationService ON QUEUE ChangedNotificationQueue ([http://schemas.microsoft.com/SQL/Notifications/PostQueryNotification]);

GRANT SUBSCRIBE QUERY NOTIFICATIONS TO [sbuser]; 
 */


    public static List<SqlDbChangeNotifier> dbChangeNotifiers = new List<SqlDbChangeNotifier>();
    private bool enableDBChangeNotifier = false;
 
    [Export("Application_Start", typeof(Action))]
    [ExportMetadata("Order", 7)]
    public void Application_Start_SetupDBChangeNotifiers()
    {
        if(!enableDBChangeNotifier) return;

        var connGameCenterDB = WebConfigurationManager.ConnectionStrings["GameCenterDBConnection"];

        //dbChangeNotifiers.Add(new SqlDbChangeNotifier("aa", connGameCenterDB));
    }


    [Export("Application_End", typeof(Action))]
    public void Application_End_DisposeDBChangeNotifiers()
    {
        if (!enableDBChangeNotifier) return;

        dbChangeNotifiers.ForEach(x =>
        {
            x.Stop();
        });
    }

}