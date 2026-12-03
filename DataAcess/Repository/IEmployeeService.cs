using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAcess.Models;

namespace DataAcess.Repository
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAll();
        Task<Employee> GetById(int id);
        Task<Employee> GetByEmail(string email);
        Task<bool> Create(Employee employee);
        Task<bool> Edit(Employee employee);
        Task<bool> Del(int id);
        
    }
    
}
