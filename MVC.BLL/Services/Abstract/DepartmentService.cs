using MVC.BLL.Services.Implementation;
using MVC.DAL.Entities;
using MVC.DAL.Repos.Abstraction;
using MVC.DAL.Repos.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC.BLL.Services.Abstract
{
    public class DepartmentService : IDepartmentService
    {
            private readonly IDepartmentRepo _repo;
            public DepartmentService(IDepartmentRepo repo) => _repo = repo;

            public async Task<IEnumerable<Department>> GetAllAsync() => await _repo.GetAllAsync();
            public async Task<Department?> GetByIdAsync(int id)
           => await _repo.GetByIdAsync(id);

            public async Task UpdateAsync(Department department)
                => await _repo.UpdateAsync(department);

            public async Task DeleteAsync(int id)
                => await _repo.DeleteAsync(id);
            public async Task AddAsync(Department department)
                {
                    if (string.IsNullOrWhiteSpace(department.Name))
                        throw new ArgumentException("Department name is required.");

                    await _repo.AddAsync(department);
                }
    }
}
