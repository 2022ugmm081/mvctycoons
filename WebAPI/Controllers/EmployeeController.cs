using Microsoft.AspNetCore.Mvc;
using DAL.Models;
using DAL.Repository;
using WebAPI.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        // GET: api/<EmployeeController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> Get()
        {
            var employees = await _employeeService.GetAll();
            return Ok(employees);
        }


        // GET api/<EmployeeController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> Get(int id)
        {
            try
            {
                var employee = await _employeeService.GetById(id);
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST api/<EmployeeController>
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] EmployeeDto employee)
        {
            try
            {
                Employee curremp = new()
                {
                    EId = employee.EId,
                    FName = employee.FName,
                    LName = employee.LName,
                    Email = employee.Email,
                    Role = employee.Role,
                    DId = employee.DId,
                    Salary = employee.Salary,
                    HireDate = employee.HireDate
                };
                var result = await _employeeService.Create(curremp);
                if (result)
                {
                    return CreatedAtAction(nameof(Get), new { id = employee.EId }, employee);
                }
                else
                {
                    return BadRequest("Failed to create employee.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/<EmployeeController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] EmployeeDto employee)
        {
            Employee curremp = new()
            {
                EId = employee.EId,
                FName = employee.FName,
                LName = employee.LName,
                Email = employee.Email,
                Role = employee.Role,
                DId = employee.DId,
                Salary = employee.Salary,
                HireDate = employee.HireDate
            };

            if (id != curremp.EId)
            {
                return BadRequest("Employee ID mismatch.");
            }
            try
            {
                var result = await _employeeService.Edit(curremp);
                if (result)
                {
                    return NoContent();
                }
                else
                {
                    return NotFound($"Employee with ID {id} not found.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<EmployeeController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _employeeService.Del(id);
                if (result)
                {
                    return NoContent();
                }
                else
                {
                    return NotFound($"Employee with ID {id} not found.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
