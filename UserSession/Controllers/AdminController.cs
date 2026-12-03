using Microsoft.AspNetCore.Mvc;

namespace UserSession.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
