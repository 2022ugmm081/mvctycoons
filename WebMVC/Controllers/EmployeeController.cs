using DAL.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models;
using DAL.Models;

namespace WebMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        // GET: EmployeeController
        public async Task<ActionResult> Index()
        {
            var employees = await _employeeService.GetAll();
            return View(employees);
        }

        // GET: EmployeeController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var employee = await   _employeeService.GetById(id);
            return View(employee);
        }

        // GET: EmployeeController/Create
        [HttpGet]
        public async Task<ActionResult> Create()
        {
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(EmployeeDto employee)
        {
            try
            {
                Employee emp = new Employee
                {
                    EId = employee.EId,
                    FName = employee.FName,
                    LName = employee.LName,
                    Email = employee.Email,
                    Role = employee.Role,
                    DId = employee.DId,
                    Salary = employee.Salary,
                    HireDate = employee.HireDate
                };
                await _employeeService.Create(emp);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var employee = await _employeeService.GetById(id);
            return View(employee);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, EmployeeDto employee)
        {
            try
            {
                Employee emp = new Employee
                {
                    EId = employee.EId,
                    FName = employee.FName,
                    LName = employee.LName,
                    Email = employee.Email,
                    Role = employee.Role,
                    DId = employee.DId,
                    Salary = employee.Salary,
                    HireDate = employee.HireDate
                };
                await _employeeService.Edit(emp);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirm(int id)
        {
            try
            {
                await _employeeService.Del(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
