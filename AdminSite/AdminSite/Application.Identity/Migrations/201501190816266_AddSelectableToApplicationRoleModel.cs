namespace IConnectix.Application.Identity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSelectableToApplicationRoleModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetRoles", "Selectable", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetRoles", "Selectable");
        }
    }
}
