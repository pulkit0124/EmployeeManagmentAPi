using EmployeeManagmentAPi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagmentAPi.Controllers
{
    
    [ApiController]
    public class DropDownController : ControllerBase
    {
        private readonly EmployeeManagementDbContext _context;

        public DropDownController(EmployeeManagementDbContext context)
        {
            _context = context;
            
        }

        [HttpGet]
        [Route("api/DropDown/GetState")]    
        public async Task<ActionResult<IEnumerable<State>>> GetState()
        {
            try
            {
                var states = await _context.States.ToListAsync();
                return Ok(states);
            }
            catch (Exception ex)
            {
                // Log the exception (not shown here for brevity)
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("api/DropDown/GetDepartment")]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartment()
        {
            try {
                var departments = await _context.Departments.ToListAsync();
             return Ok(departments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }

        }

    }
}
