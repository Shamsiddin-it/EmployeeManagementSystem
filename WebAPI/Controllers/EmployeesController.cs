using Application.Interfaces;
using Domain.Entities;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController(IEmployeeService employeeService) : ControllerBase
{
    private readonly IEmployeeService service = employeeService;

    [HttpGet]
    public async Task<List<Employee>> GetEmployeesAsync([FromQuery]EmployeeFilter filter)
    {
        return await service.GetEmployeesAsync(filter);
    }
}
