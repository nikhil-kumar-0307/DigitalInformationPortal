using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Filters;
using DigitalInformationPortal.Models;
using DigitalInformationPortal.Models.DTOs;

namespace DigitalInformationPortal.Controllers
{
    [AdminAuthorize]
    public class SliderImagesController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        private static readonly string[] AllowedExt = { ".jpg", ".jpeg", ".png", ".webp" };
        private const int MaxBytes = 5 * 1024 * 1024;   // 5 MB
        private const string UploadFolder = "~/Content/uploads/slider/";

        // GET: /SliderImages
        public ActionResult Index()
        {
            return View(_db.SliderImages.OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id).ToList());
        }

        // GET: /SliderImages/Create
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.FormAction = "Create";
            int next = _db.SliderImages.Any() ? _db.SliderImages.Max(s => s.DisplayOrder) + 1 : 1;
            return View(new SliderImageDto { DisplayOrder = next, IsActive = true });
        }

        // POST: /SliderImages/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SliderImageDto model)
        {
            if (model.ImageFile == null || model.ImageFile.ContentLength == 0)
                ModelState.AddModelError("ImageFile", "Please choose an image.");

            string savedPath = null;
            if (ModelState.IsValid)
                TrySaveImage(model.ImageFile, out savedPath);

            if (!ModelState.IsValid)
            {
                ViewBag.FormAction = "Create";
                return View(model);
            }

            _db.SliderImages.Add(new SliderImage
            {
                Caption = model.Caption.Trim(),
                ImagePath = savedPath,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive,
                UploadedOn = DateTime.Now
            });
            _db.SaveChanges();

            TempData["Success"] = "Image uploaded successfully.";
            return RedirectToAction("Index");
        }

        // GET: /SliderImages/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var s = _db.SliderImages.Find(id);
            if (s == null) return HttpNotFound();

            ViewBag.FormAction = "Edit";
            return View(new SliderImageDto
            {
                Id = s.Id,
                Caption = s.Caption,
                DisplayOrder = s.DisplayOrder,
                IsActive = s.IsActive,
                ExistingImagePath = s.ImagePath
            });
        }

        // POST: /SliderImages/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SliderImageDto model)
        {
            var s = _db.SliderImages.Find(model.Id);
            if (s == null) return HttpNotFound();

            string newPath = null;
            bool hasNewFile = model.ImageFile != null && model.ImageFile.ContentLength > 0;

            if (ModelState.IsValid && hasNewFile)
                TrySaveImage(model.ImageFile, out newPath);

            if (!ModelState.IsValid)
            {
                model.ExistingImagePath = s.ImagePath;
                ViewBag.FormAction = "Edit";
                return View(model);
            }

            if (hasNewFile)
            {
                DeleteImageFile(s.ImagePath);     // remove the old picture
                s.ImagePath = newPath;
            }

            s.Caption = model.Caption.Trim();
            s.DisplayOrder = model.DisplayOrder;
            s.IsActive = model.IsActive;
            _db.SaveChanges();

            TempData["Success"] = "Slide saved successfully.";
            return RedirectToAction("Index");
        }

        // POST: /SliderImages/Toggle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Toggle(int id)
        {
            var s = _db.SliderImages.Find(id);
            if (s != null)
            {
                s.IsActive = !s.IsActive;
                _db.SaveChanges();
                TempData["Success"] = s.IsActive ? "Slide is now visible." : "Slide is now hidden.";
            }
            return RedirectToAction("Index");
        }

        // POST: /SliderImages/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var s = _db.SliderImages.Find(id);
            if (s != null)
            {
                DeleteImageFile(s.ImagePath);
                _db.SliderImages.Remove(s);
                _db.SaveChanges();
                TempData["Success"] = "Slide deleted.";
            }
            return RedirectToAction("Index");
        }

        // ---------------- helpers ----------------
        private bool TrySaveImage(HttpPostedFileBase file, out string virtualPath)
        {
            virtualPath = null;
            string ext = Path.GetExtension(file.FileName ?? "").ToLowerInvariant();

            if (!AllowedExt.Contains(ext) || file.ContentType == null || !file.ContentType.StartsWith("image/"))
            {
                ModelState.AddModelError("ImageFile", "Only JPG, PNG or WEBP images are allowed.");
                return false;
            }
            if (file.ContentLength > MaxBytes)
            {
                ModelState.AddModelError("ImageFile", "Image must be 5 MB or smaller.");
                return false;
            }

            string folder = Server.MapPath(UploadFolder);
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString("N") + ext;   // never trust the client file name
            file.SaveAs(Path.Combine(folder, fileName));

            virtualPath = UploadFolder + fileName;
            return true;
        }

        private void DeleteImageFile(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath)) return;
            string physical = Server.MapPath(virtualPath);
            if (System.IO.File.Exists(physical))
                System.IO.File.Delete(physical);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}