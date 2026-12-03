using Microsoft.AspNetCore.Mvc;

namespace WebAppMVCRepos.Controllers
{
    public class SecondController : Controller
    {
        //public IActionResult Index()
        //{
        //    ViewBag.data = HttpContext.Session.GetString("Sampledata");
        //    return View();
        //}
        public IActionResult Index1()
        {
            //var data = TempData["tddata"];
            //TempData.Keep("tddata");
            //ViewBag.mydata = data;


            //ViewBag.mydata = TempData.Peek("tddata");
            //return View();
            string? sampledata = HttpContext.Session.GetString("Sampledata");
            ViewBag.Sampledata = sampledata;
            return View();
        }

        public IActionResult Index2()
        {
            string? sampledata = HttpContext.Session.GetString("Sampledata");
            ViewBag.Sampledata = sampledata;
            return View();
        }


    }
}