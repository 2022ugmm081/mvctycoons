using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.Marshalling;
using UserSession.Models;
using UserSessionClass.IServices;
using UserSessionClass.Models;
using UserSessionClass.Services;

namespace UserSession.Controllers
{
    
    public class EmployeeController : Controller
    {
        public readonly IEmployee _myemp;
        public EmployeeController(IEmployee employee)
        {
            _myemp = employee;
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmpMVC emp)
        {
            if (!ModelState.IsValid)
            {
                return View(emp);
            }

            var newemp = new Employee()
            {
                EmpId = emp.EmpId,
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

            var res = await _myemp.AddEmp(newemp);
            if (res)
            {
                return RedirectToAction("Login");
            }

            return View(emp);
        }
        [ResponseCache(NoStore =true,Location =ResponseCacheLocation.None)]
        
        [HttpGet]
        
        public async Task<IActionResult> Details(string email)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("EmpEmail")))
            {
                return RedirectToAction("Login");
            }
            if (email == null)
            {
                return BadRequest();
            }
            var empdetail = await _myemp.GetEmpByEmail(email);
            if(empdetail == null)
            {
                return BadRequest();
            }
            return View(empdetail);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(string email)
        {
            var existingemp = await _myemp.GetEmpByEmail(email);
            var newemp = new EmpMVC
            {
                EmpId = existingemp.EmpId,
                EmpFName = existingemp.EmpFName,
                EmpLName = existingemp.EmpLName,
                EmpAge = existingemp.EmpAge,
                EmpDob = existingemp.EmpDob,
                EmpEmail = email,
                EmpGender = existingemp.EmpGender,
                EmpMob = existingemp.EmpMob,
                EmpRole = existingemp.EmpRole
            };

            return View(newemp);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(EmpMVC emp)
        {
            await _myemp.UpdateEmp(new Employee
            {
                EmpId = emp.EmpId,
                EmpAge = emp.EmpAge,
                EmpDob = emp.EmpDob,
                EmpEmail = emp.EmpEmail,
                EmpFName = emp.EmpFName,
                EmpGender = emp.EmpGender,
                EmpLName = emp.EmpLName,
                EmpMob = emp.EmpMob,
                EmpRole = emp.EmpRole
            });
            return View(emp);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(string email)
        {
            var curremp = await  _myemp.GetEmpByEmail(email);
            var currempdata = new EmpMVC
            {
                EmpId = curremp.EmpId,
                EmpAge = curremp.EmpAge,
                EmpDob = curremp.EmpDob,
                EmpEmail = curremp.EmpEmail,
                EmpFName = curremp.EmpFName,
                EmpGender = curremp.EmpGender,
                EmpLName = curremp.EmpLName,
                EmpMob = curremp.EmpMob,
                EmpRole = curremp.EmpRole
            };
            return View(currempdata);
        }
        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(string email)
        {
            await _myemp.DeleteEmp(email);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            var logindata = new LoginUI();
            return View(logindata);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginUI cred)
        {
            var logincred = new Login()
            {
                EmpEmail = cred.EmpEmail,
                EmpPassword = cred.EmpPassword,
            };
            var res = await _myemp.AuthEmp(logincred);
            if (res!=null)
            {
                HttpContext.Session.SetString("Role", res.EmpRole);
                HttpContext.Session.SetString("EmpEmail", cred.EmpEmail);
                HttpContext.Session.SetString("Password", cred.EmpPassword);
                if (res.EmpRole == "Admin")
                {
                    return RedirectToAction("Details","Admin", new { email = res.EmpEmail });

                }
                else if (res.EmpRole =="Manager")
                {
                    return RedirectToAction("Details","Manager", new { email = res.EmpEmail });
                }
                else
                {
                    return RedirectToAction("Details","Employee", new { email = cred.EmpEmail });
                }
                
            }
            else
            {
                return View();
            }

        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return View();
        }
        
    }
}
