using System.Linq;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Models.DTOs;

namespace DigitalInformationPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        // GET: /Account/Login
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["EmpCode"] != null)
                return RedirectToRole(Session["Role"] as string);

            return View(new LoginDto());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string empCode = model.EmpCode.Trim();

            var user = _db.Employees
                          .FirstOrDefault(e => e.EmpCode == empCode && e.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Employee ID or password.");
                return View(model);
            }

            Session["EmpCode"] = user.EmpCode;
            Session["Name"] = user.Name;
            Session["Role"] = user.Role;

            return RedirectToRole(user.Role);
        }

        
        // GET: /Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");   
        }

        private ActionResult RedirectToRole(string role)
        {
            if (role == "Admin")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}