using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<(List<Employee> Employees, int TotalRecords)> GetEmployeesAsync(EmployeeFilter filter);
    Task<bool> AddEmployeeAsync(Employee employee);
}
