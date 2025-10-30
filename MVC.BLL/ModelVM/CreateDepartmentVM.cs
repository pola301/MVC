using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC.BLL.ModelVM
{
    public class CreateDepartmentVM
    {
        [Required(ErrorMessage = "Department Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Area is required")]
        public string Area { get; set; }
    }
}
