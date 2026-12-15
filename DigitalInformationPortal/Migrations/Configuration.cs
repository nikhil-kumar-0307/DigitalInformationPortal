namespace DigitalInformationPortal.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using DigitalInformationPortal.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<DigitalInformationPortal.Data.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DigitalInformationPortal.Data.ApplicationDbContext context)
        {
            //  This method will be called after migrating to the latest version.

            // AddOrUpdate matches on EmpCode, so running Update-Database again
            // will not create duplicate users.
            context.Employees.AddOrUpdate(
                e => e.EmpCode,
                new Employee
                {
                    EmpCode = "admin",
                    Name = "Portal Admin",
                    Password = "Admin@123",
                    Role = "Admin",
                    Department = "IT"
                },
                new Employee
                {
                    EmpCode = "100001",
                    Name = "Rahul Kumar",
                    Password = "Emp@123",
                    Role = "Employee",
                    Department = "Operations"
                },
                new Employee
                {
                    EmpCode = "100002",
                    Name = "Anita Singh",
                    Password = "Emp@123",
                    Role = "Employee",
                    Department = "HR"
                }
            );
            context.LatestUpdates.AddOrUpdate(
                u => u.Title,
                new LatestUpdate { Title = "Annual Maintenance Schedule for Unit-5 released", Badge = "NEW", PostedOn = new DateTime(2026, 12, 8), IsActive = true },
                new LatestUpdate { Title = "Circular: Revised shift timings for control room staff", Badge = "NEW", PostedOn = new DateTime(2026, 12, 7), IsActive = true },
                new LatestUpdate { Title = "Ash utilization crosses 100% for November", Badge = "INFO", PostedOn = new DateTime(2026, 12, 5), IsActive = true },
                new LatestUpdate { Title = "Training calendar for Jan-Mar 2027 published", Badge = "INFO", PostedOn = new DateTime(2026, 12, 3), IsActive = true },
                new LatestUpdate { Title = "Holiday list for the year 2027 uploaded", Badge = "NOTICE", PostedOn = new DateTime(2026, 12, 1), IsActive = true }
            );
            context.Categories.AddOrUpdate(
                c => c.Name,
                new Category { Name = "Safety", Icon = "\U0001F6E1", Color = "red", DisplayOrder = 1, IsActive = true },
                new Category { Name = "IT", Icon = "\U0001F4BB", Color = "blue", DisplayOrder = 2, IsActive = true },
                new Category { Name = "HR", Icon = "\U0001F465", Color = "green", DisplayOrder = 3, IsActive = true },
                new Category { Name = "Finance", Icon = "\U0001F4B0", Color = "yellow", DisplayOrder = 4, IsActive = true },
                new Category { Name = "Maintenance", Icon = "\U0001F527", Color = "orange", DisplayOrder = 5, IsActive = true },
                new Category { Name = "Operations", Icon = "\U0001F3ED", Color = "purple", DisplayOrder = 6, IsActive = true },
                new Category { Name = "Quality", Icon = "\U00002705", Color = "green", DisplayOrder = 7, IsActive = true },
                new Category { Name = "Security", Icon = "\U0001F512", Color = "red", DisplayOrder = 8, IsActive = true },
                new Category { Name = "Training", Icon = "\U0001F393", Color = "blue", DisplayOrder = 9, IsActive = true },
                new Category { Name = "Administration", Icon = "\U0001F4C1", Color = "gray", DisplayOrder = 10, IsActive = true },
                new Category { Name = "Customer Service", Icon = "\U0001F4DE", Color = "blue", DisplayOrder = 11, IsActive = true },
                new Category { Name = "Production", Icon = "\U0001F3ED", Color = "orange", DisplayOrder = 12, IsActive = true },
                new Category { Name = "Logistics", Icon = "\U0001F69A", Color = "purple", DisplayOrder = 13, IsActive = true },
                new Category { Name = "Inventory", Icon = "\U0001F4E6", Color = "yellow", DisplayOrder = 14, IsActive = true },
                new Category { Name = "Legal", Icon = "\U00002696", Color = "gray", DisplayOrder = 15, IsActive = true },
                new Category { Name = "Marketing", Icon = "\U0001F4E2", Color = "pink", DisplayOrder = 16, IsActive = true },
                new Category { Name = "Research & Development", Icon = "\U0001F52C", Color = "purple", DisplayOrder = 17, IsActive = true },
                new Category { Name = "Environment", Icon = "\U0001F33F", Color = "green", DisplayOrder = 18, IsActive = true },
                new Category { Name = "Compliance", Icon = "\U0001F4CB", Color = "red", DisplayOrder = 19, IsActive = true },
                new Category { Name = "General", Icon = "\U0001F4CC", Color = "gray", DisplayOrder = 20, IsActive = true }
        );
        }
    }
}