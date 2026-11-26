using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetEmployeesAsync(EmployeeFilter filter);
}
