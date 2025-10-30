using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC.BLL.ModelVM;

namespace MVCFinal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        public RoleManager<IdentityRole> RoleManager { get; }
        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            RoleManager = roleManager;
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RoleVM roleVM)
        {
            var getRoleByName = await RoleManager.FindByNameAsync(roleVM.RoleName);
            if (getRoleByName is not { })
            {
                var role = new IdentityRole() { Name = roleVM.RoleName };
                var result = await RoleManager.CreateAsync(role);
                return RedirectToAction("Index");
            }


            return View(roleVM);
        }
    }
}
