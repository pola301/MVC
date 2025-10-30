using Microsoft.AspNetCore.Identity;

namespace MVC.DAL.Entities
{
    public class Employee : IdentityUser
    {
        public string? Name { get; set; }
        public string? Age { get; set; }
        public double Salary { get; set; }
        public string? Image { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
