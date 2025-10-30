using MVC.BLL.Validation;
using MVC.DAL.Entities;

namespace MVC.BLL.ModelVM;

public class EmployeeLoginVM
{
    [CustomEmailValidation]
    public string Email { get; set; }
    [CustomPasswordValidation]
    public string Password { get; set; }
    public EmployeeLoginVM() { }
}
