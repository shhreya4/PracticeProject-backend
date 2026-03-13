using PracticeProject.Models;
using PracticeProject.Models.Entities;

namespace PracticeProject.Services
{
    public interface IEmployeeService
    {
        List<Employee> GetAllEmployees();
        Employee? GetEmployeeById(int id);
        Employee AddEmployee(AddEmployeeDto dto);
        Employee? UpdateEmployee(int id, UpdateEmployeeDto dto);
        bool DeleteEmployee(int id);
    }
}