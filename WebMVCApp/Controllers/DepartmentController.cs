using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAL.Repository;
using WebMVCApp.Models;

namespace WebMVCApp.Controllers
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
            var departmentDtos = departments.Select(d => new DepartmentDto
            {
                DId = d.DId,
                DName = d.DName
            }).ToList();
            return View(departmentDtos);
        }

        // GET: DepartmentController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var department = await _departmentService.GetById(id);
            var departmentDto = new DepartmentDto
            {
                DId = department.DId,
                DName = department.DName
            };
            return View(departmentDto);
        }

        // GET: DepartmentController/Create
        public ActionResult Create()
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
                var newDepartment = new Department
                {
                    DName = department.DName
                };
                await _departmentService.Create(newDepartment);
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
            var department = await _departmentService.GetById(id);
            var departmentDto = new DepartmentDto
            {
                DId = department.DId,
                DName = department.DName
            };
            return View(departmentDto);
        }

        // POST: DepartmentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, DepartmentDto department)
        {
            try
            {
                var existingDepartment = await _departmentService.GetById(id);
                existingDepartment.DName = department.DName;
                await _departmentService.Edit(existingDepartment);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DepartmentController/Delete/5
        public ActionResult Delete(int id)
        {
            Department department = _departmentService.GetById(id).Result;
            return View(department);
        }

        // POST: DepartmentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id , DepartmentDto departmentDto )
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
