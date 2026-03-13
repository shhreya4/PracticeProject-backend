using PracticeProject.Data;
using PracticeProject.Models;
using PracticeProject.Models.Entities;

namespace PracticeProject.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _dbContext;

        public EmployeeService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Employee> GetAllEmployees()
        {
            return _dbContext.Employees.ToList();
        }

        public Employee? GetEmployeeById(int id)
        {
            return _dbContext.Employees.Find(id);
        }

        public Employee AddEmployee(AddEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };

            _dbContext.Employees.Add(employee);
            _dbContext.SaveChanges();
            return employee;
        }

        public Employee? UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            var employee = _dbContext.Employees.Find(id);
            if (employee == null) return null;

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Department = dto.Department;
            employee.Salary = dto.Salary;

            _dbContext.SaveChanges();
            return employee;
        }

        public bool DeleteEmployee(int id)
        {
            var employee = _dbContext.Employees.Find(id);
            if (employee == null) return false;

            _dbContext.Employees.Remove(employee);
            _dbContext.SaveChanges();
            return true;
        }
    }
}