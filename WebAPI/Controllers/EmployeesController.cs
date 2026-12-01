using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EmployeesController(IEmployeeService employeeService) : ControllerBase
{
    private readonly IEmployeeService service = employeeService;

    
    [HttpGet]
    public async Task<PagedResponse<List<Employee>>> GetEmployeesAsync([FromQuery]EmployeeFilter filter)
    {
        return await service.GetEmployeesAsync(filter);
    }

    [HttpPost]
    public async Task<bool> AddEmployeeAsync(CreateEmployeeDto employee)
    {
        return await service.AddEmployeeAsync(employee);
    }
}
