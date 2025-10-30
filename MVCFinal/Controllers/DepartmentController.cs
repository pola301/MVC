using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC.BLL.Services.Abstract;
using MVC.BLL.Services.Implementation;
using MVC.DAL.Entities;

[Authorize(Roles = "Admin")]
public class DepartmentsController : Controller
{
    private readonly IDepartmentService _departmentServices;

    public DepartmentsController(IDepartmentService departmentServices)
    {
        _departmentServices = departmentServices;
    }

    // GET: Departments
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!User.IsInRole("Admin"))
        {
            return RedirectToAction("Index", "Home");
        }
        var departments = await _departmentServices.GetAllAsync();
        return View(departments);
    }
    [HttpPost]
    public async Task<IActionResult> Index(string search)
    {
        var departments = await _departmentServices.GetAllAsync();

        if (!string.IsNullOrEmpty(search))
        {
            departments = departments
                .Where(d => d.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return Json(departments);
    }


    // GET: Departments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var department = await _departmentServices.GetByIdAsync(id.Value);
        if (department == null)
            return NotFound();

        return View(department);
    }

    // GET: Departments/Create
    public IActionResult Create() => View();

    // POST: Departments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        if (!ModelState.IsValid)
            return View(department);

        await _departmentServices.AddAsync(department);
        return RedirectToAction(nameof(Index));
    }

    // GET: Departments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var department = await _departmentServices.GetByIdAsync(id.Value);
        if (department == null)
            return NotFound();

        return View(department);
    }

    // POST: Departments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department department)
    {
        if (id != department.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(department);

        await _departmentServices.UpdateAsync(department);
        return RedirectToAction(nameof(Index));
    }

    // GET: Departments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var department = await _departmentServices.GetByIdAsync(id.Value);
        if (department == null)
            return NotFound();

        return View(department);
    }

    // POST: Departments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _departmentServices.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}