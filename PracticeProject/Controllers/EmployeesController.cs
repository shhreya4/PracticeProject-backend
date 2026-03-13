using Microsoft.AspNetCore.Mvc;
using PracticeProject.Services;
using PracticeProject.Models;
using PracticeProject.Models.Entities;
using PracticeProject.Data;

namespace PracticeProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(ApplicationDbContext dbContext, ILogger<EmployeesController> logger, IEmployeeService service)
        {
            _dbContext = dbContext;
            _logger = logger;
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            _logger.LogInformation("GetAllEmployees() called");

            try
            {
                var allEmployees = _dbContext.Employees.ToList();

                _logger.LogInformation("successfully fetched {count} employees", allEmployees.Count);

                return Ok(allEmployees);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "error while fetching employees");
                return StatusCode(500, "server error");
            }
            
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            _logger.LogInformation("GetEmployeeById() called");

            try
            {
                var employee = _dbContext.Employees.Find(id);

                if(employee == null)
                {
                    _logger.LogInformation("Employee with Id {id} not found", id);
                    return NotFound();
                }
                return Ok(employee);
            }
            catch (Exception ex)
            {
                _logger.LogInformation("error retrieving employee with Id{id}", id);
                throw ex;
                //return null;

            }
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto dto)
        {
            _logger.LogInformation("AddEmployee() called");

            try
            {
                var employees = new Employee
                {
                    
                    Name = dto.Name,
                    Email = dto.Email,
                    Department = dto.Department,
                    Salary = dto.Salary,
                };

                _dbContext.Employees.Add(employees);
                _dbContext.SaveChanges();

                _logger.LogInformation("New employee added successfully with ID: {id}", employees.Id);

                return Ok(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while handling new employee");
                return StatusCode(500, "Something went wrong while adding new employee.");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] UpdateEmployeeDto dto)
        {
            _logger.LogInformation("UpdateEmployee() called");

            try
            {
                var updatedEmployee = _service.UpdateEmployee(id, dto);

                if (updatedEmployee == null)
                {
                    _logger.LogWarning("Employee with Id {id} not found", id);
                    return NotFound();
                }

                _logger.LogInformation("Employee with Id {id} successfully updated", id);

                return Ok(updatedEmployee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating employee with Id {id}", id);
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            _logger.LogInformation("DeleteEmployee() called");

            try
            {
                var employee = _dbContext.Employees.Find(id);

                if (employee == null)
                {
                    _logger.LogInformation("Employee with Id {id} not found", id);
                    return NotFound();
                }

                _dbContext.Employees.Remove(employee);
                _dbContext.SaveChanges();

                return Ok("Employee deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee with Id {id}", id);
                return StatusCode(500, "Server Error");
            }
        }

    }
    
}