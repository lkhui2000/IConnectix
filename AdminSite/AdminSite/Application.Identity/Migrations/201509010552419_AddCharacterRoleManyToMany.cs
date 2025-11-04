namespace IConnectix.Application.Identity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCharacterRoleManyToMany : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CharacterRole",
                c => new
                    {
                        CharacterName = c.String(nullable: false, maxLength: 50),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.CharacterName, t.RoleId })
                .ForeignKey("dbo.Character", t => t.CharacterName, cascadeDelete: true)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.CharacterName)
                .Index(t => t.RoleId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CharacterRole", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.CharacterRole", "CharacterName", "dbo.Character");
            DropIndex("dbo.CharacterRole", new[] { "RoleId" });
            DropIndex("dbo.CharacterRole", new[] { "CharacterName" });
            DropTable("dbo.CharacterRole");
        }
    }
}
