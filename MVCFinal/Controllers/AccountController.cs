using AutoMapper;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC.BLL.Helper;
using MVC.BLL.ModelVM;
using MVC.BLL.Services.Abstract;
using MVC.BLL.Services.Implementation;
using MVC.DAL.Database;
using MVC.DAL.Entities;
using System.Data;

public class AccountController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly UserManager<Employee> _userManager;
    private readonly IDepartmentService _departmentService;
    private readonly IMapper _mapper;

    public AccountController(IMapper mapper,IEmployeeService employeeService, UserManager<Employee> userManager,IDepartmentService departmentService)
    {
        _employeeService = employeeService;
        _userManager = userManager;
        _departmentService = departmentService;
        _mapper = mapper;
    }
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
            return RedirectToAction("GetAll", "Account");

        var departments = await _departmentService.GetAllAsync();

        var model = new EmployeeRegisterVM
        {
            Departments = departments.ToList()
        };

        ViewBag.Departments = new SelectList(departments, "Id", "Name");

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Register(EmployeeRegisterVM model)
    {
        if (!ModelState.IsValid)
        {
            model.Departments = await _departmentService.GetAllAsync();
            return View(model);
        }

        var employee = new Employee
        {
            UserName = model.Email,
            Email = model.Email,
            Name = model.Name,
            Age = model.Age,
            Salary = model.Salary,
            DepartmentId = model.DepartmentId
        };

        var result = await _employeeService.AddAsync(employee, model.Password);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (!isAdmin)
            {
                var resultrole = await _userManager.AddToRoleAsync(user, "User");
            }

            return RedirectToAction("Login", "Account");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        model.Departments = await _departmentService.GetAllAsync();
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
            return RedirectToAction("GetAll", "Account");

        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Login(EmployeeLoginVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _employeeService.AuthenticateAsync(model.Email, model.Password);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            BackgroundJob.Enqueue<IEmailService>(emailService => emailService.SendEmailConfirmationAsync(user));

            return RedirectToAction("GetAll", "Account");

        }

        ModelState.AddModelError("", "Invalid login attempt");
        return View(model);
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _employeeService.GetAllAsync();
        //var model = _mapper.Map<List<EmployeeVM>>(employees);
        return View(employees);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
            return NotFound();

        var departments = await _departmentService.GetAllAsync();

        var model = _mapper.Map<EditVM>(employee);

        ViewBag.Departments = new SelectList(departments, "Id", "Name", model.DepartmentId);

        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(EditVM model)
    {

        // Reload departments in case of validation errors
        var departments = await _departmentService.GetAllAsync();
        ViewBag.Departments = new SelectList(departments, "Id", "Name", model.DepartmentId);

        //if (!ModelState.IsValid)
        //{
        //    return View(model);
        //}

        var employee = await _employeeService.GetByIdAsync(model.Id);
        if (employee == null)
            return NotFound();

        employee.Name = model.Name;
        employee.Age = model.Age;
        employee.Salary = model.Salary;
        employee.Email = model.Email;
        employee.DepartmentId = model.DepartmentId;

        if (model.Image != null)
            employee.Image = Upload.UploadFile("Files", model.Image);

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(employee);
            var resetResult = await _userManager.ResetPasswordAsync(employee, token, model.Password);

            if (!resetResult.Succeeded)
            {
                foreach (var error in resetResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }
        }

        await _employeeService.UpdateAsync(employee);
        return RedirectToAction("GetAll");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
            return NotFound();
        var model = _mapper.Map<EmployeeVM>(employee);
        return View(model);
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _employeeService.DeleteAsync(id);
        return RedirectToAction("GetAll");
    }
    [HttpGet]
    public async Task<IActionResult> GetEmployeeById(string id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
            return NotFound();
        return View(employee);
    }

    public async Task<IActionResult> Logout()
    {
        await _employeeService.LogoutAsync();
        return RedirectToAction("Login", "Account");
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var departments = await _departmentService.GetAllAsync();
        ViewBag.Departments = new SelectList(departments, "Id", "Name");

        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateVM model)
    {

        var departments = await _departmentService.GetAllAsync();
        ViewBag.Departments = new SelectList(departments, "Id", "Name");

        var Uploaded = Upload.UploadFile("Files", model.Image);
        var employee = new Employee
            {
                UserName = model.Email,
                Email = model.Email,
                Name = model.Name,
                Age = model.Age,
                Salary = model.Salary,
                DepartmentId = model.DepartmentId,
                Image = Uploaded
            };

        var result = await _employeeService.AddAsync(employee, model.Password);
        if (result.Succeeded)
        {
            return RedirectToAction("GetAll", "Account");
        }
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        var allDepartments = await _departmentService.GetAllAsync();
        ViewBag.Departments = new SelectList(allDepartments, "Id", "Name");
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        if (userId == null || token == null)
            return RedirectToAction("Login", "Account");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound("User not found");

        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (result.Succeeded)
            return View("ConfirmEmailSuccess"); // a simple "Thank you" page

        return View("ConfirmEmailFailed"); // optional "something went wrong" page
    }

}
