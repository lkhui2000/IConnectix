namespace IConnectix.Application.Identity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddApplicationNameToApplicationRoleModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetRoles", "ApplicationName", c => c.String());
            AddColumn("dbo.AspNetRoles", "Discriminator", c => c.String(nullable: false, maxLength: 128));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetRoles", "Discriminator");
            DropColumn("dbo.AspNetRoles", "ApplicationName");
        }
    }
}
