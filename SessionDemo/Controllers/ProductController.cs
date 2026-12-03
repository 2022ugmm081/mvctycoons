using Microsoft.AspNetCore.Mvc;

namespace SessionDemo.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult AddToCart()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddToCart( string product)
        {
            HttpContext.Session.SetString("CartProduct", product);
            return RedirectToAction("Cart", "Cart");
        }
    }
}
