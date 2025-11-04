namespace IConnectix.Application.Identity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddApplicationNameToApplicationUserModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "ApplicationName", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "ApplicationName");
        }
    }
}
