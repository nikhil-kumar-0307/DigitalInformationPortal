using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Models;
using DigitalInformationPortal.Models.DTOs;

namespace DigitalInformationPortal.Controllers
{
    public class HomeController : Controller
    {
        private const int PageSize = 10;

        public ActionResult Index()
        {
            var vm = new HomeViewModel
            {
                Slides = new List<SliderImage>(),
                Updates = new List<LatestUpdate>(),
                Sections = new List<HomeSectionDto>()
            };

            try
            {
                using (var db = new ApplicationDbContext())
                {
                    vm.Slides = db.SliderImages.AsNoTracking()
                                  .Where(s => s.IsActive)
                                  .OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id)
                                  .ToList();

                    vm.Updates = db.LatestUpdates.AsNoTracking()
                                   .Where(u => u.IsActive)
                                   .OrderByDescending(u => u.PostedOn).ThenByDescending(u => u.Id)
                                   .Take(15).ToList();

                    // only names and counts; items are loaded on demand
                    vm.Sections = db.Categories.AsNoTracking()
                                    .Where(c => c.IsActive && c.Items.Any(i => i.IsActive))
                                    .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
                                    .Select(c => new HomeSectionDto
                                    {
                                        Id = c.Id,
                                        Name = c.Name,
                                        Icon = c.Icon,
                                        Color = c.Color,
                                        ItemCount = c.Items.Count(i => i.IsActive)
                                    }).ToList();
                }
            }
            catch (Exception)
            {
                ViewBag.LoadError = true;
            }

            return View(vm);
        }

        // GET: /Home/SectionItems?id=1&q=policy&type=Document&page=1
        [HttpGet]
        public ActionResult SectionItems(int id, string q, string type, int page = 1)
        {
            using (var db = new ApplicationDbContext())
            {
                var query = db.CategoryItems.AsNoTracking()
                              .Where(i => i.IsActive && i.CategoryId == id && i.Category.IsActive);

                if (!string.IsNullOrWhiteSpace(q))
                {
                    q = q.Trim();
                    query = query.Where(i => i.Title.Contains(q));
                }
                if (type == "Document" || type == "Link")
                    query = query.Where(i => i.ItemType == type);

                return PagedJson(query, page, false);
            }
        }

        // GET: /Home/HubSearch?q=safety&page=1   (searches every section)
        [HttpGet]
        public ActionResult HubSearch(string q, int page = 1)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2)
                return Json(new { total = 0, page = 1, pages = 1, items = new object[0] }, JsonRequestBehavior.AllowGet);

            q = q.Trim();
            using (var db = new ApplicationDbContext())
            {
                var query = db.CategoryItems.AsNoTracking()
                              .Where(i => i.IsActive && i.Category.IsActive && i.Title.Contains(q));

                return PagedJson(query, page, true);
            }
        }

        private ActionResult PagedJson(IQueryable<CategoryItem> query, int page, bool withSection)
        {
            int total = query.Count();
            int pages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Min(Math.Max(1, page), pages);

            var rows = query.Include(i => i.Category)
                            .OrderByDescending(i => i.PostedOn).ThenByDescending(i => i.Id)
                            .Skip((page - 1) * PageSize).Take(PageSize)
                            .ToList();

            var items = rows.Select(i => new
            {
                title = i.Title,
                type = i.ItemType,
                href = i.ItemType == "Link" ? i.LinkUrl : Url.Content(i.FilePath),
                date = i.PostedOn.ToString("dd MMM yyyy"),
                section = withSection ? i.Category.Name : null
            }).ToList();

            return Json(new { total, page, pages, items }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}