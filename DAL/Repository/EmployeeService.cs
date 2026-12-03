using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using DAL.Data;
using DAL.Repository;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Employee>> GetAll()
        {
            
            return await _context.Employees.ToListAsync();
        }
        public async Task<Employee> GetById(int id)
        {
            var curemp = await _context.Employees.FindAsync(id);
            if(curemp == null)
            {
                throw new Exception($"Employee with ID {id} not found");
            }
            return curemp;
        }
        public async Task<Employee> GetByEmail(string email)
        {
            var curemp = await _context.Employees.FirstOrDefaultAsync(e => e.Email == email);
            if (curemp == null)
            {
                throw new Exception($"Employee with Email {email} not found");
            }
            return curemp;
        }
        public async Task<bool> Create(Employee employee)
        {  
            _context.Employees.Add(employee);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> Edit(Employee employee)
        {
            var existingEmployee = await _context.Employees.FindAsync(employee.EId);
            if (existingEmployee == null)
            {
                throw new Exception($"Employee with ID {employee.EId} not found");
            }
            existingEmployee.FName = employee.FName;
            existingEmployee.LName = employee.LName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Role = employee.Role;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.HireDate = employee.HireDate;
            existingEmployee.DId = employee.DId;
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> Del(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                throw new Exception($"Employee with ID {id} not found");
            }
            _context.Employees.Remove(employee);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<Employee> Authenticate(string email, string password)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == email && e.Password == password);
            if(employee == null)
            {
                throw new Exception("Invalid email or password");
            }
            return employee;
        }
    }
}
