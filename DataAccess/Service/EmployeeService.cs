using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.IService;
using DataAccess.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Service
{
    public class EmployeeService : IEmployee
    {
        public readonly AppDb _db;
        public EmployeeService(AppDb db)
        {
            _db = db;
        }
        public async Task<IList<Employee>> GetAllEmp()
        {
            var employees = new List<Employee>();
            try
            {
                string sp = "Exec sp_GetEmps";
                employees = await _db.Employees.ToListAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return employees;
        }
        public async Task<bool> AddEmp(Employee employee)
        {
            string sp = "Exec sp_InsertEmployee @EmpFirstName,@EmpLastName,@EmpEmail,@Password,@EmpDob,@EmpAge,@EmpGender,@EmpAddress";
            List<SqlParameter> spParameters = new List<SqlParameter>()
            {
                new SqlParameter(@"EmpFirstName",employee.EmpFirstName),
                new SqlParameter(@"EmpLastName",employee.EmpLastName),
                new SqlParameter(@"EmpEmail",employee.EmpEmail),
                new SqlParameter(@"Password",employee.Password),
                new SqlParameter(@"EmpDob",employee.EmpDob),
                new SqlParameter(@"EmpAge",employee.EmpAge),
                new SqlParameter(@"EmpGender",employee.EmpGender),
                new SqlParameter(@"EmpAddress",employee.EmpAddress)
            };
            var result = await _db.Database.ExecuteSqlRawAsync(sp,spParameters.ToArray());
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Employee> GetEmpByID(int id)
        {
            string sp = "Exec sp_GetEmpById @EmpId";
            var result = _db.Employees.FromSqlRaw(sp, new SqlParameter("@EmpId", id)).AsEnumerable().FirstOrDefault();
            return result;
        }
        public async Task<bool> UpdateEmp(Employee employee)
        {
            string sp = "Exec sp_UpdateEmp @EmpId, @EmpFirstName,@EmpLastName,@EmpEmail,@Password,@EmpDob,@EmpAge,@EmpGender,@EmpAddress";
            List<SqlParameter> spParameters = new List<SqlParameter>()
            {
                new SqlParameter(@"EmpId",employee.EmpId),
                new SqlParameter(@"EmpFirstName",employee.EmpFirstName),
                new SqlParameter(@"EmpLastName",employee.EmpLastName),
                new SqlParameter(@"EmpEmail",employee.EmpEmail),
                new SqlParameter(@"Password",employee.Password),
                new SqlParameter(@"EmpDob",employee.EmpDob),
                new SqlParameter(@"EmpAge",employee.EmpAge),
                new SqlParameter(@"EmpGender",employee.EmpGender),
                new SqlParameter(@"EmpAddress",employee.EmpAddress)
            };
            var result = await _db.Database.ExecuteSqlRawAsync(sp, spParameters.ToArray());
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        
    }
}
