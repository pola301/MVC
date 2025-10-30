using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC.BLL.Services.Implementation;
using MVC.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC.BLL.Services.Abstract
{
    public class EmployeeService : IEmployeeService
    {
        private readonly UserManager<Employee> _userManager;
        private readonly SignInManager<Employee> _signInManager;

        public EmployeeService(UserManager<Employee> userManager, SignInManager<Employee> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _userManager.Users.Include(e => e.Department).ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(string id)
        {
            return await _userManager.Users.Include(e => e.Department)
                                           .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IdentityResult> AddAsync(Employee employee, string password)
        {
            return await _userManager.CreateAsync(employee, password);
        }

        public async Task<IEnumerable<Department>> GetDepartmentsAsync()
        {
            return await _userManager.Users
                                 .Select(e => e.Department)
                                 .Distinct()
                                 .ToListAsync();
        }

        public async Task<SignInResult> AuthenticateAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return SignInResult.Failed;

            return await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: false);
        }

        public async Task UpdateAsync(Employee employee)
        {
            var result = await _userManager.UpdateAsync(employee);

            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
        }


        public Task DeleteAsync(string id)
        {
            return _userManager.DeleteAsync(new Employee { Id = id });
        }

        public Task LogoutAsync()
        {
            return _signInManager.SignOutAsync();
        }
    }
}
