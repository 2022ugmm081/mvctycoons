using WebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using DAL.Models;
using DAL.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: api/<DepartmentController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> Get()
        {
            var departments = await _departmentService.GetAll();
            return Ok(departments);
        }

        // GET api/<DepartmentController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>> Get(int id)
        {
            try
            {
                var department = await _departmentService.GetById(id);
                return Ok(department);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST api/<DepartmentController>
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] DepartmentDto department)
        {
            try
            {
                Department curremp = new()
                {
                    
                    DName = department.DName
                };
                await _departmentService.Create(curremp);
                return Ok("Department added successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/<DepartmentController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] DepartmentDto department)
        {
            try
            {
                if (id != department.DId)
                {
                    return BadRequest("Department ID mismatch");
                }
                Department curremp = new()
                {
                    DId = department.DId,
                    DName = department.DName
                };
                await _departmentService.Edit(curremp);
                return Ok("Department updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<DepartmentController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _departmentService.Del(id);
                return Ok("Department deleted successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
