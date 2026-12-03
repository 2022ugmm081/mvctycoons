using Microsoft.AspNetCore.Mvc;

namespace SessionDemo.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string username)
        {
            HttpContext.Session.SetString("Username", username);
            return RedirectToAction("Dashboard", "Home");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
