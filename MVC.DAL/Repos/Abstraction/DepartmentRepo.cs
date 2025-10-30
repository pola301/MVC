using Microsoft.EntityFrameworkCore;
using MVC.DAL.Database;
using MVC.DAL.Entities;
using MVC.DAL.Repos.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC.DAL.Repos.Abstraction
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly ApplicationDbContext _context;
        public DepartmentRepo(ApplicationDbContext context) => _context = context;
        public async Task<IEnumerable<Department>> GetAllAsync() => await _context.Departments.ToListAsync();
        public async Task<Department?> GetByIdAsync(int id) => await _context.Departments.FindAsync(id);
        public async Task AddAsync(Department department) { _context.Departments.Add(department); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Department department) { _context.Departments.Update(department); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept != null)
            {
                _context.Departments.Remove(dept);
                await _context.SaveChangesAsync();
            }
        }
    }
}
