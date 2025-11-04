using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Microsoft.AspNet.Identity;
using System.ComponentModel.Composition;
using IConnectix.Application.Identity.Migrations;
using System.Data.Entity.Migrations;
public partial class Global
{

    [Export("Application_Start", typeof(Action))]
    [ExportMetadata("Order", 5)]
    public void Application_Start_UpdateApplicationRoles()
    {
        var config = new Configuration();
        var migrator = new DbMigrator(config);
        migrator.Update();

        ApplicationRoleUpdater.UpdateApplicationRole(typeof(Authorizations));
    }

}