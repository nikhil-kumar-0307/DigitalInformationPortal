using System;
using System.Linq;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Filters;
using DigitalInformationPortal.Models;
using DigitalInformationPortal.Models.DTOs;

namespace DigitalInformationPortal.Controllers
{
    [AdminAuthorize]
    public class LatestUpdatesController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        // GET: /LatestUpdates
        public ActionResult Index()
        {
            var list = _db.LatestUpdates
                          .OrderByDescending(u => u.PostedOn)
                          .ThenByDescending(u => u.Id)
                          .ToList();
            return View(list);
        }

        // GET: /LatestUpdates/Create
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.FormAction = "Create";
            return View(new LatestUpdateDto { PostedOn = DateTime.Today, Badge = "NEW", IsActive = true });
        }

        // POST: /LatestUpdates/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LatestUpdateDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FormAction = "Create";
                return View(model);
            }

            _db.LatestUpdates.Add(new LatestUpdate
            {
                Title = model.Title.Trim(),
                LinkUrl = string.IsNullOrWhiteSpace(model.LinkUrl) ? null : model.LinkUrl.Trim(),
                Badge = model.Badge,
                PostedOn = model.PostedOn,
                IsActive = model.IsActive
            });
            _db.SaveChanges();

            TempData["Success"] = "Update added successfully.";
            return RedirectToAction("Index");
        }

        // GET: /LatestUpdates/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var u = _db.LatestUpdates.Find(id);
            if (u == null) return HttpNotFound();

            ViewBag.FormAction = "Edit";
            return View(new LatestUpdateDto
            {
                Id = u.Id,
                Title = u.Title,
                LinkUrl = u.LinkUrl,
                Badge = u.Badge,
                PostedOn = u.PostedOn,
                IsActive = u.IsActive
            });
        }

        // POST: /LatestUpdates/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LatestUpdateDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FormAction = "Edit";
                return View(model);
            }

            var u = _db.LatestUpdates.Find(model.Id);
            if (u == null) return HttpNotFound();

            u.Title = model.Title.Trim();
            u.LinkUrl = string.IsNullOrWhiteSpace(model.LinkUrl) ? null : model.LinkUrl.Trim();
            u.Badge = model.Badge;
            u.PostedOn = model.PostedOn;
            u.IsActive = model.IsActive;
            _db.SaveChanges();

            TempData["Success"] = "Update saved successfully.";
            return RedirectToAction("Index");
        }

        // POST: /LatestUpdates/Toggle/5  (show / hide on home page)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Toggle(int id)
        {
            var u = _db.LatestUpdates.Find(id);
            if (u != null)
            {
                u.IsActive = !u.IsActive;
                _db.SaveChanges();
                TempData["Success"] = u.IsActive ? "Update is now visible." : "Update is now hidden.";
            }
            return RedirectToAction("Index");
        }

        // POST: /LatestUpdates/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var u = _db.LatestUpdates.Find(id);
            if (u != null)
            {
                _db.LatestUpdates.Remove(u);
                _db.SaveChanges();
                TempData["Success"] = "Update deleted.";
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