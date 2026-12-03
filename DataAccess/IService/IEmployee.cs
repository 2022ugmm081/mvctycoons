using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace DataAccess.IService
{
    public interface IEmployee
    {
        public Task<IList<Employee>> GetAllEmp();
        public Task<bool> AddEmp(Employee emp);
        public Task<Employee> GetEmpByID(int EmpId);
        public Task<bool> UpdateEmp(Employee emp);
        //public Task<bool> DeleteEmp(int EmpId);

    }
}
