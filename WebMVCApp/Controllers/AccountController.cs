using Microsoft.AspNetCore.Mvc;
using WebMVCApp.Models;
using DAL.Repository;

namespace WebMVCApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IEmployeeService _employeeService;
        public AccountController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        
        [HttpGet]
        public async Task<ActionResult> Login()
        {
            LoginDto loginDto = new LoginDto()
            {
                Email = "",
                Password = ""
            };
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Login(LoginDto loginDto)
        {
            try
            {
                var employee = await _employeeService.Authenticate(loginDto.Email, loginDto.Password);
                if (employee != null)
                {
                    // Store employee information in session or authentication cookie
                    HttpContext.Session.SetString("EmployeeEmail", employee.Email);
                    HttpContext.Session.SetString("EmployeeRole", employee.Role);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return RedirectToAction("Details", "Employee", new { email = loginDto.Email });
                }
            }
            catch
            {
                return View();
            }

        }
    }
}
