using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EmployeeRepository(ApplicationDbContext applicationDbContext): IEmployeeRepository
{
    private readonly ApplicationDbContext context = applicationDbContext;

    public async Task<(List<Employee> Employees, int TotalRecords)> GetEmployeesAsync(EmployeeFilter filter)
    {
        IQueryable<Employee> employees = context.Employees.AsNoTracking();
        if (filter.IsActive.HasValue)
        {
            employees = employees.Where(x => x.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.FirstName))
        {
            var firstName = filter.FirstName.Trim().ToLower();
            employees = employees.Where(x => x.FirstName.ToLower().Contains(firstName));
        }

        if (filter.DepartmentId.HasValue)
        {
            employees = employees.Where(x => x.DepartmentId == filter.DepartmentId.Value);
        }

        var totalRecords = await employees.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Employee>(), totalRecords);
        }

        var pageEmployees = await employees
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageEmployees, totalRecords);
    }

    public async Task<bool> AddEmployeeAsync(Employee employee)
    {
        await context.Employees.AddAsync(employee);
        var res = await context.SaveChangesAsync();
        return res>0;
    }

}
