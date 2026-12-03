using Microsoft.AspNetCore.Mvc;

namespace SessionDemo.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Cart()
        {
            string product =
                HttpContext.Session.GetString("CartProduct");
            ViewBag.Product = product;
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return View();
        }
    }
}
