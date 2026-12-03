using Microsoft.AspNetCore.Mvc;

using DataAccessLibrary.IService;
using DataAccessLibrary.Models;

namespace WepAppMVCRepos.Controllers
{
    public class ValidateOpsController : Controller
    {
        public readonly IValidate _validate;
        public ValidateOpsController(IValidate validate)
        {
            _validate = validate;
        }
        [HttpGet]
        public IActionResult Validate()
        {
            return View();
        }
        [HttpPost]
        public async  Task<IActionResult> Validate(Validate data)
        {
            if (data == null)
            {

            }
            if(ModelState.IsValid)
            {
                await _validate.Validate(data);
                return View();
            }
            return View();
        }
    }
}
