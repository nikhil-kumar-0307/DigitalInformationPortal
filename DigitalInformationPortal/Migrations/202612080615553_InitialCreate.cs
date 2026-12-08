namespace DigitalInformationPortal.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmpCode = c.String(nullable: false, maxLength: 50),
                        Name = c.String(nullable: false, maxLength: 100),
                        Password = c.String(nullable: false, maxLength: 200),
                        Role = c.String(nullable: false, maxLength: 20),
                        Department = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.EmpCode, unique: true, name: "IX_Employee_EmpCode");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.Employees", "IX_Employee_EmpCode");
            DropTable("dbo.Employees");
        }
    }
}
