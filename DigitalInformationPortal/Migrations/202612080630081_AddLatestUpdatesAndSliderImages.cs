namespace DigitalInformationPortal.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddLatestUpdatesAndSliderImages : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LatestUpdates",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        LinkUrl = c.String(maxLength: 500),
                        Badge = c.String(nullable: false, maxLength: 20),
                        PostedOn = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SliderImages",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Caption = c.String(nullable: false, maxLength: 200),
                        ImagePath = c.String(nullable: false, maxLength: 300),
                        DisplayOrder = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        UploadedOn = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.SliderImages");
            DropTable("dbo.LatestUpdates");
        }
    }
}
