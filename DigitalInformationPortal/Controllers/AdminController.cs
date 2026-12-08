using System.Linq;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Filters;

namespace DigitalInformationPortal.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        public ActionResult Index()
        {
            ViewBag.TotalUsers = _db.Employees.Count();
            ViewBag.TotalUpdates = _db.LatestUpdates.Count();
            ViewBag.TotalSlides = _db.SliderImages.Count();
            ViewBag.ActiveSlides = _db.SliderImages.Count(s => s.IsActive);
            return View(_db.Employees.OrderBy(e => e.Id).ToList());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}