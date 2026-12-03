using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAL.Repository;
using WebMVCApp.Models;
using DAL.Models;

namespace WebMVCApp.Controllers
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
            var employeeDtos = employees.Select(e => new EmployeeDto
            {
                EId = e.EId,
                FName = e.FName,
                LName = e.LName,
                Email = e.Email,
                Role = e.Role,
                DId = e.DId,
                Salary = e.Salary,
                HireDate = e.HireDate
            }).ToList();
            return View(employeeDtos);
        }

        // GET: EmployeeController/Details/5
        public async Task<ActionResult> Details(string email)
        {
            var employee = await _employeeService.GetByEmail(email);
            var employeeDto = new EmployeeDto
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
            return View(employeeDto);
        }

        // GET: EmployeeController/Create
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
                Employee newemp = new Employee
                {
                    EId = employee.EId,
                    FName = employee.FName,
                    LName = employee.LName,
                    Email = employee.Email,
                    Password = employee.Password,
                    Role = employee.Role,
                    DId = employee.DId,
                    Salary = employee.Salary,
                    HireDate = employee.HireDate
                };
                await _employeeService.Create(newemp);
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
            var EmployeeDto = new EmployeeDto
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
            return View(EmployeeDto);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, EmployeeDto employee)
        {
            try
            {
                Employee updatedEmployee = new Employee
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
                await _employeeService.Edit(updatedEmployee);
                return RedirectToAction(nameof(Details), new { email = employee.Email });
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var employee = await _employeeService.GetById(id);
            var EmployeeDto = new EmployeeDto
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
            return View(EmployeeDto);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, EmployeeDto employee)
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
