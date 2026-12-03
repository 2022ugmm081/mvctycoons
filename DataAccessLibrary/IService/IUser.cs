using DataAccessLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLibrary.IService
{
    public interface IUser
    {
        Task<bool> AddUser(User user);

        Task<IList<User>> GetUsers();
        Task <int> CountUsers();
        Task <User> GetUserById(int id);
        Task UpdateUser(User user);
        Task Delete(int id);
        Task <User> GetUserByEmail(string email);
        Task <bool> ValidateUser(Login auth);

    }
}
