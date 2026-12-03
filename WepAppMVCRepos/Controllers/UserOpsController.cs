using DataAccessLibrary.IService;
using DataAccessLibrary.Models;
using DataAccessLibrary.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.Identity.Client;
using System.Reflection.Metadata.Ecma335;
using WepAppMVCRepos.Models;

namespace WepAppMVCRepos.Controllers
{
    public class UserOpsController : Controller
    {
        public readonly DataAccessLibrary.IService.IUser _user;
        public UserOpsController(DataAccessLibrary.IService.IUser iuser)
        {
            _user = iuser;
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserModel user)
        {
            var newuser = new User()
            {
                UserID = user.UserID,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                Gender = user.Gender,
                Age = user.Age,
                Dob = user.Dob,
            };
            var res = await _user.AddUser(newuser);
            if (res)
            {
                return RedirectToAction("Login");
            }
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var res = await _user.GetUsers();
            var mydata = res.Select(x => new UserModel
            {
                UserID = x.UserID,
                Name =x.Name,
                Email =x.Email,
                Dob=x.Dob,
                Age=x.Age,
                Gender=x.Gender,
            }).ToList();
            return View(mydata);
        }
        public async Task<IActionResult> GetCount()
        {
            int count = await _user.CountUsers();
            ViewBag.UserCount = count;
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return View();
            }
            var userobj = await _user.GetUserById(id);
            if (userobj == null)
            {
                return NotFound($"User with ID:{id} not found in the database ");
            }
            return View(userobj);
        }
        public async Task<IActionResult> UserLogedIn(string email)
        {
            if (email == null)
            {
                return BadRequest();
            }
            var userobj = await _user.GetUserByEmail(email);
            if(userobj == null)
            {
                return NotFound(nameof(userobj));
            }
            return View(userobj);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var user = await _user.GetUserById(id);
                if (user == null)
                {
                    return NotFound("User Not Found");

                }
                var userdata = new UserModel
                {
                    UserID = user.UserID,
                    Name = user.Name,
                    Email = user.Email,
                    Dob = user.Dob,
                    Age = user.Age,
                    Gender = user.Gender,
                };
                return View(userdata);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserModel user)
        {
            await _user.UpdateUser(new User
            {
                UserID = user.UserID,
                Name = user.Name,
                Email = user.Email,
                Age = user.Age,
                Dob = user.Dob,
                Gender = user.Gender,
            });
            return RedirectToAction("Details");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await _user.GetUserById(id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} Not Found");
                }
                var myUser = new UserModel
                {
                    UserID = user.UserID,
                    Name = user.Name,
                    Email = user.Email,
                    Dob = user.Dob,
                    Age = user.Age,
                    Gender = user.Gender,
                };
                return View(myUser);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }



        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id)
        {
            await _user.Delete(id);
            return RedirectToAction("Details");
        }
        [HttpGet]
        public IActionResult Login()
        {
            var logindata = new LoginModel();
            // validate
            return View(logindata);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel data)
        {
            // validate

            var loginData  = new Login
            {
                Email = data.Email,
                Password = data.Password
            };
            var res = await _user.ValidateUser(loginData);

            if (res)
            {
                return RedirectToAction("UserLogedIn", new {email = data.Email});
                
            }
            else
            {

                return NotFound("Either User Email Or Password is Wrong");
            }
            
        }
    }
}
