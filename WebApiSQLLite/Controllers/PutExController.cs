using DataAccessLibrary.IService;
using DataAccessLibrary.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PutExController : ControllerBase
    {
        private readonly IUser _iuser;

        public PutExController(IUser iuser)
        {
            _iuser = iuser;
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
    }
}