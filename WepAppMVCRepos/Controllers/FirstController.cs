using Microsoft.AspNetCore.Mvc;
using WepAppMVCRepos.Models;

namespace WepAppMVCRepos.Controllers

{
    //public class std
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public int Age { get; set; }
    //}
    public class FirstController : Controller
    {
        public IActionResult Index()
        {
            //List<std> stds = new List<std>()
            //{
            //    new std { Id = 0, Name = "A", Age = 23 },
            //    new std { Id = 1, Name = "B", Age = 24 },
            //    new std { Id = 2, Name = "C", Age = 25 },
            //};
            //return View(stds);
            //ViewBag.complexdata = stds;  // dynamic prop
            //ViewData["complexdata"] = stds;


            // Controller Action Method to View
            //ViewBag.vbdata = "hello from Viewbag";// within the corr action, view
            //ViewData["vddata"] = "hello from ViewData"; // same
            //TempData["tddata"] = "hello from TempData";

            //ViewData["Complexdata"] = stds;
            HttpContext.Session.SetString("Sampledata",System.DateTime.Now.ToString());
            return RedirectToAction("Index2", "Second");
            //return View();
        }
        public IActionResult Index1()
        {
            ViewBag.data = HttpContext.Session.GetString("SampleData");
            return View();
        }
        public IActionResult Index2()
        {
            ViewBag.data1 = HttpContext.Session.GetString("SampleData");
            return View();
        }

        
    }
}
