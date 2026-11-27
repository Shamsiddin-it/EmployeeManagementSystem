using Domain.Filters;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Application.DTOs;
using Application.Responses;

namespace Application.Services;

public class EmployeeService(IEmployeeRepository employeeRepository) : IEmployeeService
{
    private readonly IEmployeeRepository repository = employeeRepository;

    public async Task<bool> AddEmployeeAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            HireDate = dto.HireDate,
            Salary = dto.Salary,
            DepartmentId = dto.DepartmentId,
            Email = dto.Email,
            Phone = dto.Phone
        };
        return await repository.AddEmployeeAsync(employee);
    }


    public async Task<PagedResponse<List<Employee>>> GetEmployeesAsync(EmployeeFilter? filter)
    {
        filter ??= new EmployeeFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (employees, totalRecords) = await repository.GetEmployeesAsync(filter);
        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<Employee>>()
        {
            Data = employees,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }

}
