using DataAccessLibrary.IService;
using DataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLibrary.Service
{
    public class UserService : IUser
    {
        public readonly AppDb _db;
        public UserService(AppDb db)
        {
            _db = db;
        }
        public async Task<bool> AddUser(User user)
        {
            try
            {
                if (user == null)
                {
                    throw new ArgumentNullException(nameof(user));
                }
                if (string.IsNullOrWhiteSpace(user.Name)){
                    throw new ArgumentException("Name is Required");
                }
                if (string.IsNullOrWhiteSpace(user.Email))
                {
                    throw new ArgumentException("Email is Required");
                }
                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    throw new ArgumentException("Password is Required");
                }
                string name = user.Name.Trim();
                string email = user.Email.Trim();
                bool emailexist = await _db.user.AnyAsync(e => e.Email.ToLower() == email);

                if (emailexist)
                {
                    throw new Exception("Email already Exists");
                }
                var mydata = new User()
                {
                    Name = name.ToUpper(),
                    Email = email,
                    Password = user.Password,
                    Age = user.Age,
                    Gender = user.Gender,
                    Dob = user.Dob,
                };
                await _db.user.AddAsync(mydata);

                int res = await _db.SaveChangesAsync();
                return res > 0;

            }
            catch (DbUpdateException ex)
            {
                throw new Exception("An Exception occured becasue of Database errror.",ex);
            }
            catch(Exception ex)
            {
                throw new Exception("An Execption occured while creating user.", ex);
            }
        }
        public async Task<IList<User>> GetUsers()
        {
            var result = await _db.user.ToListAsync();
            return result;
        }
        public async Task<int> CountUsers()
        {
            return await _db.user.CountAsync();
        }
        public async Task<User> GetUserById(int id)
        {
            //var us
            return await _db.user.FirstOrDefaultAsync(x=>x.UserID == id);
        }
        public async Task<User> GetUserByEmail(string email)
        {
            return await _db.user.FirstOrDefaultAsync(x=>x.Email == email);
        }
        public async Task UpdateUser(User user)
        {
            var existuser = await _db.user.FindAsync(user.UserID);
            if (existuser == null)
            {
                throw new Exception($"User with ID {user.UserID} not found");
            }
            existuser.Name = user.Name;
            existuser.Age = user.Age;
            existuser.Email = user.Email;
            existuser.Gender = user.Gender;
            existuser.Dob = user.Dob;
            await _db.SaveChangesAsync();

        }
        public async Task Delete(int id)
        {
            var existuser  = await _db.user.FindAsync(id);
            if(existuser == null)
            {
                throw new Exception($"User with ID :{id} Not found");

            }
            if (existuser != null)
            {
                _db.user.Remove(existuser);
                await _db.SaveChangesAsync();
            }
        }
        public async Task<bool> ValidateUser(Login auth)
        {
            var user = await _db.user.AnyAsync(u=>u.Email == auth.Email && u.Password == auth.Password);
            return user;
        }

        
    }
}
