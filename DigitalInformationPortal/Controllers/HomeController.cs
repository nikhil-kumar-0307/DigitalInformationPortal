using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DigitalInformationPortal.Data;
using DigitalInformationPortal.Models;
using DigitalInformationPortal.Models.DTOs;

namespace DigitalInformationPortal.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var vm = new HomeViewModel
            {
                Slides = new List<SliderImage>(),
                Updates = new List<LatestUpdate>()
            };

            try
            {
                using (var db = new ApplicationDbContext())
                {
                    vm.Slides = db.SliderImages
                                  .AsNoTracking()
                                  .Where(s => s.IsActive)
                                  .OrderBy(s => s.DisplayOrder)
                                  .ThenBy(s => s.Id)
                                  .ToList();

                    vm.Updates = db.LatestUpdates
                                   .AsNoTracking()
                                   .Where(u => u.IsActive)
                                   .OrderByDescending(u => u.PostedOn)
                                   .ThenByDescending(u => u.Id)
                                   .Take(15)
                                   .ToList();
                }
            }
            catch (Exception)
            {
                // page still opens; the view shows a small notice
                ViewBag.LoadError = true;
            }

            return View(vm);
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