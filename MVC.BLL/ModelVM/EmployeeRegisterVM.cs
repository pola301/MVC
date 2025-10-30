using MVC.BLL.Validation;
using MVC.DAL.Entities;

namespace MVC.BLL.ModelVM;

public class EmployeeRegisterVM
{
    public string Name { get; set; }
    public string Age { get; set; }
    public double Salary { get; set; }
    [CustomEmailValidation]
    public string Email { get; set; }
    [CustomPasswordValidation]
    public string Password { get; set; }
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? DepartmentArea { get; set; }
    public IEnumerable<Department>? Departments { get; set; }
    public EmployeeRegisterVM() { }
}
