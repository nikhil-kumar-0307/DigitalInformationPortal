namespace DigitalInformationPortal.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCategoriesAndItems : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Icon = c.String(maxLength: 10),
                        Color = c.String(nullable: false, maxLength: 20),
                        DisplayOrder = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CategoryItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CategoryId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 250),
                        ItemType = c.String(nullable: false, maxLength: 20),
                        FilePath = c.String(maxLength: 300),
                        FileName = c.String(maxLength: 250),
                        LinkUrl = c.String(maxLength: 500),
                        PostedOn = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .Index(t => t.CategoryId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CategoryItems", "CategoryId", "dbo.Categories");
            DropIndex("dbo.CategoryItems", new[] { "CategoryId" });
            DropTable("dbo.CategoryItems");
            DropTable("dbo.Categories");
        }
    }
}
