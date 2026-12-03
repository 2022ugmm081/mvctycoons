using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using DAL.Repository;

namespace DAL.Repository
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;
        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Department>> GetAll()
        {
            //return await _context.Departments.Include(d => d.EmployeeNavigation).ToListAsync();
            return await _context.Departments.ToListAsync();
        }
        public async Task<Department> GetById(int id)
        {
            var curdep = await _context.Departments.FindAsync(id);
            if (curdep == null)
            {
                throw new Exception($"Department with ID {id} not found");
            }
            return curdep;
        }
        public async Task<bool> Create(Department department)
        {
            _context.Departments.Add(department);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> Edit(Department department)
        {
            var existingDepartment = await _context.Departments.FindAsync(department.DId);
            if (existingDepartment == null)
            {
                throw new Exception($"Department with ID {department.DId} not found");
            }
            
            existingDepartment.DName = department.DName;
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> Del(int id)
        {
            var curdep = await _context.Departments.FindAsync(id);
            if (curdep == null)
            {
                throw new Exception($"Department with ID {id} not found");
            }
            _context.Departments.Remove(curdep);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
