using UserSessionClass.IServices;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserSessionClass.IServices;
using UserSessionClass.Models;

namespace UserSessionClass.Services
{
    public class EmployeeService : IEmployee
    {
        public readonly CompanyDB _db;
        public EmployeeService(CompanyDB db)
        {
            _db = db;
        }
        public async Task<bool> AddEmp(Employee emp)
        {
            try
            {
                var newemp = new Employee()
                {
                    EmpFName = emp.EmpFName,
                    EmpLName = emp.EmpLName,
                    EmpEmail = emp.EmpEmail,
                    EmpPassword = emp.EmpPassword,
                    EmpDob = emp.EmpDob,
                    EmpAge = emp.EmpAge,
                    EmpGender = emp.EmpGender,
                    EmpMob = emp.EmpMob,
                    EmpRole = emp.EmpRole
                    
                };
                await _db.Employees.AddAsync(newemp);
                var result = await _db.SaveChangesAsync();
                return result > 0;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<Employee> GetEmpByEmail(string email)
        {
            return await _db.Employees.FirstOrDefaultAsync(e => e.EmpEmail == email);
        }
        public async Task UpdateEmp(Employee emp)
        {
            var existemp = await _db.Employees.FindAsync(emp.EmpId);
            existemp.EmpFName = emp.EmpFName;
            existemp.EmpLName = emp.EmpLName;
            existemp.EmpEmail = emp.EmpEmail;
            existemp.EmpGender = emp.EmpGender;
            existemp.EmpRole = emp.EmpRole;
            existemp.EmpAge = emp.EmpAge;
            existemp.EmpMob = emp.EmpMob;
            existemp.EmpDob = emp.EmpDob;
            await _db.SaveChangesAsync();
           
        }
        public async Task DeleteEmp(string email)
        {
            var existemp = await _db.Employees.FirstOrDefaultAsync(e => e.EmpEmail == email);
            _db.Employees.Remove(existemp);
            await _db.SaveChangesAsync();

        }
        public async Task<Employee> AuthEmp(Login auth)
        {
            if (auth == null)
            {
                throw new ArgumentNullException("Please Enter the login creadentials");
            }
            var user = await _db.Employees.FirstOrDefaultAsync(e => e.EmpEmail == auth.EmpEmail && e.EmpPassword == auth.EmpPassword);
            return user;
        }
    }
}