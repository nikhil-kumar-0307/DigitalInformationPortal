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
        }
    }
}