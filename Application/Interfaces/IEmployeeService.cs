using Domain.Filters;
using Domain.Entities;
using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

public interface IEmployeeService
{
    Task<PagedResponse<List<Employee>>> GetEmployeesAsync(EmployeeFilter? filter);
    Task<bool> AddEmployeeAsync(CreateEmployeeDto dto);
}
