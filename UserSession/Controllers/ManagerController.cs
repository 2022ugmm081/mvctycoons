using Microsoft.AspNetCore.Mvc;

namespace UserSession.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
