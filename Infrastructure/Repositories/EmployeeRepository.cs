using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EmployeeRepository(ApplicationDbContext applicationDbContext): IEmployeeRepository
{
    private readonly ApplicationDbContext context = applicationDbContext;

    public async Task<List<Employee>> GetEmployeesAsync(EmployeeFilter filter)
    {
        var employees = context.Employees.AsNoTracking().AsQueryable();
        if (filter.IsActive.HasValue)
        {
            employees = employees.Where(x=>x.IsActive==filter.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.FirstName))
        {
            employees = employees.Where(x=>x.FirstName.ToLower().Contains(filter.FirstName.ToLower()));
        }
        return await employees.ToListAsync();
    }

}
