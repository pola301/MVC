using Microsoft.AspNetCore.Identity;
using MVC.DAL.Entities;

namespace MVC.BLL.Services.Implementation
{
    public interface IEmployeeService
    {
        public Task<IEnumerable<Employee>> GetAllAsync();
        public Task<Employee?> GetByIdAsync(string id);
        public Task<IdentityResult> AddAsync(Employee employee, string password);
        Task<IEnumerable<Department>> GetDepartmentsAsync();
        Task<SignInResult> AuthenticateAsync(string email, string password);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(string id);
        Task LogoutAsync();
    }
}