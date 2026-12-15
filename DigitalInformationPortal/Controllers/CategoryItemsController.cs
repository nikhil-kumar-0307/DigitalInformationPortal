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
    public class CategoryItemsController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        private static readonly string[] AllowedExt =
            { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".jpg", ".jpeg", ".png", ".txt" };
        private const int MaxBytes = 8 * 1024 * 1024;   // 8 MB
        private const string UploadFolder = "~/Content/uploads/docs/";

        // GET: /CategoryItems?categoryId=1
        public ActionResult Index(int categoryId)
        {
            var cat = _db.Categories.Find(categoryId);
            if (cat == null) return HttpNotFound();

            ViewBag.Category = cat;
            var items = _db.CategoryItems
                           .Where(i => i.CategoryId == categoryId)
                           .OrderByDescending(i => i.PostedOn).ThenByDescending(i => i.Id)
                           .ToList();
            return View(items);
        }

        [HttpGet]
        public ActionResult Create(int categoryId)
        {
            var cat = _db.Categories.Find(categoryId);
            if (cat == null) return HttpNotFound();

            ViewBag.Category = cat;
            ViewBag.FormAction = "Create";
            return View(new CategoryItemDto
            {
                CategoryId = categoryId,
                ItemType = "Document",
                PostedOn = DateTime.Today,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoryItemDto model)
        {
            var cat = _db.Categories.Find(model.CategoryId);
            if (cat == null) return HttpNotFound();

            string savedPath = null, savedName = null;
            ValidateItem(model, null);

            bool hasFile = model.DocFile != null && model.DocFile.ContentLength > 0;
            if (ModelState.IsValid && model.ItemType == "Document" && hasFile)
                TrySaveFile(model.DocFile, out savedPath, out savedName);

            if (!ModelState.IsValid)
            {
                ViewBag.Category = cat;
                ViewBag.FormAction = "Create";
                return View(model);
            }

            _db.CategoryItems.Add(new CategoryItem
            {
                CategoryId = model.CategoryId,
                Title = model.Title.Trim(),
                ItemType = model.ItemType,
                FilePath = model.ItemType == "Document" ? savedPath : null,
                FileName = model.ItemType == "Document" ? savedName : null,
                LinkUrl = model.ItemType == "Link" ? model.LinkUrl.Trim() : null,
                PostedOn = model.PostedOn,
                IsActive = model.IsActive
            });
            _db.SaveChanges();

            TempData["Success"] = "Item added.";
            return RedirectToAction("Index", new { categoryId = model.CategoryId });
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var it = _db.CategoryItems.Find(id);
            if (it == null) return HttpNotFound();

            ViewBag.Category = _db.Categories.Find(it.CategoryId);
            ViewBag.FormAction = "Edit";
            return View(new CategoryItemDto
            {
                Id = it.Id,
                CategoryId = it.CategoryId,
                Title = it.Title,
                ItemType = it.ItemType,
                LinkUrl = it.LinkUrl,
                PostedOn = it.PostedOn,
                IsActive = it.IsActive,
                ExistingFilePath = it.FilePath,
                ExistingFileName = it.FileName
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CategoryItemDto model)
        {
            var it = _db.CategoryItems.Find(model.Id);
            if (it == null) return HttpNotFound();

            ValidateItem(model, it.FilePath);

            string newPath = null, newName = null;
            bool hasFile = model.DocFile != null && model.DocFile.ContentLength > 0;
            if (ModelState.IsValid && model.ItemType == "Document" && hasFile)
                TrySaveFile(model.DocFile, out newPath, out newName);

            if (!ModelState.IsValid)
            {
                model.CategoryId = it.CategoryId;
                model.ExistingFilePath = it.FilePath;
                model.ExistingFileName = it.FileName;
                ViewBag.Category = _db.Categories.Find(it.CategoryId);
                ViewBag.FormAction = "Edit";
                return View(model);
            }

            if (model.ItemType == "Document")
            {
                if (hasFile)
                {
                    DeletePhysicalFile(Server, it.FilePath);   // replace the old file
                    it.FilePath = newPath;
                    it.FileName = newName;
                }
                it.LinkUrl = null;
            }
            else   // switched to Link
            {
                DeletePhysicalFile(Server, it.FilePath);
                it.FilePath = null;
                it.FileName = null;
                it.LinkUrl = model.LinkUrl.Trim();
            }

            it.Title = model.Title.Trim();
            it.ItemType = model.ItemType;
            it.PostedOn = model.PostedOn;
            it.IsActive = model.IsActive;
            _db.SaveChanges();

            TempData["Success"] = "Item saved.";
            return RedirectToAction("Index", new { categoryId = it.CategoryId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Toggle(int id)
        {
            var it = _db.CategoryItems.Find(id);
            if (it == null) return HttpNotFound();

            it.IsActive = !it.IsActive;
            _db.SaveChanges();
            TempData["Success"] = it.IsActive ? "Item is now visible." : "Item is now hidden.";
            return RedirectToAction("Index", new { categoryId = it.CategoryId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var it = _db.CategoryItems.Find(id);
            if (it == null) return HttpNotFound();

            int catId = it.CategoryId;
            DeletePhysicalFile(Server, it.FilePath);
            _db.CategoryItems.Remove(it);
            _db.SaveChanges();

            TempData["Success"] = "Item deleted.";
            return RedirectToAction("Index", new { categoryId = catId });
        }

        // ---------------- helpers ----------------
        private void ValidateItem(CategoryItemDto m, string existingPath)
        {
            if (m.ItemType == "Link")
            {
                if (string.IsNullOrWhiteSpace(m.LinkUrl))
                    ModelState.AddModelError("LinkUrl", "Please enter the link URL.");
                else if (!IsSafeUrl(m.LinkUrl.Trim()))
                    ModelState.AddModelError("LinkUrl", "Link must start with http://, https:// or /");
            }
            else if (m.ItemType == "Document")
            {
                bool hasFile = m.DocFile != null && m.DocFile.ContentLength > 0;
                if (!hasFile && string.IsNullOrEmpty(existingPath))
                    ModelState.AddModelError("DocFile", "Please choose a document to upload.");
            }
            else
            {
                ModelState.AddModelError("ItemType", "Invalid type.");
            }
        }

        // blocks javascript:, data: and other dangerous schemes
        private static bool IsSafeUrl(string url)
        {
            if (url.StartsWith("/") && !url.StartsWith("//")) return true;
            Uri u;
            return Uri.TryCreate(url, UriKind.Absolute, out u)
                   && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
        }

        private bool TrySaveFile(HttpPostedFileBase file, out string virtualPath, out string originalName)
        {
            virtualPath = null;
            originalName = Path.GetFileName(file.FileName ?? "");
            string ext = Path.GetExtension(originalName).ToLowerInvariant();

            if (!AllowedExt.Contains(ext))
            {
                ModelState.AddModelError("DocFile", "Allowed: PDF, Word, Excel, PowerPoint, JPG, PNG, TXT.");
                return false;
            }
            if (file.ContentLength > MaxBytes)
            {
                ModelState.AddModelError("DocFile", "File must be 8 MB or smaller.");
                return false;
            }

            string folder = Server.MapPath(UploadFolder);
            Directory.CreateDirectory(folder);

            string stored = Guid.NewGuid().ToString("N") + ext;   // never trust the client name
            file.SaveAs(Path.Combine(folder, stored));

            virtualPath = UploadFolder + stored;
            return true;
        }

        internal static void DeletePhysicalFile(HttpServerUtilityBase server, string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath)) return;
            string physical = server.MapPath(virtualPath);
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