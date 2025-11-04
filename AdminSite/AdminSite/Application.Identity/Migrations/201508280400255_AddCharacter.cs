namespace IConnectix.Application.Identity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCharacter : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Character",
                c => new
                    {
                        Name = c.String(nullable: false, maxLength: 50),
                        Names = c.String(),
                        Descriptions = c.String(),
                    })
                .PrimaryKey(t => t.Name);
            
            AddColumn("dbo.AspNetUsers", "CharacterName", c => c.String(maxLength: 50));
            CreateIndex("dbo.AspNetUsers", "CharacterName");
            AddForeignKey("dbo.AspNetUsers", "CharacterName", "dbo.Character", "Name");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUsers", "CharacterName", "dbo.Character");
            DropIndex("dbo.AspNetUsers", new[] { "CharacterName" });
            DropColumn("dbo.AspNetUsers", "CharacterName");
            DropTable("dbo.Character");
        }
    }
}
