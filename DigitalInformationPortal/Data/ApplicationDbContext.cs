using System.Data.Entity;
using DigitalInformationPortal.Models;

namespace DigitalInformationPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("name=DefaultConnection")
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LatestUpdate> LatestUpdates { get; set; }
        public DbSet<SliderImage> SliderImages { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CategoryItem> CategoryItems { get; set; }
    }
}