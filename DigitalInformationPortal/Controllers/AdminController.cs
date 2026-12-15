using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Filters;
using DigitalInformationPortal.Models.DTOs;

namespace DigitalInformationPortal.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        public ActionResult Index()
        {
            var vm = new DashboardViewModel
            {
                AdminName = Session["Name"] as string ?? "Admin"
            };

            // users (counts from the database, table shows only the first 5)
            vm.TotalUsers = _db.Employees.Count();
            vm.AdminCount = _db.Employees.Count(u => u.Role == "Admin");
            vm.EmployeeCount = vm.TotalUsers - vm.AdminCount;
            vm.Users = _db.Employees.AsNoTracking().OrderBy(e => e.Id).Take(5).ToList();

            // latest updates
            vm.TotalUpdates = _db.LatestUpdates.Count();
            vm.ActiveUpdates = _db.LatestUpdates.Count(u => u.IsActive);
            vm.RecentUpdates = _db.LatestUpdates.AsNoTracking()
                                  .OrderByDescending(u => u.PostedOn).ThenByDescending(u => u.Id)
                                  .Take(5).ToList();

            // slider
            vm.TotalSlides = _db.SliderImages.Count();
            vm.ActiveSlides = _db.SliderImages.Count(s => s.IsActive);

            // sections and items
            vm.TotalSections = _db.Categories.Count();
            vm.ActiveSections = _db.Categories.Count(c => c.IsActive);
            vm.TotalItems = _db.CategoryItems.Count();
            vm.ActiveItems = _db.CategoryItems.Count(i => i.IsActive);
            vm.DocumentCount = _db.CategoryItems.Count(i => i.ItemType == "Document");
            vm.LinkCount = _db.CategoryItems.Count(i => i.ItemType == "Link");

            vm.RecentItems = _db.CategoryItems.AsNoTracking()
                                .Include(i => i.Category)
                                .OrderByDescending(i => i.PostedOn).ThenByDescending(i => i.Id)
                                .Take(6).ToList();

            var allSections = _db.Categories.AsNoTracking()
                                 .Select(c => new SectionSummaryDto
                                 {
                                     Id = c.Id,
                                     Name = c.Name,
                                     Icon = c.Icon,
                                     Color = c.Color,
                                     IsActive = c.IsActive,
                                     Total = c.Items.Count(),
                                     Visible = c.Items.Count(i => i.IsActive)
                                 }).ToList();

            // active sections with nothing visible (hidden on the home page)
            vm.EmptySectionCount = allSections.Count(s => s.IsActive && s.Visible == 0);

            // dashboard list: only the top 6 by number of items
            vm.Sections = allSections
                            .Where(s => s.Total > 0)
                            .OrderByDescending(s => s.Total)
                            .ThenBy(s => s.Name)
                            .Take(6)
                            .ToList();

            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}