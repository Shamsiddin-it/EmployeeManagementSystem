namespace Domain.Filters;

public class EmployeeFilter
{
    public string? FirstName {get; set;}
    
    public bool? IsActive {get; set;}

    public int? DepartmentId {get; set;}

    public int Page {get; set;}=1;
    public int PageSize {get; set;}=10;
}
