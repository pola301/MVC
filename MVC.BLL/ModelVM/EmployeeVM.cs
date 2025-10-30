using Microsoft.AspNetCore.Http;
using MVC.BLL.Validation;
using MVC.DAL.Entities;

namespace MVC.BLL.ModelVM;

public class EmployeeVM
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Age { get; set; }
    public double Salary { get; set; }
    public string Email { get; set; }
    public string? ImageUrl { get; set; }
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? DepartmentArea { get; set; }
    public IEnumerable<Department>? Departments { get; set; }
    public EmployeeVM() { }
}
