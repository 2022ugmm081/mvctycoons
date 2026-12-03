using UserSessionClass.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace UserSessionClass.IServices
{
    public interface IEmployee
    {
        Task<bool> AddEmp(Employee emp);
        Task<Employee> GetEmpByEmail(string empEmail);
        Task  UpdateEmp(Employee emp);
        Task  DeleteEmp(string email);
        Task<Employee> AuthEmp(Login auth);
    }
    
}
