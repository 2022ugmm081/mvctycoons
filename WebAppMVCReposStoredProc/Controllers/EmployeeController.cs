using Microsoft.AspNetCore.Mvc;
using DataAccess.Models;
using DataAccess.Service;
using DataAccess.IService;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace WebAppMVCReposStoredProc.Controllers
{
    public class EmployeeController : Controller
    {
        public readonly IEmployee _employee;
        public EmployeeController(IEmployee employee)
        {
            _employee = employee;
        }
        public async Task<IActionResult> Index()
        {
            var emps = await _employee.GetAllEmp();
            return View(emps);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            var result = await _employee.AddEmp(employee);
            if (result)
            {
                return RedirectToAction("Login");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                // First time page is opened
                if (id == null)
                {
                    return View();
                }

                var emp = await _employee.GetEmpByID(id.Value);

                if (emp == null)
                {
                    ViewBag.Message = "Employee not found.";
                    return View();
                }

                return View(emp);
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Something went wrong.";
                return View();
            }
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var emp = await _employee.GetEmpByID(id);
                if (emp == null)
                {
                    return NotFound($"Employee with EmpId {id} is not found");
                }
                else
                {
                    return View(emp);
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
            
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Employee emp)
        {
            var emps = await _employee.UpdateEmp(emp);
            if (emps)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View(emp);
            }
            
        }
    }
}
