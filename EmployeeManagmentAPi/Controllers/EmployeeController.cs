using EmployeeManagmentAPi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagmentAPi.Controllers
{
   
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeManagementDbContext _context;

        public EmployeeController(EmployeeManagementDbContext context)
        {
            _context = context;
        }
        
        
        [Authorize]
              
        [HttpGet]
        [Route("api/Employee/GetEmployees")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees(
             [FromQuery] string? state,
             [FromQuery] string? departmentName,
             [FromQuery] string? searchname,
             [FromQuery] int pageNumber = 1,
             [FromQuery] int pageSize = 5)
        {
            var query = _context.Employees
                .Include(e => e.EmployeeDepartments)
                .Include(e => e.EmployeeAddresses)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchname))
            {
                query = query.Where(e =>
                    e.FirstName.Contains(searchname) ||
                    e.LastName.Contains(searchname));
            }
            
            
                if (!string.IsNullOrEmpty(departmentName) && !string.IsNullOrEmpty(state))
                {
                query = query.Where(e =>
                    e.EmployeeDepartments != null &&
                    e.EmployeeAddresses != null &&
                    e.EmployeeDepartments.Any(d => d.DepartmentName.ToLower() == departmentName.ToLower()) &&
                    e.EmployeeAddresses.Any(a => a.State.ToLower() == state.ToLower()));
            }


                else
                {
                    if (!string.IsNullOrEmpty(departmentName))
                    {
                        query = query.Where(e =>
                            e.EmployeeDepartments.Any(d =>
                                d.DepartmentName.ToLower() == departmentName.ToLower()));
                    }

                    if (!string.IsNullOrEmpty(state))
                    {
                        query = query.Where(e =>
                            e.EmployeeAddresses.Any(a =>
                                a.State.ToLower() == state.ToLower()));
                    }

                }
            
          

            
            // Apply pagination
            var pagedQuery = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            var employees = await pagedQuery.ToListAsync();

            var result = employees.Select(e => new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                Departments = e.EmployeeDepartments
                    .Select(d => d.DepartmentName)
                    .ToList(),
                Addresses = e.EmployeeAddresses
                    .Select(a => new AddressDto
                    {
                        City = a.City,
                        State = a.State,
                        ZipCode = a.ZipCode
                    }).ToList()
            });

            return Ok(result);
        }
       

        [Authorize]
        [HttpGet]
        [Route("api/Employee/GetEmployeeById/{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.EmployeeDepartments)
                .Include(e => e.EmployeeAddresses)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            var result = new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                Departments = employee.EmployeeDepartments
                    .Select(d => d.DepartmentName)
                    .ToList(),

                Addresses = employee.EmployeeAddresses
                    .Select(a => new AddressDto
                    {
                        City = a.City,
                        State = a.State,
                        ZipCode = a.ZipCode
                    }).ToList()
            };

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]

        [HttpPost]
        [Route("api/Employee/CreateEmployee")]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] EmployeeCreateDto dto)
        {
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                EmployeeDepartments = dto.Departments.Select(d => new EmployeeDepartment
                {
                    DepartmentName = d
                }).ToList(),
                EmployeeAddresses = dto.Addresses.Select(a => new EmployeeAddress
                {
                    City = a.City,
                    State = a.State,
                    ZipCode = a.ZipCode
                }).ToList()
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return Ok("Employee created successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("api/Employee/UpdateEmployee/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeCreateDto dto)
        {
            var employee = await _context.Employees
                .Include(e => e.EmployeeDepartments)
                .Include(e => e.EmployeeAddresses)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            // Update basic fields
            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;

            // Replace departments
            _context.EmployeeDepartments.RemoveRange(employee.EmployeeDepartments);
            employee.EmployeeDepartments = dto.Departments.Select(d => new EmployeeDepartment
            {
                DepartmentName = d
            }).ToList();

            // Replace addresses
            _context.EmployeeAddresses.RemoveRange(employee.EmployeeAddresses);
            employee.EmployeeAddresses = dto.Addresses.Select(a => new EmployeeAddress
            {
                City = a.City,
                State = a.State,
                ZipCode = a.ZipCode
            }).ToList();

            await _context.SaveChangesAsync();

            return Ok("Employee updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("api/Employee/DeleteEmployee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.EmployeeDepartments)
                .Include(e => e.EmployeeAddresses)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            _context.EmployeeDepartments.RemoveRange(employee.EmployeeDepartments);
            _context.EmployeeAddresses.RemoveRange(employee.EmployeeAddresses);
            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return Ok("Employee deleted successfully");
        }
    }
}
