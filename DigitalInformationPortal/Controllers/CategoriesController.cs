using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Filters;
using DigitalInformationPortal.Models;
using DigitalInformationPortal.Models.DTOs;

namespace DigitalInformationPortal.Controllers
{
    [AdminAuthorize]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        // GET: /Categories
        public ActionResult Index()
        {
            ViewBag.Counts = _db.CategoryItems
                                .GroupBy(i => i.CategoryId)
                                .ToDictionary(g => g.Key, g => g.Count());
            ViewBag.ActiveCounts = _db.CategoryItems
                                      .Where(i => i.IsActive)
                                      .GroupBy(i => i.CategoryId)
                                      .ToDictionary(g => g.Key, g => g.Count());

            return View(_db.Categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.FormAction = "Create";
            int next = _db.Categories.Any() ? _db.Categories.Max(c => c.DisplayOrder) + 1 : 1;
            return View(new CategoryDto { Icon = "\U0001F4C1", Color = "blue", DisplayOrder = next, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoryDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FormAction = "Create";
                return View(model);
            }

            string name = model.Name.Trim();
            if (_db.Categories.Any(c => c.Name == name))
            {
                ModelState.AddModelError("Name", "A section with this name already exists.");
                ViewBag.FormAction = "Create";
                return View(model);
            }

            _db.Categories.Add(new Category
            {
                Name = name,
                Icon = model.Icon,
                Color = model.Color,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            });
            _db.SaveChanges();

            TempData["Success"] = "Section created. Now add documents or links to it.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var c = _db.Categories.Find(id);
            if (c == null) return HttpNotFound();

            ViewBag.FormAction = "Edit";
            return View(new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Icon = c.Icon,
                Color = c.Color,
                DisplayOrder = c.DisplayOrder,
                IsActive = c.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CategoryDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FormAction = "Edit";
                return View(model);
            }

            var c = _db.Categories.Find(model.Id);
            if (c == null) return HttpNotFound();

            string name = model.Name.Trim();
            if (_db.Categories.Any(x => x.Name == name && x.Id != model.Id))
            {
                ModelState.AddModelError("Name", "A section with this name already exists.");
                ViewBag.FormAction = "Edit";
                return View(model);
            }

            c.Name = name;
            c.Icon = model.Icon;
            c.Color = model.Color;
            c.DisplayOrder = model.DisplayOrder;
            c.IsActive = model.IsActive;
            _db.SaveChanges();

            TempData["Success"] = "Section saved.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Toggle(int id)
        {
            var c = _db.Categories.Find(id);
            if (c != null)
            {
                c.IsActive = !c.IsActive;
                _db.SaveChanges();
                TempData["Success"] = c.IsActive ? "Section is now visible." : "Section is now hidden.";
            }
            return RedirectToAction("Index");
        }

        // Deleting a section also deletes its items (cascade) and their uploaded files
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var c = _db.Categories.Find(id);
            if (c != null)
            {
                var items = _db.CategoryItems.Where(i => i.CategoryId == id).ToList();
                foreach (var it in items)
                    CategoryItemsController.DeletePhysicalFile(Server, it.FilePath);

                _db.Categories.Remove(c);
                _db.SaveChanges();
                TempData["Success"] = "Section and its items deleted.";
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}