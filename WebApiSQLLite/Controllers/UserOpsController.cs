using DataAccessLibrary.IService;
using DataAccessLibrary.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.VisualBasic;
using System.Reflection.Metadata;

namespace WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UsersOpsController : ControllerBase
    {
        private readonly IUser _iuser;

        public UsersOpsController(IUser iuser)
        {
            _iuser = iuser;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var res = await _iuser.GetUsers();
            return Ok(res);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUsersById(int id)
        {
            var res = await _iuser.GetUserById(id);

            if (res == null)
            {
                return NotFound(new { msg = "Resource not found" });
            }

            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> Create(User data)
        {
            if (data == null)
            {
                return BadRequest(new { msg = "Invalid data" });
            }

            var res = await _iuser.AddUser(data);

            if (res)
            {
                return CreatedAtAction(
                    nameof(GetUsersById),
                    new { id = data.UserID},
                    data
                );
            }

            return BadRequest(new { msg = "Unable to create user" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, User data)
        {
            if (data == null)
            {
                return BadRequest(new { msg = "Please provide user data" });
            }

            if (id != data.UserID)
            {
                return BadRequest(new { msg = "ID does not match" });
            }

            var existingUser = await _iuser.GetUserById(id);

            if (existingUser == null)
            {
                return NotFound(new { msg = "Resource not found" });
            }

            await _iuser.UpdateUser(data);



            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _iuser.GetUserById(id);

            if (res == null)
            {
                return NotFound(new { msg = "Resource not found" });
            }

            await _iuser.Delete(res.UserID);

            return Ok(new { msg = "Deleted Successfully" });
        }
    }

}