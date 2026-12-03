using DAL.Models;
using DAL.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models;

namespace WebMVC.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        // GET: DepartmentController
        public async Task<ActionResult> Index()
        {
            var departments = await _departmentService.GetAll();
            return View(departments);
        }

        // GET: DepartmentController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var department = await _departmentService.GetById(id);
            return View(department);
        }
        

        // GET: DepartmentController/Create
        public async Task<ActionResult> Create()
        {
            return View();
        }

        // POST: DepartmentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(DepartmentDto department)
        {
            try
            {
                Department newdept = new Department
                {
                    DId = department.DId,
                    DName = department.DName
                };
                await _departmentService.Create(newdept);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DepartmentController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            return View();
        }

        // POST: DepartmentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, DepartmentDto department)
        {
            try
            {
                Department newdept = new Department
                {
                    DId = department.DId,
                    DName = department.DName
                };
                await _departmentService.Edit(newdept);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DepartmentController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var department = await _departmentService.GetById(id);
            return View(department);
        }

        // POST: DepartmentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id,DepartmentDto department)
        {
            try
            {
                await _departmentService.Del(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
