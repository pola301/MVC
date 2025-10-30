using Microsoft.AspNetCore.Http;
using MVC.BLL.Validation;
using MVC.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace MVC.BLL.ModelVM
{
    public class EditVM
    {
        public string Id { get; set; }
        [CustomNameUnique]
        [Required(ErrorMessage = "Name is required")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Name Exceeded the limit")]
        public string Name { get; set; }
        public string Age { get; set; }
        public double Salary { get; set; }
        public IFormFile? Image { get; set; }
        [Required(ErrorMessage = "Please select a department")]
        public int? DepartmentId { get; set; }
        public IEnumerable<Department>? Departments { get; set; }
        [CustomEmailValidation]
        public string Email { get; set; }
        public string? Password { get; set; }
        public EditVM() { }
    }
}
